// =============================================================================
// FILE:        Call_Graph_Builder.cs
// PROJECT:     Data Dictionary Generator
// =============================================================================
//
// PURPOSE
//   Builds a static call graph from a scanned Data_Dictionary.  For every
//   Method / Constructor entry the builder reads the source file and searches
//   the method body for references to the names of other known methods.
//   The result is a list of Call_Edge records (Caller → Callee) plus the
//   full node list, ready to be serialised to JSON and handed to the
//   D3.js visualisation in Call_Hierarchy_Form.
//
// LIMITATIONS
//   • Text-based heuristic — overloads with identical names are collapsed.
//   • Only resolves calls to methods already present in the dictionary.
//   • Does not track virtual dispatch, delegates, or lambda captures.
// =============================================================================

using System.Text.RegularExpressions;

namespace Data_Dictionary_Generator
{
  // ---------------------------------------------------------------------------
  // Data contracts
  // ---------------------------------------------------------------------------

  public class Call_Node
  {
    public string Id { get; set; }         = ""; // unique: "Namespace.ClassName.MethodName"
    public string Label { get; set; }      = ""; // short display name
    public string Kind { get; set; }       = ""; // "Method" | "Constructor" | …
    public string Namespace { get; set; }  = "";
    public string Class_Name { get; set; } = "";
    public string File_Path { get; set; }  = "";
    public int    Line { get; set; }
    public int    Complexity { get; set; }
    public int    Call_Count { get; set; } // how many times this node is called (in-degree)
  }

  public class Call_Edge
  {
    public string Source { get; set; } = ""; // Caller Id
    public string Target { get; set; } = ""; // Callee Id
  }

  public class Call_Graph
  {
    public List<Call_Node> Nodes { get; set; } = new();
    public List<Call_Edge> Edges { get; set; } = new();
  }

  // ---------------------------------------------------------------------------
  // Builder
  // ---------------------------------------------------------------------------

  public static class Call_Graph_Builder
  {
    // Only these kinds participate as graph nodes
    private static readonly HashSet<string> _Method_Kinds =
      new( StringComparer.OrdinalIgnoreCase ) { "Method", "Constructor" };

    public static Call_Graph Build( IReadOnlyList<Data_Dictionary_Entry> Entries )
    {
      // ── 1. Collect all method entries and assign stable IDs ────────────────
      var Method_Entries = Entries.Where( e => _Method_Kinds.Contains( e.Kind.ToString() ) ).ToList();

      // Id → node
      var Node_Map    = new Dictionary<string, Call_Node>( StringComparer.Ordinal );
      // Short name → list of Ids  (for name-based lookup in body scanning)
      var Name_To_Ids = new Dictionary<string, List<string>>( StringComparer.Ordinal );

      foreach ( var Entry in Method_Entries )
      {
        var Id   = Make_Id( Entry );
        var Node = new Call_Node { Id         = Id,
                                   Label      = Entry.Name ?? "",
                                   Kind       = Entry.Kind.ToString(),
                                   Namespace  = Entry.Namespace ?? "",
                                   Class_Name = Entry.Parent_Type ?? "",
                                   File_Path  = Entry.File_Path ?? "",
                                   Line       = Entry.Line_Number,
                                   Complexity = Entry.Cyclomatic_Complexity };

        if ( ! Node_Map.ContainsKey( Id ) )
          Node_Map[ Id ] = Node;

        // Index by short name for body scanning
        var Short = Entry.Name ?? "";
        if ( ! string.IsNullOrEmpty( Short ) )
        {
          if ( ! Name_To_Ids.TryGetValue( Short, out var List ) )
          {
            List                 = new List<string>();
            Name_To_Ids[ Short ] = List;
          }
          if ( ! List.Contains( Id ) )
            List.Add( Id );
        }
      }

      // ── 2. For each method, read its source and scan for callees ──────────
      var Edges    = new List<Call_Edge>();
      var Edge_Set = new HashSet<string>(); // dedup "source→target"

      // Build a quick regex that matches any known method name as a word boundary
      // followed by '(' — this is the heuristic for a call site.
      // We build it once from all known names to avoid per-entry regex compilation.
      var Known_Names = Name_To_Ids.Keys.Where( n => n.Length > 1 ).Select( Regex.Escape ).ToArray();

      if ( Known_Names.Length == 0 )
        return new Call_Graph { Nodes = Node_Map.Values.ToList(), Edges = Edges };

      var Pattern = $@"\b({string.Join ( "|", Known_Names )})\s*\(";
      var Call_Rx = new Regex( Pattern, RegexOptions.Compiled | RegexOptions.CultureInvariant );

      // Group entries by file so we only load each source file once.
      // Try the stored path first; if missing, skip (paths are set at scan time
      // so they should be valid as long as the project hasn't moved).
      var By_File =
        Method_Entries.Where( e => ! string.IsNullOrEmpty( e.File_Path ) && File.Exists( e.File_Path ) )
          .GroupBy( e => e.File_Path! );

      foreach ( var File_Group in By_File )
      {
        string[ ] Lines;
        try
        {
          Lines = File.ReadAllLines( File_Group.Key );
        }
        catch
        {
          continue;
        }

        foreach ( var Caller_Entry in File_Group )
        {
          var Caller_Id  = Make_Id( Caller_Entry );
          var Body_Lines = Extract_Method_Body( Lines, Caller_Entry.Line_Number );

          foreach ( Match M in Call_Rx.Matches( string.Join( "\n", Body_Lines ) ) )
          {
            var Called_Name = M.Groups[ 1 ].Value;
            if ( ! Name_To_Ids.TryGetValue( Called_Name, out var Callee_Ids ) )
              continue;

            foreach ( var Callee_Id in Callee_Ids )
            {
              if ( Callee_Id == Caller_Id )
                continue; // skip self-calls

              var Key = $"{Caller_Id}→{Callee_Id}";
              if ( Edge_Set.Add( Key ) )
              {
                Edges.Add( new Call_Edge { Source = Caller_Id, Target = Callee_Id } );
                if ( Node_Map.TryGetValue( Callee_Id, out var Callee_Node ) )
                  Callee_Node.Call_Count++;
              }
            }
          }
        }
      }

      return new Call_Graph { Nodes = Node_Map.Values.OrderBy( n => n.Id ).ToList(), Edges = Edges };
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static string Make_Id( Data_Dictionary_Entry E )
    {
      var Parts = new[ ] { E.Namespace ?? "", E.Parent_Type ?? "", E.Name ?? "" }.Where(
        p => ! string.IsNullOrEmpty( p ) );

      return string.Join( ".", Parts );
    }

    /// <summary>
    /// Extracts the lines that form the body of the method starting at
    /// Start_Line (1-based) by scanning forward for the opening brace then
    /// counting depth until the matching close brace.  Handles signatures
    /// that span multiple lines before the opening '{'.
    /// </summary>
    private static string[ ] Extract_Method_Body( string[ ] All_Lines, int Start_Line )
    {
      if ( Start_Line < 1 || Start_Line > All_Lines.Length )
        return Array.Empty<string>();

      int  Start_Idx = Start_Line - 1; // convert to 0-based
      int  Depth     = 0;
      bool Entered   = false;
      var  Body      = new List<string>();

      for ( int I = Start_Idx; I < All_Lines.Length; I++ )
      {
        var Line = All_Lines[ I ];
        Body.Add( Line );

        // Walk character-by-character so we handle '{' and '}' on the
        // same line as the signature correctly.
        bool In_Line_Comment  = false;
        bool In_Block_Comment = false;
        for ( int J = 0; J < Line.Length; J++ )
        {
          if ( In_Block_Comment )
          {
            if ( J + 1 < Line.Length && Line[ J ] == '*' && Line[ J + 1 ] == '/' )
            {
              In_Block_Comment = false;
              J++;
            }
            continue;
          }
          if ( In_Line_Comment )
            break; // rest of line is comment

          if ( J + 1 < Line.Length && Line[ J ] == '/' && Line[ J + 1 ] == '/' )
          {
            In_Line_Comment = true;
            break;
          }
          if ( J + 1 < Line.Length && Line[ J ] == '/' && Line[ J + 1 ] == '*' )
          {
            In_Block_Comment = true;
            J++;
            continue;
          }

          if ( Line[ J ] == '{' )
          {
            Depth++;
            Entered = true;
          }
          else if ( Line[ J ] == '}' && Entered )
          {
            Depth--;
          }
        }

        if ( Entered && Depth <= 0 )
          break;

        if ( Body.Count > 600 )
          break;
      }

      // If we never found a '{' (e.g. abstract/interface stub) return empty
      return Entered ? Body.ToArray() : Array.Empty<string>();
    }
  }
}
