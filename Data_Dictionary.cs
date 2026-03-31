using System.Text.RegularExpressions;

/*
 * =============================================================================
 * DATA DICTIONARY GENERATOR - Data_Dictionary.cs
 * =============================================================================
 *
 * DESCRIPTION:
 * ------------
 * Core scanning engine and data model for the Data Dictionary Generator.
 * Scans a codebase from a specified root directory and catalogs all data
 * elements including classes, structs, enums, constants, fields, properties,
 * methods, constructors, events, delegates, and typedefs (C/C++).
 * Supports both C# and C/C++ source files using regex-based parsing.
 *
 * =============================================================================
 * DATA MODEL:
 * =============================================================================
 *
 * Entry_Kind (enum):
 *   - Class, Struct, Enum, Enum_Member, Constant, Field, Property,
 *     Typedef, Define, Interface, Method, Constructor, Event, Delegate
 *
 * Source_Language (enum):
 *   - CSharp, C, Cpp
 *
 * Parameter_Info (class):
 *   - Name, Type, Default_Value, Modifier (ref/out/in/params)
 *
 * Data_Dictionary_Entry (class):
 *   - Name, Kind, Language, Data_Type, Value, Description
 *   - File_Path, Line_Number, Parent_Type, Access_Modifier
 *   - Namespace, Modifiers, Attributes, Members, Parameters
 *   - Computed: Signature, Fully_Qualified_Name
 *
 * Data_Dictionary (class):
 *   - Scanning: Scan_Directory(), Parse_CSharp(), Parse_C_Cpp()
 *   - Queries: Get_By_Kind(), Get_By_File(), Get_By_Name(), Search()
 *   - Namespace queries: Get_Namespaces(), Get_By_Namespace(),
 *     Get_By_Namespace_Pattern(), Get_By_Namespace_And_Kind(),
 *     Get_Namespace_Summary()
 *   - Convenience: Get_Classes(), Get_Structs(), Get_Enums(),
 *     Get_Constants(), Get_Properties(), Get_Fields(), Get_Methods(),
 *     Get_Constructors(), Get_Events(), Get_Delegates()
 *   - Export: To_Json(), Save_To_Json(), Generate_Summary()
 *
 * =============================================================================
 * USAGE EXAMPLES:
 * =============================================================================
 *
 * 1. BASIC SCANNING:
 *
 *    var dictionary = new Data_Dictionary();
 *    dictionary.Scan_Directory(@"C:\MyProject");
 *
 *    // With custom patterns and progress reporting
 *    dictionary.Scan_Directory(
 *        @"C:\MyProject",
 *        include_patterns: new[] { "*.cs" },
 *        exclude_patterns: new[] { "bin", "obj", "Tests" },
 *        progress_callback: (current, total) =>
 *            Console.WriteLine($"Processing {current}/{total}")
 *    );
 *
 * 2. QUERY BY KIND:
 *
 *    var classes = dictionary.Get_Classes();
 *    var enums = dictionary.Get_Enums();
 *    var constants = dictionary.Get_Constants();
 *    var structs = dictionary.Get_Structs();
 *    var properties = dictionary.Get_Properties();
 *    var fields = dictionary.Get_Fields();
 *    var methods = dictionary.Get_Methods();
 *    var constructors = dictionary.Get_Constructors();
 *    var events = dictionary.Get_Events();
 *    var delegates = dictionary.Get_Delegates();
 *
 *    // Generic query by kind
 *    var interfaces = dictionary.Get_By_Kind(Entry_Kind.Interface);
 *
 * 3. QUERY BY NAMESPACE:
 *
 *    // Get all unique namespaces
 *    var namespaces = dictionary.Get_Namespaces();
 *
 *    // Get entries in a specific namespace
 *    var entries = dictionary.Get_By_Namespace("MyApp.Models");
 *
 *    // Wildcard pattern matching
 *    var app_Entries = dictionary.Get_By_Namespace_Pattern("MyApp.*");
 *
 *    // Filter by namespace AND kind
 *    var model_classes = dictionary.Get_By_Namespace_And_Kind(
 *        "MyApp.Models", Entry_Kind.Class);
 *
 *    // Get summary of entries per namespace
 *    var summary = dictionary.Get_Namespace_Summary();
 *
 * 4. QUERY BY FILE:
 *
 *    var file_Entries = dictionary.Get_By_File(
 *        @"C:\MyProject\Models\User.cs");
 *
 * 5. SEARCH BY NAME:
 *
 *    // Regex search (case-insensitive by default)
 *    var results = dictionary.Search("Motor.*");
 *    var results_cs = dictionary.Search("Motor.*", case_sensitive: true);
 *
 *    // Direct lookup by name
 *    var entry = dictionary.Get_By_Name("MyClass");
 *
 * 6. EXPORT TO JSON:
 *
 *    // Get JSON string
 *    string json = dictionary.To_Json();
 *    string json_compact = dictionary.To_Json(indented: false);
 *
 *    // Save to file
 *    dictionary.Save_To_Json(@"C:\output\data_dictionary.json");
 *
 * 7. GENERATE SUMMARY REPORT:
 *
 *    string report = dictionary.Generate_Summary();
 *    Console.WriteLine(report);
 *
 * 8. ACCESS ENTRY PROPERTIES:
 *
 *    foreach (var entry in dictionary.Get_Classes())
 *    {
 *        Console.WriteLine($"Name: {entry.Name}");
 *        Console.WriteLine($"Namespace: {entry.Namespace}");
 *        Console.WriteLine($"Fully Qualified: {entry.Fully_Qualified_Name}");
 *        Console.WriteLine($"File: {entry.File_Path}:{entry.Line_Number}");
 *        Console.WriteLine($"Access: {entry.Access_Modifier}");
 *        Console.WriteLine($"Type: {entry.Data_Type}");
 *    }
 *
 *    // For methods, access parameters and signature:
 *    foreach (var method in dictionary.Get_Methods())
 *    {
 *        Console.WriteLine($"Method: {method.Signature}");
 *        Console.WriteLine($"Return Type: {method.Data_Type}");
 *        Console.WriteLine($"Modifiers: {method.Modifiers}");
 *        foreach (var param in method.Parameters)
 *        {
 *            Console.WriteLine($"  Param: {param.Type} {param.Name}");
 *        }
 *    }
 *
 * 9. ENTRY KINDS SUPPORTED:
 *
 *    - Entry_Kind.Class        : C# classes
 *    - Entry_Kind.Struct       : C#/C/C++ structs
 *    - Entry_Kind.Interface    : C# interfaces
 *    - Entry_Kind.Enum         : C#/C/C++ enums
 *    - Entry_Kind.Enum_Member  : Individual enum values
 *    - Entry_Kind.Constant     : const values (C#/C/C++)
 *    - Entry_Kind.Field        : Private backing fields / struct members
 *    - Entry_Kind.Property     : C# properties
 *    - Entry_Kind.Method       : C#/C/C++ methods/functions
 *    - Entry_Kind.Constructor  : C# constructors
 *    - Entry_Kind.Event        : C# events
 *    - Entry_Kind.Delegate     : C# delegates
 *    - Entry_Kind.Typedef      : C/C++ typedefs
 *    - Entry_Kind.Define       : C/C++ #define macros
 *
 * =============================================================================
 * AUTHOR:      Mike Williams
 * VERSION:     1.0.0
 * LICENSE:     MIT
 * =============================================================================
 */


using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Data_Dictionary_Generator
{
  public enum Entry_Kind
  {
    Class,
    Struct,
    Enum,
    Enum_Member,
    Constant,
    Field,
    Property,
    Typedef,
    Define,
    Interface,
    Method,
    Constructor,
    Event,
    Delegate
  }

  public enum Source_Language
  {
    CSharp,
    C,
    Cpp
  }

  public class Parameter_Info
  {
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Default_Value { get; set; } = string.Empty;
    public string Modifier { get; set; } = string.Empty;  // ref, out, in, params

    // -------------------------------------------------------------------------
    // ToString
    // -------------------------------------------------------------------------
    // Formats the parameter as it would appear in a method signature.
    //
    // Combines the optional modifier (ref/out/in/params), the type name, the
    // parameter name, and an optional default value assignment into a single
    // string.
    //
    // Returns:
    //   "[modifier ]type name[ = default]"
    //   e.g. "ref int count", "string label = \"default\""
    // -------------------------------------------------------------------------
    public override string ToString ( )
    {
      var Mod = string.IsNullOrEmpty ( Modifier ) ? "" : $"{Modifier} ";
      var Default = string.IsNullOrEmpty ( Default_Value ) ? "" : $" = {Default_Value}";
      return $"{Mod}{Type} {Name}{Default}";
    }
  }


  public class Data_Dictionary_Entry
  {
    public int Line_Count
    {
      get; set;
    }   // method/class length
    public int Parameter_Count
    {
      get; set;
    }   // already have Parameters list
    public int Cyclomatic_Complexity
    {
      get; set;
    }   // decision points
    public int Nesting_Depth
    {
      get; set;
    }   // max brace depth
    public int Member_Count
    {
      get; set;
    }   // for classes/structs
    public int Code_Lines
    {
      get; set;
    }   // non-blank, non-comment lines
    public int Comment_Lines
    {
      get; set;
    }   // pure comment lines
    public int Blank_Lines
    {
      get; set;
    }   // empty / whitespace lines
    public int Mixed_Lines
    {
      get; set;
    }   // code + inline comment
    public double Comment_Ratio
    {
      get; set;
    }   // % of lines with comments
    public int Maintainability_Index
    {
      get; set;
    }   // 0-100, higher is better
    public double Halstead_Volume
    {
      get; set;
    }   // program size/complexity
    public double Halstead_Difficulty
    {
      get; set;
    }   // how hard to write/understand

    public string Name { get; set; } = string.Empty;
    public Entry_Kind Kind
    {
      get; set;
    }
    public Source_Language Language
    {
      get; set;
    }
    public string Data_Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string File_Path { get; set; } = string.Empty;
    public int Line_Number
    {
      get; set;
    }
    public string Parent_Type { get; set; } = string.Empty;
    public string Access_Modifier { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public string Modifiers { get; set; } = string.Empty;  // static, async, virtual, override, etc.

    public List<string> Attributes { get; set; } = new List<string> ( );
    public List<Data_Dictionary_Entry> Members { get; set; } = new List<Data_Dictionary_Entry> ( );
    public List<Parameter_Info> Parameters { get; set; } = new List<Parameter_Info> ( );

    // -------------------------------------------------------------------------
    // Signature  (computed property)
    // -------------------------------------------------------------------------
    // Returns a human-readable signature string for the entry.
    //
    // For methods, constructors, and delegates the signature is the name
    // followed by a parenthesised, comma-separated parameter list built from
    // the Parameters collection via Parameter_Info.ToString().
    //
    // For all other entry kinds the signature is simply the Name field.
    //
    // Returns:
    //   e.g. "Parse_CSharp(string File_Path, string Content, string[] Lines)"
    //        "MyClass"  (for a non-callable entry)
    // -------------------------------------------------------------------------
    public string Signature
    {
      get
      {
        if ( Kind != Entry_Kind.Method && Kind != Entry_Kind.Constructor && Kind != Entry_Kind.Delegate )
          return Name ?? string.Empty;

        var Param_Str = Parameters != null
            ? string.Join ( ", ", Parameters.Where ( P => P != null ).Select ( P => P.ToString ( ) ) )
            : string.Empty;
        return $"{Name ?? ""}({Param_Str})";
      }
    }

    // -------------------------------------------------------------------------
    // Fully_Qualified_Name  (computed property)
    // -------------------------------------------------------------------------
    // Builds the fully qualified name by combining Namespace, Parent_Type, and
    // Name with dot separators, omitting any components that are null or empty.
    //
    //   Namespace + Parent_Type + Name  →  "NS.Parent.Name"
    //   Namespace only                  →  "NS.Name"
    //   Parent_Type only                →  "Parent.Name"
    //   Neither                         →  "Name"
    // -------------------------------------------------------------------------
    public string Fully_Qualified_Name =>
        string.IsNullOrEmpty ( Namespace )
            ? ( string.IsNullOrEmpty ( Parent_Type ) ? ( Name ?? "" ) : $"{Parent_Type}.{Name ?? ""}" )
            : ( string.IsNullOrEmpty ( Parent_Type ) ? $"{Namespace}.{Name ?? ""}" : $"{Namespace}.{Parent_Type}.{Name ?? ""}" );

    // -------------------------------------------------------------------------
    // ToString
    // -------------------------------------------------------------------------
    // Returns a compact single-line description of the entry suitable for
    // logging and debug output.
    //
    // Format:
    //   "<Kind>: [<Namespace>.]<Name> (<Data_Type>) in <FileName>:<LineNumber>"
    //   e.g. "Method: MyApp.Parse_File (void) in Data_Dictionary.cs:142"
    //
    // Namespace prefix is omitted when Namespace is empty. File portion shows
    // "(unknown)" when File_Path is null or empty.
    // -------------------------------------------------------------------------
    public override string ToString ( )
    {
      var Namespace_Prefix = string.IsNullOrEmpty ( Namespace ) ? "" : $"{Namespace}.";
      var File_Name = string.IsNullOrEmpty ( File_Path ) ? "(unknown)" : Path.GetFileName ( File_Path );
      return $"{Kind}: {Namespace_Prefix}{Name ?? ""} ({Data_Type ?? ""}) in {File_Name}:{Line_Number}";
    }
  }


  public class Data_Dictionary
  {
    // -------------------------------------------------------------------------
    // Extract_Body
    // -------------------------------------------------------------------------
    // Locates and returns the brace-delimited body of a method, constructor,
    // or class beginning at Match_Index within Content.
    //
    // The scan correctly skips over string literals, character literals,
    // single-line comments (//), and block comments (/* ... */) so that braces
    // inside any of those constructs do not affect the depth counter.
    //
    // If a semicolon appears before the first opening brace the construct is
    // treated as abstract or an interface declaration (no body) and null is
    // returned immediately.
    //
    // Parameters:
    //   Content      - Full source file text.
    //   Match_Index  - Character offset of the regex match that identified the
    //                  construct whose body is to be extracted.
    //
    // Returns:
    //   The text between the outer braces (exclusive), or null when:
    //     - No opening brace is found after Match_Index.
    //     - A semicolon precedes the opening brace (bodyless declaration).
    //     - The braces are unmatched (malformed source).
    // -------------------------------------------------------------------------
    private string? Extract_Body ( string Content, int Match_Index )
    {
      int Brace_Start = Content.IndexOf ( '{', Match_Index );
      if ( Brace_Start < 0 )
        return null;

      int Next_Semicolon = Content.IndexOf ( ';', Match_Index );
      if ( Next_Semicolon >= 0 && Next_Semicolon < Brace_Start )
        return null;  // abstract or interface method — no body

      int Depth = 1;
      int Pos = Brace_Start + 1;

      while ( Pos < Content.Length && Depth > 0 )
      {
        char C = Content [ Pos ];

        // Skip string literals
        if ( C == '"' )
        {
          Pos++;
          while ( Pos < Content.Length && Content [ Pos ] != '"' )
          {
            if ( Content [ Pos ] == '\\' )
              Pos++;  // skip escape
            Pos++;
          }
        }
        // Skip char literals
        else if ( C == '\'' )
        {
          Pos++;
          while ( Pos < Content.Length && Content [ Pos ] != '\'' )
          {
            if ( Content [ Pos ] == '\\' )
              Pos++;
            Pos++;
          }
        }
        // Skip single-line comments
        else if ( C == '/' && Pos + 1 < Content.Length && Content [ Pos + 1 ] == '/' )
        {
          while ( Pos < Content.Length && Content [ Pos ] != '\n' )
            Pos++;
        }
        // Skip block comments
        else if ( C == '/' && Pos + 1 < Content.Length && Content [ Pos + 1 ] == '*' )
        {
          Pos += 2;
          while ( Pos + 1 < Content.Length &&
                  !( Content [ Pos ] == '*' && Content [ Pos + 1 ] == '/' ) )
            Pos++;
          Pos++;  // skip closing /
        }
        else if ( C == '{' )
          Depth++;
        else if ( C == '}' )
          Depth--;

        Pos++;
      }

      if ( Depth != 0 )
        return null;  // unmatched braces

      return Content.Substring ( Brace_Start + 1, Pos - Brace_Start - 2 );
    }


    // --- Compiled regex patterns (static readonly — shared across all instances) ---

    // Parse classes
    public static readonly Regex Class_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)?\s*(?<modifiers>static|abstract|sealed|partial)?\s*class\s+(?<name>\w+)",
        RegexOptions.Multiline );

    // Parse interfaces
    public static readonly Regex Interface_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)?\s*interface\s+(?<name>I\w+)",
        RegexOptions.Multiline );

    // Parse constructors
    public static readonly Regex Constructor_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static)\s+)?(?<name>\w+)\s*\((?<params>[^)]*)\)\s*(?::\s*(?:base|this)\s*\([^)]*\))?\s*\{",
        RegexOptions.Multiline );

    // Parse #define constants
    public static readonly Regex Define_Pattern =
      new Regex (
        @"#define\s+(?<name>\w+)(?:\s+(?<value>.+))?$",
        RegexOptions.Multiline );

    // Parse C/C++ enums (with optional typedef and alias)
    public static readonly Regex Enumeration_Pattern_2 =
      new Regex (
        @"(?:typedef\s+)?enum\s+(?<name>\w+)?\s*\{(?<body>[^}]*)\}\s*(?<alias>\w+)?;",
        RegexOptions.Singleline );

    // Parse delegates
    public static readonly Regex Delegate_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)?\s*delegate\s+(?<return>[\w<>\[\],\s\?]+?)\s+(?<name>\w+)\s*\((?<params>[^)]*)\)\s*;",
        RegexOptions.Multiline );

    // Parse C# enums and their members
    public static readonly Regex Enumeration_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)?\s*enum\s+(?<name>\w+)\s*(?::\s*(?<basetype>\w+))?\s*\{(?<body>[^}]*)\}",
        RegexOptions.Singleline );

    // Block-scoped namespaces: namespace Foo.Bar { ... }
    public static readonly Regex Block_Pattern =
      new Regex ( @"namespace\s+([\w.]+)\s*\{", RegexOptions.Multiline );

    // Enum / C++ enum member: name [= value]
    public static readonly Regex Member_Pattern_1 =
      new Regex ( @"(?<name>\w+)\s*(?:=\s*(?<value>[^,\r\n]+))?" );

    // Parse properties
    public static readonly Regex Property_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|virtual|override|abstract)\s+)*(?<type>[\w<>\[\],\s\?]+?)\s+(?<name>[A-Z]\w+)\s*\{",
        RegexOptions.Multiline );

    // Parse methods
    public static readonly Regex Methods_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|virtual|override|abstract|async|extern|new|sealed|unsafe)\s+)*(?<return>[\w<>\[\],\s\?]+?)\s+(?<name>\w+)\s*\((?<params>[^)]*)\)\s*(?:where\s+[^{;]+)?[{;]",
        RegexOptions.Multiline );

    // Parse constants
    public static readonly Regex Constant_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)?\s*const\s+(?<type>[\w<>\[\],\s]+?)\s+(?<name>\w+)\s*=\s*(?<value>[^;]+);",
        RegexOptions.Multiline );

    // Parse events
    public static readonly Regex Event_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|virtual|override|abstract)\s+)*event\s+(?<type>[\w<>\[\],\s\?]+?)\s+(?<name>\w+)\s*[;{]",
        RegexOptions.Multiline );

    // Parse static readonly fields (often used as constants)
    public static readonly Regex Static_Readonly_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)?\s*static\s+readonly\s+(?<type>[\w<>\[\],\s]+?)\s+(?<name>\w+)\s*=\s*(?<value>[^;]+);",
        RegexOptions.Multiline );

    // Parse fields (private backing fields — name must begin with _)
    public static readonly Regex Field_Pattern =
      new Regex (
        @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|readonly)\s+)*(?<type>[\w<>\[\],\s\?]+?)\s+(?<name>_\w+)\s*(?:=\s*(?<value>[^;]+))?;",
        RegexOptions.Multiline );

    // C/C++ struct member: type name [array];
    public static readonly Regex Member_Pattern_2 =
      new Regex ( @"(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*(?:\[(?<array>\d+)\])?\s*;" );

    // Parse C/C++ const variables
    public static readonly Regex Constant_Variable_Pattern =
      new Regex (
        @"const\s+(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*=\s*(?<value>[^;]+);",
        RegexOptions.Multiline );

    // Parse C/C++ functions
    public static readonly Regex Function_Pattern =
      new Regex (
        @"(?<return>[\w\s\*]+?)\s+(?<name>\w+)\s*\((?<params>[^)]*)\)\s*\{",
        RegexOptions.Multiline );

    // C/C++ enum member: name [= value]
    public static readonly Regex Member_Pattern_3 =
      new Regex ( @"(?<name>\w+)\s*(?:=\s*(?<value>[^,\r\n]+))?" );

    // Parse typedefs
    public static readonly Regex Typedef_Pattern =
      new Regex (
        @"typedef\s+(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*;",
        RegexOptions.Multiline );

    // Parse C# structs
    public static readonly Regex Structure_Pattern_1 =
      new Regex (
        @"(?<access>public|private|protected|internal)?\s*(?<modifiers>readonly)?\s*struct\s+(?<name>\w+)",
        RegexOptions.Multiline );

    // Parse C/C++ structs (with optional typedef and alias)
    public static readonly Regex Structure_Pattern =
      new Regex (
        @"(?:typedef\s+)?struct\s+(?<name>\w+)?\s*\{(?<body>[^}]*)\}\s*(?<alias>\w+)?;",
        RegexOptions.Singleline );


    private readonly List<Data_Dictionary_Entry> _Entries = new List<Data_Dictionary_Entry> ( );
    private readonly Dictionary<string, List<Data_Dictionary_Entry>> _Entries_By_File = new Dictionary<string, List<Data_Dictionary_Entry>> ( );
    private readonly Dictionary<Entry_Kind, List<Data_Dictionary_Entry>> _Entries_By_Kind = new Dictionary<Entry_Kind, List<Data_Dictionary_Entry>> ( );
    private readonly Dictionary<string, Data_Dictionary_Entry> _Entries_By_Name = new Dictionary<string, Data_Dictionary_Entry> ( );
    private readonly Dictionary<string, List<Data_Dictionary_Entry>> _Entries_By_Namespace = new Dictionary<string, List<Data_Dictionary_Entry>> ( );

    public string Root_Directory { get; private set; } = string.Empty;
    public DateTime Scan_Time
    {
      get; private set;
    }
    public int Total_Files_Scanned
    {
      get; private set;
    }

    public IReadOnlyList<Data_Dictionary_Entry> Entries => _Entries.AsReadOnly ( );


    // =========================================================================
    // Scanning
    // =========================================================================

    // -------------------------------------------------------------------------
    // Scan_Directory
    // -------------------------------------------------------------------------
    // Entry point for a full codebase scan. Clears all existing data, enumerates
    // source files under Root_Directory that match Include_Patterns and do not
    // fall under any excluded directory segment, parses each file in turn, then
    // rebuilds all internal lookup indexes.
    //
    // Parameters:
    //   Root_Directory         - Root path to scan (converted to absolute path).
    //   Include_Patterns       - Glob patterns for files to include.
    //                            Defaults to *.cs, *.c, *.cpp, *.h, *.hpp.
    //   Exclude_Patterns       - Directory name segments to skip entirely.
    //                            Defaults to bin, obj, .git, .vs, node_modules.
    //   Include_Subdirectories - When true (default) recurses into all
    //                            subdirectories; when false scans top level only.
    //   Progress_Callback      - Optional delegate invoked after each file with
    //                            (files_done, total_files).
    //
    // Side effects:
    //   Populates _Entries and all four lookup dictionaries.
    //   Sets Root_Directory, Scan_Time, and Total_Files_Scanned.
    // -------------------------------------------------------------------------
    public void Scan_Directory ( string Root_Directory,
                                 string [ ]? Include_Patterns = null,
                                 string [ ]? Exclude_Patterns = null,
                                 bool Include_Subdirectories = true,
                                 Action<int, int>? Progress_Callback = null )
    {
      this.Root_Directory = Path.GetFullPath ( Root_Directory );
      Scan_Time = DateTime.Now;
      Total_Files_Scanned = 0;

      _Entries.Clear ( );
      _Entries_By_File.Clear ( );
      _Entries_By_Kind.Clear ( );
      _Entries_By_Name.Clear ( );
      _Entries_By_Namespace.Clear ( );

      Include_Patterns ??= new [ ] { "*.cs", "*.c", "*.cpp", "*.h", "*.hpp" };
      Exclude_Patterns ??= new [ ] { "bin", "obj", ".git", ".vs", "node_modules" };

      var Files = Get_Source_Files ( Root_Directory, Include_Patterns, Exclude_Patterns ).ToList ( );
      var Total_Files = Files.Count;

      foreach ( var File_Path in Files )
      {
        Total_Files_Scanned++;
        Progress_Callback?.Invoke ( Total_Files_Scanned, Total_Files );
        Parse_File ( File_Path );
      }

      Build_Indexes ( );
    }

    // -------------------------------------------------------------------------
    // Get_Source_Files
    // -------------------------------------------------------------------------
    // Enumerates all source files under Root_Directory that match at least one
    // of the Include_Patterns and whose relative path does not contain any of
    // the Exclude_Patterns as a directory segment.
    //
    // UnauthorizedAccessException on individual directories is swallowed
    // silently so a single inaccessible folder does not abort the entire scan.
    // Duplicate paths (e.g. a file matched by both *.h and *.hpp patterns) are
    // removed via Distinct() before the result is returned.
    //
    // Parameters:
    //   Root_Directory         - Root of the directory tree to walk.
    //   Include_Patterns       - File glob patterns (e.g. "*.cs", "*.h").
    //   Exclude_Patterns       - Directory name segments to skip
    //                            (case-insensitive comparison).
    //   Include_Subdirectories - Controls SearchOption passed to GetFiles().
    //
    // Returns:
    //   Distinct file paths that pass both the include and exclude filters.
    // -------------------------------------------------------------------------
    private IEnumerable<string> Get_Source_Files ( string Root_Directory,
                                                   string [ ] Include_Patterns,
                                                   string [ ] Exclude_Patterns,
                                                   bool Include_Subdirectories = true )
    {
      var Search_Option = Include_Subdirectories
          ? SearchOption.AllDirectories
          : SearchOption.TopDirectoryOnly;

      var Files = new List<string> ( );
      foreach ( var Pattern in Include_Patterns )
      {
        try
        {
          var Matched_Files = Directory.GetFiles ( Root_Directory, Pattern, Search_Option );
          Files.AddRange ( Matched_Files );
        }
        catch ( UnauthorizedAccessException )
        {
          // Skip directories we can't access
        }
      }

      return Files.Where ( F =>
      {
        var Relative_Path = Path.GetRelativePath ( Root_Directory, F );
        return !Exclude_Patterns.Any ( Ex =>
                   Relative_Path.Split ( Path.DirectorySeparatorChar )
                                .Any ( Part => Part.Equals ( Ex, StringComparison.OrdinalIgnoreCase ) ) );
      } ).Distinct ( );
    }

    // -------------------------------------------------------------------------
    // Parse_File
    // -------------------------------------------------------------------------
    // Reads a single source file from disk, determines its language from the
    // file extension, and dispatches to the appropriate parser.
    //
    // Extension-to-language mapping:
    //   .cs              → CSharp  → Parse_CSharp()
    //   .c  / .h         → C       → Parse_C_Cpp()
    //   .cpp / .hpp      → Cpp     → Parse_C_Cpp()
    //   anything else    → CSharp  (safe fallback)
    //
    // Read failures (permissions, locked files, etc.) are swallowed silently
    // so a single unreadable file does not abort the overall scan.
    //
    // Parameters:
    //   File_Path - Absolute path to the source file to parse.
    // -------------------------------------------------------------------------
    private void Parse_File ( string File_Path )
    {
      var Extension = Path.GetExtension ( File_Path ).ToLowerInvariant ( );

      var Language = Extension switch
      {
        ".cs" => Source_Language.CSharp,
        ".c" => Source_Language.C,
        ".h" => Source_Language.C,
        ".cpp" => Source_Language.Cpp,
        ".hpp" => Source_Language.Cpp,
        _ => Source_Language.CSharp
      };

      string Content;
      try
      {
        Content = File.ReadAllText ( File_Path );
      }
      catch
      {
        return;
      }

      var Lines = Content.Split ( '\n' );

      if ( Language == Source_Language.CSharp )
        Parse_CSharp ( File_Path, Content, Lines );
      else
        Parse_C_Cpp ( File_Path, Content, Lines, Language );
    }

    // -------------------------------------------------------------------------
    // Parse_CSharp
    // -------------------------------------------------------------------------
    // Extracts all recognisable C# data elements from Content and appends them
    // to _Entries. Each element kind is handled in a dedicated block using its
    // compiled regex pattern. Code metrics (line counts, cyclomatic complexity,
    // nesting depth, Halstead measures, maintainability index) are computed for
    // every element whose body can be extracted.
    //
    // Elements extracted (in order):
    //   Classes, Structs, Interfaces, Enums (+ members), Constants,
    //   Static Readonly fields, Fields, Properties, Methods, Constructors,
    //   Events, Delegates.
    //
    // The property filter (Before_Match check for '(') prevents method
    // signatures that happen to match the property pattern from being logged
    // as properties.
    //
    // The method filter skips accessor keywords (get/set/add/remove) and
    // entries whose return type is a keyword that indicates a type declaration
    // rather than a callable method.
    //
    // Parameters:
    //   File_Path - Source file path (stored on each entry for traceability).
    //   Content   - Full text of the source file.
    //   Lines     - Content pre-split on '\n' (available for line-level work;
    //               not currently used directly here but kept for future use).
    // -------------------------------------------------------------------------
    private void Parse_CSharp ( string File_Path, string Content, string [ ] Lines )
    {
      var Namespace_Ranges = Parse_Namespace_Ranges ( Content );

      // ── Classes ───────────────────────────────────────────────
      foreach ( Match Match in Class_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Class,
          Language = Source_Language.CSharp,
          Data_Type = "class",
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index )
        };
        var Body = Extract_Body ( Content, Match.Index );
        if ( Body != null )
        {
          var LC = Code_Metrics.Count_Lines ( Body );
          var Hal = Code_Metrics.Get_Halstead ( Body );

          Entry.Line_Count = LC.Total;
          Entry.Code_Lines = LC.Code;
          Entry.Comment_Lines = LC.Comment;
          Entry.Blank_Lines = LC.Blank;
          Entry.Mixed_Lines = LC.Mixed;
          Entry.Comment_Ratio = LC.Comment_Ratio;
          Entry.Cyclomatic_Complexity = Code_Metrics.Get_Cyclomatic_Complexity ( Body );
          Entry.Nesting_Depth = Code_Metrics.Get_Nesting_Depth ( Body );
          Entry.Halstead_Volume = Hal.Volume;
          Entry.Halstead_Difficulty = Hal.Difficulty;
          Entry.Maintainability_Index = Code_Metrics.Get_Maintainability_Index (
              Hal.Volume, Entry.Cyclomatic_Complexity, LC.Code );
        }
        _Entries.Add ( Entry );
      }

      // ── Structs ───────────────────────────────────────────────
      foreach ( Match Match in Structure_Pattern_1.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Struct,
          Language = Source_Language.CSharp,
          Data_Type = "struct",
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index )
        };
        _Entries.Add ( Entry );
      }

      // ── Interfaces ────────────────────────────────────────────
      foreach ( Match Match in Interface_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Interface,
          Language = Source_Language.CSharp,
          Data_Type = "interface",
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index )
        };
        _Entries.Add ( Entry );
      }

      // ── Enums ─────────────────────────────────────────────────
      foreach ( Match Match in Enumeration_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Current_Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index );
        var Enum_Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Enum,
          Language = Source_Language.CSharp,
          Data_Type = Match.Groups [ "basetype" ].Success ? Match.Groups [ "basetype" ].Value : "int",
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Current_Namespace
        };
        var Enum_Body = Match.Groups [ "body" ].Value;
        foreach ( Match Member_Match in Member_Pattern_1.Matches ( Enum_Body ) )
        {
          if ( !string.IsNullOrWhiteSpace ( Member_Match.Groups [ "name" ].Value ) )
          {
            var Member_Entry = new Data_Dictionary_Entry
            {
              Name = Member_Match.Groups [ "name" ].Value,
              Kind = Entry_Kind.Enum_Member,
              Language = Source_Language.CSharp,
              Data_Type = Enum_Entry.Name,
              Value = Member_Match.Groups [ "value" ].Success ? Member_Match.Groups [ "value" ].Value.Trim ( ) : "",
              File_Path = File_Path,
              Parent_Type = Enum_Entry.Name,
              Namespace = Current_Namespace
            };
            Enum_Entry.Members.Add ( Member_Entry );
            _Entries.Add ( Member_Entry );
          }
        }
        _Entries.Add ( Enum_Entry );
      }

      // ── Constants ─────────────────────────────────────────────
      foreach ( Match Match in Constant_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Constant,
          Language = Source_Language.CSharp,
          Data_Type = Match.Groups [ "type" ].Value.Trim ( ),
          Value = Match.Groups [ "value" ].Value.Trim ( ),
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index )
        };
        _Entries.Add ( Entry );
      }

      // ── Static Readonly ───────────────────────────────────────
      foreach ( Match Match in Static_Readonly_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Constant,
          Language = Source_Language.CSharp,
          Data_Type = Match.Groups [ "type" ].Value.Trim ( ),
          Value = Match.Groups [ "value" ].Value.Trim ( ),
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Description = "static readonly",
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index )
        };
        _Entries.Add ( Entry );
      }

      // ── Fields ────────────────────────────────────────────────
      foreach ( Match Match in Field_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Field,
          Language = Source_Language.CSharp,
          Data_Type = Match.Groups [ "type" ].Value.Trim ( ),
          Value = Match.Groups [ "value" ].Success ? Match.Groups [ "value" ].Value.Trim ( ) : "",
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index )
        };
        _Entries.Add ( Entry );
      }

      // ── Properties ────────────────────────────────────────────
      foreach ( Match Match in Property_Pattern.Matches ( Content ) )
      {
        // Exclude method signatures that the property pattern can spuriously match
        var Before_Match = Content.Substring ( Math.Max ( 0, Match.Index - 50 ), Math.Min ( 50, Match.Index ) );
        if ( Before_Match.Contains ( "(" ) )
          continue;

        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Property,
          Language = Source_Language.CSharp,
          Data_Type = Match.Groups [ "type" ].Value.Trim ( ),
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index )
        };
        _Entries.Add ( Entry );
      }

      // ── Methods ───────────────────────────────────────────────
      foreach ( Match Match in Methods_Pattern.Matches ( Content ) )
      {
        var Method_Name = Match.Groups [ "name" ].Value;
        var Return_Type = Match.Groups [ "return" ].Value.Trim ( );

        // Skip property accessors and type-declaration keywords
        if ( Method_Name == "get" || Method_Name == "set" || Method_Name == "add" || Method_Name == "remove" )
          continue;
        if ( Return_Type == "class" || Return_Type == "struct" || Return_Type == "interface" || Return_Type == "enum" )
          continue;
        if ( Return_Type == "namespace" || Return_Type == "using" )
          continue;
        if ( !Return_Type.Any ( Ch => char.IsLetterOrDigit ( Ch ) ) )
          continue;

        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Method_Name,
          Kind = Entry_Kind.Method,
          Language = Source_Language.CSharp,
          Data_Type = Return_Type,
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Modifiers = Match.Groups [ "modifiers" ].Value.Trim ( ),
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index ),
          Parameters = Parse_Parameters ( Match.Groups [ "params" ].Value )
        };
        var Body = Extract_Body ( Content, Match.Index );
        if ( Body != null )
        {
          var LC = Code_Metrics.Count_Lines ( Body );
          var Hal = Code_Metrics.Get_Halstead ( Body );

          Entry.Line_Count = LC.Total;
          Entry.Code_Lines = LC.Code;
          Entry.Comment_Lines = LC.Comment;
          Entry.Blank_Lines = LC.Blank;
          Entry.Mixed_Lines = LC.Mixed;
          Entry.Comment_Ratio = LC.Comment_Ratio;
          Entry.Cyclomatic_Complexity = Code_Metrics.Get_Cyclomatic_Complexity ( Body );
          Entry.Nesting_Depth = Code_Metrics.Get_Nesting_Depth ( Body );
          Entry.Halstead_Volume = Hal.Volume;
          Entry.Halstead_Difficulty = Hal.Difficulty;
          Entry.Maintainability_Index = Code_Metrics.Get_Maintainability_Index (
              Hal.Volume, Entry.Cyclomatic_Complexity, LC.Code );
        }
        _Entries.Add ( Entry );
      }

      // ── Constructors ──────────────────────────────────────────
      foreach ( Match Match in Constructor_Pattern.Matches ( Content ) )
      {
        var Ctor_Name = Match.Groups [ "name" ].Value;
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Ctor_Name,
          Kind = Entry_Kind.Constructor,
          Language = Source_Language.CSharp,
          Data_Type = Ctor_Name,
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Modifiers = Match.Groups [ "modifiers" ].Value.Trim ( ),
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index ),
          Parameters = Parse_Parameters ( Match.Groups [ "params" ].Value )
        };
        var Body = Extract_Body ( Content, Match.Index );
        if ( Body != null )
        {
          var LC = Code_Metrics.Count_Lines ( Body );
          var Hal = Code_Metrics.Get_Halstead ( Body );

          Entry.Line_Count = LC.Total;
          Entry.Code_Lines = LC.Code;
          Entry.Comment_Lines = LC.Comment;
          Entry.Blank_Lines = LC.Blank;
          Entry.Mixed_Lines = LC.Mixed;
          Entry.Comment_Ratio = LC.Comment_Ratio;
          Entry.Cyclomatic_Complexity = Code_Metrics.Get_Cyclomatic_Complexity ( Body );
          Entry.Nesting_Depth = Code_Metrics.Get_Nesting_Depth ( Body );
          Entry.Halstead_Volume = Hal.Volume;
          Entry.Halstead_Difficulty = Hal.Difficulty;
          Entry.Maintainability_Index = Code_Metrics.Get_Maintainability_Index (
              Hal.Volume, Entry.Cyclomatic_Complexity, LC.Code );
        }
        _Entries.Add ( Entry );
      }

      // ── Events ────────────────────────────────────────────────
      foreach ( Match Match in Event_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Event,
          Language = Source_Language.CSharp,
          Data_Type = Match.Groups [ "type" ].Value.Trim ( ),
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index )
        };
        _Entries.Add ( Entry );
      }

      // ── Delegates ─────────────────────────────────────────────
      foreach ( Match Match in Delegate_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Delegate,
          Language = Source_Language.CSharp,
          Data_Type = Match.Groups [ "return" ].Value.Trim ( ),
          File_Path = File_Path,
          Line_Number = Line_Number,
          Access_Modifier = Match.Groups [ "access" ].Value,
          Namespace = Get_Namespace_At_Position ( Namespace_Ranges, Match.Index ),
          Parameters = Parse_Parameters ( Match.Groups [ "params" ].Value )
        };
        _Entries.Add ( Entry );
      }
    }

    // -------------------------------------------------------------------------
    // Parse_Parameters
    // -------------------------------------------------------------------------
    // Parses a C# method parameter list string into a list of Parameter_Info
    // objects.
    //
    // The split on ',' is depth-aware: commas inside angle brackets, parentheses,
    // or square brackets (e.g. generic types such as Dictionary<string, int> or
    // Action<int, int>) are not treated as parameter separators.
    //
    // For each parameter token the method strips any leading modifier keyword
    // (ref/out/in/params), extracts any default value after '=', then splits the
    // remaining text on the last space to separate the type from the name.
    //
    // Parameters:
    //   Param_String - The raw parameter list text captured by a regex group,
    //                  e.g. "string File_Path, ref int Count, bool Flag = false".
    //
    // Returns:
    //   List<Parameter_Info> — empty when Param_String is null or whitespace.
    // -------------------------------------------------------------------------
    private List<Parameter_Info> Parse_Parameters ( string Param_String )
    {
      var Parameters = new List<Parameter_Info> ( );
      if ( string.IsNullOrWhiteSpace ( Param_String ) )
        return Parameters;

      // Split by comma, respecting generic type brackets
      var Param_Parts = new List<string> ( );
      int Depth = 0;
      int Start = 0;
      for ( int Count = 0; Count < Param_String.Length; Count++ )
      {
        char Chr = Param_String [ Count ];
        if ( Chr == '<' || Chr == '(' || Chr == '[' )
          Depth++;
        else if ( Chr == '>' || Chr == ')' || Chr == ']' )
          Depth--;
        else if ( Chr == ',' && Depth == 0 )
        {
          Param_Parts.Add ( Param_String.Substring ( Start, Count - Start ).Trim ( ) );
          Start = Count + 1;
        }
      }
      if ( Start < Param_String.Length )
        Param_Parts.Add ( Param_String.Substring ( Start ).Trim ( ) );

      foreach ( var Part in Param_Parts )
      {
        if ( string.IsNullOrWhiteSpace ( Part ) )
          continue;

        var Param = new Parameter_Info ( );
        var Param_Text = Part;

        // Strip leading modifier keyword
        foreach ( var Mod in new [ ] { "ref ", "out ", "in ", "params " } )
        {
          if ( Param_Text.StartsWith ( Mod ) )
          {
            Param.Modifier = Mod.Trim ( );
            Param_Text = Param_Text.Substring ( Mod.Length );
            break;
          }
        }

        // Extract default value
        var Equals_Pos = Param_Text.IndexOf ( '=' );
        if ( Equals_Pos > 0 )
        {
          Param.Default_Value = Param_Text.Substring ( Equals_Pos + 1 ).Trim ( );
          Param_Text = Param_Text.Substring ( 0, Equals_Pos ).Trim ( );
        }

        // Last word is the name; everything before it is the type
        var Last_Space = Param_Text.LastIndexOf ( ' ' );
        if ( Last_Space > 0 )
        {
          Param.Type = Param_Text.Substring ( 0, Last_Space ).Trim ( );
          Param.Name = Param_Text.Substring ( Last_Space + 1 ).Trim ( );
        }
        else
        {
          Param.Type = Param_Text;
          Param.Name = "";
        }

        Parameters.Add ( Param );
      }

      return Parameters;
    }

    // -------------------------------------------------------------------------
    // Parse_C_Cpp
    // -------------------------------------------------------------------------
    // Extracts all recognisable C/C++ data elements from Content and appends
    // them to _Entries. Processes elements in the following order:
    //
    //   1. #define macros    — object-like only; function-like macros are skipped
    //                          (detected by an '(' immediately after the name).
    //   2. Typedefs          — simple typedef aliases (not struct/enum typedefs,
    //                          which are handled by their own patterns).
    //   3. Structs           — typedef struct or plain struct with body; member
    //                          fields are parsed and stored as child entries.
    //   4. Enums             — typedef enum or plain enum with body; members
    //                          are parsed and stored as child entries.
    //   5. Const variables   — const-qualified variable declarations.
    //   6. Functions         — free functions; control-flow keywords (if/while/
    //                          for/switch) and type-declaration keywords are
    //                          filtered out. Code metrics are computed for each
    //                          function whose body can be extracted.
    //
    // Parameters:
    //   File_Path - Source file path stored on each entry.
    //   Content   - Full text of the source file.
    //   Lines     - Content pre-split on '\n' (reserved for future use).
    //   Language  - Source_Language.C or Source_Language.Cpp, stored on each entry.
    // -------------------------------------------------------------------------
    private void Parse_C_Cpp ( string File_Path, string Content, string [ ] Lines, Source_Language Language )
    {
      // ── #defines ──────────────────────────────────────────────
      foreach ( Match Match in Define_Pattern.Matches ( Content ) )
      {
        var Name = Match.Groups [ "name" ].Value;
        // Skip function-like macros (name immediately followed by '(')
        if ( Content.Substring ( Match.Index ).StartsWith ( $"#define {Name}(" ) )
          continue;

        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Name,
          Kind = Entry_Kind.Define,
          Language = Language,
          Data_Type = "macro",
          Value = Match.Groups [ "value" ].Success ? Match.Groups [ "value" ].Value.Trim ( ) : "",
          File_Path = File_Path,
          Line_Number = Line_Number
        };
        _Entries.Add ( Entry );
      }

      // ── Typedefs ──────────────────────────────────────────────
      foreach ( Match Match in Typedef_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Typedef,
          Language = Language,
          Data_Type = Match.Groups [ "type" ].Value.Trim ( ),
          File_Path = File_Path,
          Line_Number = Line_Number
        };
        _Entries.Add ( Entry );
      }

      // ── Structs ───────────────────────────────────────────────
      foreach ( Match Match in Structure_Pattern.Matches ( Content ) )
      {
        // Prefer the tag name; fall back to the typedef alias
        var Name = Match.Groups [ "name" ].Success && !string.IsNullOrWhiteSpace ( Match.Groups [ "name" ].Value )
            ? Match.Groups [ "name" ].Value
            : Match.Groups [ "alias" ].Value;

        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Name,
          Kind = Entry_Kind.Struct,
          Language = Language,
          Data_Type = "struct",
          File_Path = File_Path,
          Line_Number = Line_Number
        };

        var Body = Match.Groups [ "body" ].Value;
        foreach ( Match Member_Match in Member_Pattern_2.Matches ( Body ) )
        {
          var Member_Entry = new Data_Dictionary_Entry
          {
            Name = Member_Match.Groups [ "name" ].Value,
            Kind = Entry_Kind.Field,
            Language = Language,
            Data_Type = Member_Match.Groups [ "type" ].Value.Trim ( ) +
                        ( Member_Match.Groups [ "array" ].Success
                            ? $"[{Member_Match.Groups [ "array" ].Value}]"
                            : "" ),
            File_Path = File_Path,
            Parent_Type = Name
          };
          Entry.Members.Add ( Member_Entry );
          _Entries.Add ( Member_Entry );
        }
        _Entries.Add ( Entry );
      }

      // ── Enums ─────────────────────────────────────────────────
      foreach ( Match Match in Enumeration_Pattern_2.Matches ( Content ) )
      {
        var Name = Match.Groups [ "name" ].Success && !string.IsNullOrWhiteSpace ( Match.Groups [ "name" ].Value )
            ? Match.Groups [ "name" ].Value
            : Match.Groups [ "alias" ].Value;

        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Enum_Entry = new Data_Dictionary_Entry
        {
          Name = Name,
          Kind = Entry_Kind.Enum,
          Language = Language,
          Data_Type = "enum",
          File_Path = File_Path,
          Line_Number = Line_Number
        };

        var Body = Match.Groups [ "body" ].Value;
        foreach ( Match Member_Match in Member_Pattern_3.Matches ( Body ) )
        {
          if ( !string.IsNullOrWhiteSpace ( Member_Match.Groups [ "name" ].Value ) )
          {
            var Member_Entry = new Data_Dictionary_Entry
            {
              Name = Member_Match.Groups [ "name" ].Value,
              Kind = Entry_Kind.Enum_Member,
              Language = Language,
              Data_Type = Name,
              Value = Member_Match.Groups [ "value" ].Success ? Member_Match.Groups [ "value" ].Value.Trim ( ) : "",
              File_Path = File_Path,
              Parent_Type = Name
            };
            Enum_Entry.Members.Add ( Member_Entry );
            _Entries.Add ( Member_Entry );
          }
        }
        _Entries.Add ( Enum_Entry );
      }

      // ── Const variables ───────────────────────────────────────
      foreach ( Match Match in Constant_Variable_Pattern.Matches ( Content ) )
      {
        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Match.Groups [ "name" ].Value,
          Kind = Entry_Kind.Constant,
          Language = Language,
          Data_Type = Match.Groups [ "type" ].Value.Trim ( ),
          Value = Match.Groups [ "value" ].Value.Trim ( ),
          File_Path = File_Path,
          Line_Number = Line_Number
        };
        _Entries.Add ( Entry );
      }

      // ── Functions ─────────────────────────────────────────────
      foreach ( Match Match in Function_Pattern.Matches ( Content ) )
      {
        var Func_Name = Match.Groups [ "name" ].Value;
        var Return_Type = Match.Groups [ "return" ].Value.Trim ( );

        // Strip leading whitespace/pointer characters from return type
        Return_Type = Regex.Replace ( Return_Type, @"^[\s\*]+(?=\w)", "" ).Trim ( );

        // Skip control-flow keywords and type-declaration keywords
        if ( Func_Name == "if" || Func_Name == "while" || Func_Name == "for" || Func_Name == "switch" )
          continue;
        if ( Return_Type == "struct" || Return_Type == "enum" || Return_Type == "typedef" )
          continue;
        if ( Return_Type.Contains ( "#" ) )
          continue;
        if ( !Return_Type.Any ( Ch => char.IsLetterOrDigit ( Ch ) ) )
          continue;

        var Line_Number = Get_Line_Number ( Content, Match.Index );
        var Entry = new Data_Dictionary_Entry
        {
          Name = Func_Name,
          Kind = Entry_Kind.Method,
          Language = Language,
          Data_Type = Return_Type,
          File_Path = File_Path,
          Line_Number = Line_Number,
          Parameters = Parse_C_Parameters ( Match.Groups [ "params" ].Value )
        };

        var Body = Extract_Body ( Content, Match.Index );
        if ( Body != null )
        {
          var LC = Code_Metrics.Count_Lines ( Body );
          var Hal = Code_Metrics.Get_Halstead ( Body );

          Entry.Line_Count = LC.Total;
          Entry.Code_Lines = LC.Code;
          Entry.Comment_Lines = LC.Comment;
          Entry.Blank_Lines = LC.Blank;
          Entry.Mixed_Lines = LC.Mixed;
          Entry.Comment_Ratio = LC.Comment_Ratio;
          Entry.Cyclomatic_Complexity = Code_Metrics.Get_Cyclomatic_Complexity ( Body );
          Entry.Nesting_Depth = Code_Metrics.Get_Nesting_Depth ( Body );
          Entry.Halstead_Volume = Hal.Volume;
          Entry.Halstead_Difficulty = Hal.Difficulty;
          Entry.Maintainability_Index = Code_Metrics.Get_Maintainability_Index (
              Hal.Volume, Entry.Cyclomatic_Complexity, LC.Code );
        }
        _Entries.Add ( Entry );
      }
    }

    // -------------------------------------------------------------------------
    // Parse_C_Parameters
    // -------------------------------------------------------------------------
    // Parses a C/C++ function parameter list string into a list of
    // Parameter_Info objects.
    //
    // Handles the three common pointer/name layouts:
    //   "int count"     → last space separates type and name
    //   "int *ptr"      → last '*' separates type and name
    //   "char buf[32]"  → array brackets are moved from the name to the type
    //
    // A parameter of exactly "void" (or whitespace-only) returns an empty list,
    // consistent with C's "no parameters" declaration convention.
    //
    // Parameters:
    //   Param_String - The raw parameter list text from the regex capture,
    //                  e.g. "int count, char *buf, float values[4]".
    //
    // Returns:
    //   List<Parameter_Info> — empty when Param_String is null, whitespace,
    //   or the string "void".
    // -------------------------------------------------------------------------
    private List<Parameter_Info> Parse_C_Parameters ( string Param_String )
    {
      var Parameters = new List<Parameter_Info> ( );

      if ( string.IsNullOrWhiteSpace ( Param_String ) || Param_String.Trim ( ) == "void" )
        return Parameters;

      var Parts = Param_String.Split ( ',' );
      foreach ( var Part in Parts )
      {
        var Trimmed = Part.Trim ( );
        if ( string.IsNullOrWhiteSpace ( Trimmed ) )
          continue;

        var Param = new Parameter_Info ( );
        var Last_Space = Trimmed.LastIndexOf ( ' ' );
        var Last_Star = Trimmed.LastIndexOf ( '*' );

        if ( Last_Space > Last_Star )
        {
          Param.Type = Trimmed.Substring ( 0, Last_Space ).Trim ( );
          Param.Name = Trimmed.Substring ( Last_Space + 1 ).Trim ( );
        }
        else if ( Last_Star >= 0 )
        {
          Param.Type = Trimmed.Substring ( 0, Last_Star + 1 ).Trim ( );
          Param.Name = Trimmed.Substring ( Last_Star + 1 ).Trim ( );
        }
        else
        {
          Param.Type = Trimmed;
          Param.Name = "";
        }

        // Move array brackets from the name to the type
        var Bracket_Pos = Param.Name.IndexOf ( '[' );
        if ( Bracket_Pos > 0 )
        {
          Param.Type += Param.Name.Substring ( Bracket_Pos );
          Param.Name = Param.Name.Substring ( 0, Bracket_Pos );
        }

        Parameters.Add ( Param );
      }

      return Parameters;
    }

    // -------------------------------------------------------------------------
    // Get_Line_Number
    // -------------------------------------------------------------------------
    // Returns the 1-based line number corresponding to a character offset within
    // Content by counting the number of newline characters that precede Position.
    //
    // Parameters:
    //   Content  - Full source file text.
    //   Position - Zero-based character index within Content.
    //
    // Returns:
    //   1-based line number (minimum 1).
    // -------------------------------------------------------------------------
    private int Get_Line_Number ( string Content, int Position )
    {
      return Content.Substring ( 0, Position ).Count ( C => C == '\n' ) + 1;
    }

    // -------------------------------------------------------------------------
    // Parse_Namespace_Ranges
    // -------------------------------------------------------------------------
    // Scans Content for namespace declarations and returns a list of
    // (Start, End, Name) tuples that record the character range each namespace
    // block occupies.
    //
    // Two declaration styles are handled:
    //
    //   File-scoped (C# 10+):  "namespace Foo.Bar;"
    //     The range spans from the declaration to the end of the file.
    //     Detection short-circuits: if a file-scoped namespace is found the
    //     function returns immediately without checking for block namespaces.
    //
    //   Block-scoped:          "namespace Foo.Bar { ... }"
    //     The closing brace is located by walking forward and counting brace
    //     depth. Nested namespaces each produce their own entry, enabling
    //     Get_Namespace_At_Position to resolve the innermost enclosing namespace
    //     for any given offset.
    //
    // Parameters:
    //   Content - Full source file text.
    //
    // Returns:
    //   List of (Start, End, Name) tuples ordered by discovery.
    //   Returns an empty list if no namespace declarations are found.
    // -------------------------------------------------------------------------
    private List<(int Start, int End, string Name)> Parse_Namespace_Ranges ( string Content )
    {
      var Ranges = new List<(int Start, int End, string Name)> ( );

      // Check for file-scoped namespace first (C# 10+)
      var File_Scoped_Pattern = new Regex ( @"namespace\s+([\w.]+)\s*;", RegexOptions.Multiline );
      var File_Scoped_Match = File_Scoped_Pattern.Match ( Content );

      if ( File_Scoped_Match.Success )
      {
        Ranges.Add ( (File_Scoped_Match.Index, Content.Length, File_Scoped_Match.Groups [ 1 ].Value) );
        return Ranges;
      }

      // Block-scoped namespaces
      foreach ( Match Match in Block_Pattern.Matches ( Content ) )
      {
        int Start = Match.Index;
        string Name = Match.Groups [ 1 ].Value;
        int Brace_Start = Match.Index + Match.Length - 1;

        int Depth = 1;
        int End = Content.Length;
        for ( int Count = Brace_Start + 1; Count < Content.Length && Depth > 0; Count++ )
        {
          if ( Content [ Count ] == '{' )
            Depth++;
          else if ( Content [ Count ] == '}' )
            Depth--;
          if ( Depth == 0 )
            End = Count;
        }

        Ranges.Add ( (Start, End, Name) );
      }

      return Ranges;
    }

    // -------------------------------------------------------------------------
    // Get_Namespace_At_Position
    // -------------------------------------------------------------------------
    // Returns the name of the innermost namespace that contains Position.
    //
    // When multiple namespace ranges overlap at Position (e.g. nested namespaces)
    // the range whose Name is longest is preferred on the assumption that a longer
    // qualified name represents a more deeply nested (more specific) namespace.
    //
    // Parameters:
    //   Ranges   - List of (Start, End, Name) tuples from Parse_Namespace_Ranges.
    //   Position - Character offset to test for namespace containment.
    //
    // Returns:
    //   The namespace name string, or string.Empty if Position falls outside all
    //   known namespace ranges (global scope).
    // -------------------------------------------------------------------------
    private string Get_Namespace_At_Position ( List<(int Start, int End, string Name)> Ranges, int Position )
    {
      string Result = string.Empty;
      foreach ( var (Start, End, Name) in Ranges )
      {
        if ( Position >= Start && Position <= End )
        {
          // Prefer the more specific (longer) namespace name for nested scopes
          if ( string.IsNullOrEmpty ( Result ) || Name.Length > Result.Length )
            Result = Name;
        }
      }
      return Result;
    }

    // -------------------------------------------------------------------------
    // Build_Indexes
    // -------------------------------------------------------------------------
    // Iterates _Entries and populates the four lookup dictionaries used by the
    // query methods.
    //
    // Index built:
    //   _Entries_By_File      - keyed by File_Path (exact string).
    //   _Entries_By_Kind      - keyed by Entry_Kind enum value.
    //   _Entries_By_Name      - keyed by fully qualified name:
    //                             Parent_Type.Name  when Parent_Type is set,
    //                             Name              otherwise.
    //                           Last-write wins for duplicate names.
    //   _Entries_By_Namespace - keyed by Namespace, or "(global)" when
    //                           Namespace is null or empty.
    //
    // Called once at the end of Scan_Directory after all files have been parsed.
    // -------------------------------------------------------------------------
    private void Build_Indexes ( )
    {
      foreach ( var Entry in _Entries )
      {
        // Index by file
        if ( !_Entries_By_File.ContainsKey ( Entry.File_Path ) )
          _Entries_By_File [ Entry.File_Path ] = new List<Data_Dictionary_Entry> ( );
        _Entries_By_File [ Entry.File_Path ].Add ( Entry );

        // Index by kind
        if ( !_Entries_By_Kind.ContainsKey ( Entry.Kind ) )
          _Entries_By_Kind [ Entry.Kind ] = new List<Data_Dictionary_Entry> ( );
        _Entries_By_Kind [ Entry.Kind ].Add ( Entry );

        // Index by fully qualified name
        var Qualified_Name = string.IsNullOrEmpty ( Entry.Parent_Type )
            ? Entry.Name
            : $"{Entry.Parent_Type}.{Entry.Name}";
        _Entries_By_Name [ Qualified_Name ] = Entry;

        // Index by namespace
        var Name_Space = string.IsNullOrEmpty ( Entry.Namespace ) ? "(global)" : Entry.Namespace;
        if ( !_Entries_By_Namespace.ContainsKey ( Name_Space ) )
          _Entries_By_Namespace [ Name_Space ] = new List<Data_Dictionary_Entry> ( );
        _Entries_By_Namespace [ Name_Space ].Add ( Entry );
      }
    }


    // =========================================================================
    // Query Methods
    // =========================================================================

    // -------------------------------------------------------------------------
    // Get_By_Kind
    // -------------------------------------------------------------------------
    // Returns all entries of the specified Entry_Kind.
    //
    // Parameters:
    //   Kind - The entry kind to retrieve.
    //
    // Returns:
    //   The list of matching entries, or an empty enumerable if none exist.
    // -------------------------------------------------------------------------
    public IEnumerable<Data_Dictionary_Entry> Get_By_Kind ( Entry_Kind Kind )
    {
      return _Entries_By_Kind.TryGetValue ( Kind, out var List ) ? List : Enumerable.Empty<Data_Dictionary_Entry> ( );
    }

    // -------------------------------------------------------------------------
    // Get_By_File
    // -------------------------------------------------------------------------
    // Returns all entries extracted from the specified source file.
    //
    // File_Path is normalised to a full absolute path before lookup so that
    // relative paths passed by the caller resolve correctly against the paths
    // stored during scanning.
    //
    // Parameters:
    //   File_Path - Absolute or relative path to the source file.
    //
    // Returns:
    //   The list of entries from that file, or an empty enumerable if the file
    //   was not scanned or contained no recognised elements.
    // -------------------------------------------------------------------------
    public IEnumerable<Data_Dictionary_Entry> Get_By_File ( string File_Path )
    {
      var Full_Path = Path.GetFullPath ( File_Path );
      return _Entries_By_File.TryGetValue ( Full_Path, out var List ) ? List : Enumerable.Empty<Data_Dictionary_Entry> ( );
    }

    // -------------------------------------------------------------------------
    // Get_By_Name
    // -------------------------------------------------------------------------
    // Performs a direct lookup by fully qualified name.
    //
    // The key format matches what Build_Indexes stores:
    //   "Parent_Type.Name"  when the entry has a parent (enum member, struct field)
    //   "Name"              for top-level entries
    //
    // Parameters:
    //   Name - The fully qualified name to look up.
    //
    // Returns:
    //   The matching Data_Dictionary_Entry, or null if not found.
    // -------------------------------------------------------------------------
    public Data_Dictionary_Entry? Get_By_Name ( string Name )
    {
      return _Entries_By_Name.TryGetValue ( Name, out var Entry ) ? Entry : null;
    }

    // -------------------------------------------------------------------------
    // Search
    // -------------------------------------------------------------------------
    // Searches all entries whose Name matches the given regex pattern.
    //
    // Parameters:
    //   Pattern        - A regular expression pattern tested against entry names.
    //   Case_Sensitive - When false (default) the match is case-insensitive.
    //
    // Returns:
    //   All entries whose Name satisfies the pattern.
    // -------------------------------------------------------------------------
    public IEnumerable<Data_Dictionary_Entry> Search ( string Pattern, bool Case_Sensitive = false )
    {
      var Regex = new Regex ( Pattern, Case_Sensitive ? RegexOptions.None : RegexOptions.IgnoreCase );
      return _Entries.Where ( E => Regex.IsMatch ( E.Name ) );
    }

    // --- Convenience kind wrappers -------------------------------------------
    // Each of the following delegates to Get_By_Kind with the appropriate
    // Entry_Kind value. Get_Constants also includes Define entries so that
    // C/C++ #define macros are returned alongside C# const fields.

    public IEnumerable<Data_Dictionary_Entry> Get_Classes ( ) => Get_By_Kind ( Entry_Kind.Class );
    public IEnumerable<Data_Dictionary_Entry> Get_Structs ( ) => Get_By_Kind ( Entry_Kind.Struct );
    public IEnumerable<Data_Dictionary_Entry> Get_Enums ( ) => Get_By_Kind ( Entry_Kind.Enum );
    public IEnumerable<Data_Dictionary_Entry> Get_Properties ( ) => Get_By_Kind ( Entry_Kind.Property );
    public IEnumerable<Data_Dictionary_Entry> Get_Fields ( ) => Get_By_Kind ( Entry_Kind.Field );
    public IEnumerable<Data_Dictionary_Entry> Get_Methods ( ) => Get_By_Kind ( Entry_Kind.Method );
    public IEnumerable<Data_Dictionary_Entry> Get_Constructors ( ) => Get_By_Kind ( Entry_Kind.Constructor );
    public IEnumerable<Data_Dictionary_Entry> Get_Events ( ) => Get_By_Kind ( Entry_Kind.Event );
    public IEnumerable<Data_Dictionary_Entry> Get_Delegates ( ) => Get_By_Kind ( Entry_Kind.Delegate );

    public IEnumerable<Data_Dictionary_Entry> Get_Constants ( ) =>
        Get_By_Kind ( Entry_Kind.Constant ).Concat ( Get_By_Kind ( Entry_Kind.Define ) );


    // =========================================================================
    // Namespace Query Methods
    // =========================================================================

    // -------------------------------------------------------------------------
    // Get_Namespaces
    // -------------------------------------------------------------------------
    // Returns all unique namespace strings found across the scanned codebase,
    // sorted alphabetically. Includes the synthetic "(global)" key used for
    // entries that fall outside any namespace declaration.
    // -------------------------------------------------------------------------
    public IEnumerable<string> Get_Namespaces ( )
    {
      return _Entries_By_Namespace.Keys.OrderBy ( N => N );
    }

    // -------------------------------------------------------------------------
    // Get_By_Namespace
    // -------------------------------------------------------------------------
    // Returns all entries belonging to an exact namespace name.
    //
    // Use "(global)" to retrieve entries that have no namespace.
    //
    // Parameters:
    //   Namespace_Name - Exact namespace string to match.
    //
    // Returns:
    //   Matching entries, or an empty enumerable if the namespace was not found.
    // -------------------------------------------------------------------------
    public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace ( string Namespace_Name )
    {
      return _Entries_By_Namespace.TryGetValue ( Namespace_Name, out var List )
          ? List
          : Enumerable.Empty<Data_Dictionary_Entry> ( );
    }

    // -------------------------------------------------------------------------
    // Get_By_Namespace_Pattern
    // -------------------------------------------------------------------------
    // Returns all entries from namespaces whose names match a wildcard pattern.
    //
    // The pattern supports a single wildcard token '*' which is expanded to '.*'
    // in the underlying regex, enabling prefix matches such as "MyApp.*".
    // Matching is case-insensitive. No other wildcard characters are supported.
    //
    // Parameters:
    //   Pattern - Wildcard namespace pattern, e.g. "MyApp.*", "*.Data".
    //
    // Returns:
    //   All entries from all matching namespaces, flattened into a single
    //   sequence. Returns an empty enumerable if no namespaces match.
    // -------------------------------------------------------------------------
    public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace_Pattern ( string Pattern )
    {
      var Regex_Pattern = "^" + Regex.Escape ( Pattern ).Replace ( "\\*", ".*" ) + "$";
      var Regex_Expression = new Regex ( Regex_Pattern, RegexOptions.IgnoreCase );

      return _Entries_By_Namespace
          .Where ( Kvp => Regex_Expression.IsMatch ( Kvp.Key ) )
          .SelectMany ( Kvp => Kvp.Value );
    }

    // -------------------------------------------------------------------------
    // Get_By_Namespace_And_Kind
    // -------------------------------------------------------------------------
    // Returns entries that belong to the specified namespace AND are of the
    // specified Entry_Kind.
    //
    // Parameters:
    //   Namespace_Name - Exact namespace string to match (see Get_By_Namespace).
    //   Kind           - Entry kind to filter by.
    //
    // Returns:
    //   Filtered entries, or an empty enumerable if none match.
    // -------------------------------------------------------------------------
    public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace_And_Kind ( string Namespace_Name, Entry_Kind Kind )
    {
      return Get_By_Namespace ( Namespace_Name ).Where ( E => E.Kind == Kind );
    }

    // -------------------------------------------------------------------------
    // Get_Namespace_Summary
    // -------------------------------------------------------------------------
    // Returns a dictionary mapping each namespace name to the count of entries
    // it contains, sorted alphabetically by namespace name.
    //
    // Returns:
    //   Dictionary<string, int> — namespace name → entry count.
    // -------------------------------------------------------------------------
    public Dictionary<string, int> Get_Namespace_Summary ( )
    {
      return _Entries_By_Namespace
          .ToDictionary ( Kvp => Kvp.Key, Kvp => Kvp.Value.Count )
          .OrderBy ( Kvp => Kvp.Key )
          .ToDictionary ( Kvp => Kvp.Key, Kvp => Kvp.Value );
    }


    // =========================================================================
    // Export Methods
    // =========================================================================

    // -------------------------------------------------------------------------
    // To_Json
    // -------------------------------------------------------------------------
    // Serialises the entire data dictionary to a JSON string.
    //
    // The exported object includes scan metadata (root directory, scan time,
    // file count), a per-kind count summary, a namespace summary, and the full
    // entry list. Enum values are serialised as strings via JsonStringEnumConverter.
    //
    // The Entries filter expression retains top-level entries and excludes
    // Enum_Member and Field entries that have a Parent_Type (i.e. are already
    // represented as children of their parent entry's Members list), avoiding
    // duplication in the flat export list.
    //
    // Parameters:
    //   Indented - When true (default) the JSON is pretty-printed.
    //
    // Returns:
    //   A JSON string representing the complete data dictionary.
    // -------------------------------------------------------------------------
    public string To_Json ( bool Indented = true )
    {
      var Export_Data = new
      {
        Root_Directory,
        Scan_Time,
        Total_Files_Scanned,
        Total_Entries = _Entries.Count,
        Summary = new
        {
          Classes = Get_By_Kind ( Entry_Kind.Class ).Count ( ),
          Structs = Get_By_Kind ( Entry_Kind.Struct ).Count ( ),
          Interfaces = Get_By_Kind ( Entry_Kind.Interface ).Count ( ),
          Enums = Get_By_Kind ( Entry_Kind.Enum ).Count ( ),
          Enum_Members = Get_By_Kind ( Entry_Kind.Enum_Member ).Count ( ),
          Constants = Get_By_Kind ( Entry_Kind.Constant ).Count ( ),
          Defines = Get_By_Kind ( Entry_Kind.Define ).Count ( ),
          Fields = Get_By_Kind ( Entry_Kind.Field ).Count ( ),
          Properties = Get_By_Kind ( Entry_Kind.Property ).Count ( ),
          Methods = Get_By_Kind ( Entry_Kind.Method ).Count ( ),
          Constructors = Get_By_Kind ( Entry_Kind.Constructor ).Count ( ),
          Events = Get_By_Kind ( Entry_Kind.Event ).Count ( ),
          Delegates = Get_By_Kind ( Entry_Kind.Delegate ).Count ( ),
          Typedefs = Get_By_Kind ( Entry_Kind.Typedef ).Count ( )
        },
        Namespaces = Get_Namespace_Summary ( ),
        Entries = _Entries.Where ( E => E.Kind != Entry_Kind.Enum_Member && E.Kind != Entry_Kind.Field
                                        || !string.IsNullOrEmpty ( E.Parent_Type ) == false )
      };

      var Options = new JsonSerializerOptions
      {
        WriteIndented = Indented,
        Converters = { new JsonStringEnumConverter ( ) }
      };

      return JsonSerializer.Serialize ( Export_Data, Options );
    }

    // -------------------------------------------------------------------------
    // Save_To_Json
    // -------------------------------------------------------------------------
    // Serialises the data dictionary to JSON and writes it to a file.
    //
    // Parameters:
    //   File_Path - Destination file path. The file is created or overwritten.
    //   Indented  - When true (default) the JSON is pretty-printed.
    // -------------------------------------------------------------------------
    public void Save_To_Json ( string File_Path, bool Indented = true )
    {
      File.WriteAllText ( File_Path, To_Json ( Indented ) );
    }

    // -------------------------------------------------------------------------
    // Generate_Summary
    // -------------------------------------------------------------------------
    // Builds and returns a multi-section plain-text summary report of the
    // scanned codebase.
    //
    // Sections produced (in order):
    //   1.  Scan metadata        — root directory, scan time, file and entry counts.
    //   2.  Element counts       — per-kind breakdown.
    //   3.  Namespace summary    — entry count per namespace.
    //   4.  Top 10 complex methods      — ranked by cyclomatic complexity.
    //   5.  Top 10 longest methods      — ranked by total line count.
    //   6.  Top 10 deepest nesting      — ranked by max brace depth.
    //   7.  Methods with 5+ parameters  — parameter-heavy method candidates.
    //   8.  God classes (20+ members)   — classes doing too much.
    //   9.  Duplicate method names      — same name appearing in 3+ locations.
    //   10. Dead code candidates        — private methods with no other scan reference.
    //   11. Comment coverage            — project-wide ratio plus best/worst documented.
    //   12. Maintainability index       — lowest 10 methods (hardest to maintain).
    //   13. Technical debt estimate     — hours derived from MI and code line counts.
    //   14. File level summary          — top 15 files by total method lines.
    //
    // Returns:
    //   The complete report as a single newline-joined string, ready for
    //   Console.WriteLine or file output.
    // -------------------------------------------------------------------------
    public string Generate_Summary ( )
    {
      var Lines = new List<string>
      {
        "=".PadRight ( 70, '=' ),
        " DATA DICTIONARY SUMMARY",
        "=".PadRight ( 70, '=' ),
        $" Root Directory:     {Root_Directory}",
        $" Scan Time:          {Scan_Time:yyyy-MM-dd HH:mm:ss}",
        $" Files Scanned:      {Total_Files_Scanned}",
        $" Total Entries:      {_Entries.Count}",
        "-".PadRight ( 70, '-' ),
        " ELEMENT COUNTS:",
        "-".PadRight ( 70, '-' ),
        $"   Classes:          {Get_By_Kind ( Entry_Kind.Class ).Count ( )}",
        $"   Structs:          {Get_By_Kind ( Entry_Kind.Struct ).Count ( )}",
        $"   Interfaces:       {Get_By_Kind ( Entry_Kind.Interface ).Count ( )}",
        $"   Enums:            {Get_By_Kind ( Entry_Kind.Enum ).Count ( )}",
        $"   Enum Members:     {Get_By_Kind ( Entry_Kind.Enum_Member ).Count ( )}",
        $"   Constants:        {Get_By_Kind ( Entry_Kind.Constant ).Count ( )}",
        $"   #Defines:         {Get_By_Kind ( Entry_Kind.Define ).Count ( )}",
        $"   Fields:           {Get_By_Kind ( Entry_Kind.Field ).Count ( )}",
        $"   Properties:       {Get_By_Kind ( Entry_Kind.Property ).Count ( )}",
        $"   Methods:          {Get_By_Kind ( Entry_Kind.Method ).Count ( )}",
        $"   Constructors:     {Get_By_Kind ( Entry_Kind.Constructor ).Count ( )}",
        $"   Events:           {Get_By_Kind ( Entry_Kind.Event ).Count ( )}",
        $"   Delegates:        {Get_By_Kind ( Entry_Kind.Delegate ).Count ( )}",
        $"   Typedefs:         {Get_By_Kind ( Entry_Kind.Typedef ).Count ( )}",
      };

      // ── Namespace Summary ─────────────────────────────────────────────────
      Lines.Add ( "-".PadRight ( 70, '-' ) );
      Lines.Add ( " NAMESPACES:" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );
      foreach ( var Kvp in Get_Namespace_Summary ( ) )
        Lines.Add ( $"   {Kvp.Key,-40} {Kvp.Value,5} entries" );

      // ── Complexity ────────────────────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " TOP 10 COMPLEX METHODS:" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Complex_Methods = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method )
          .OrderByDescending ( E => E.Cyclomatic_Complexity )
          .Take ( 10 )
          .ToList ( );

      foreach ( var M in Complex_Methods )
        Lines.Add ( $"   {M.Name,-40} Complexity ={M.Cyclomatic_Complexity,3}  {Code_Metrics.Rate_Complexity ( M.Cyclomatic_Complexity )}" );

      // ── Longest Methods ───────────────────────────────────────────────────
      Lines.Add ( "-".PadRight ( 70, '-' ) );
      Lines.Add ( " TOP 10 LONGEST METHODS:" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Long_Methods = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method )
          .OrderByDescending ( E => E.Line_Count )
          .Take ( 10 )
          .ToList ( );

      int LM_Col = Math.Max ( 10, Long_Methods.Any ( ) ? Long_Methods.Max ( M => M.Name.Length ) : 10 );
      foreach ( var M in Long_Methods )
        Lines.Add ( $"   {M.Name.PadRight ( LM_Col )} Lines ={M.Line_Count,5}  {Code_Metrics.Rate_Line_Count ( M.Line_Count )}" );

      // ── Deepest Nesting ───────────────────────────────────────────────────
      Lines.Add ( "-".PadRight ( 70, '-' ) );
      Lines.Add ( " TOP 10 DEEPEST NESTING:" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Deepest = _Entries
          .Where ( E => ( E.Kind == Entry_Kind.Method || E.Kind == Entry_Kind.Constructor )
                        && E.Nesting_Depth > 0 )
          .OrderByDescending ( E => E.Nesting_Depth )
          .Take ( 10 )
          .ToList ( );

      int DN_Col = Math.Max ( 10, Deepest.Any ( ) ? Deepest.Max ( M => M.Name.Length ) : 10 );
      foreach ( var M in Deepest )
      {
        var Nesting_Rating = M.Nesting_Depth switch
        {
          <= 2 => "Fine",
          <= 4 => "Moderate",
          <= 6 => "Deep — consider refactor",
          _ => "Very Deep — refactor now"
        };
        Lines.Add ( $"   {M.Name.PadRight ( DN_Col )} Depth ={M.Nesting_Depth,3}  {Nesting_Rating}" );
      }

      // ── Parameter Counts ──────────────────────────────────────────────────
      Lines.Add ( "-".PadRight ( 70, '-' ) );
      Lines.Add ( " METHODS WITH 5+ PARAMETERS:" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Param_Heavy = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method && E.Parameter_Count > 4 )
          .OrderByDescending ( E => E.Parameter_Count )
          .ToList ( );

      int PH_Col = Math.Max ( 10, Param_Heavy.Any ( ) ? Param_Heavy.Max ( M => M.Name.Length ) : 10 );
      foreach ( var M in Param_Heavy )
        Lines.Add ( $"   {M.Name.PadRight ( PH_Col )} Parameters ={M.Parameter_Count,3}  {Code_Metrics.Rate_Param_Count ( M.Parameter_Count )}" );

      // ── God Classes ───────────────────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " GOD CLASSES (20+ members — doing too much):" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Class_Member_Counts = _Entries
          .Where ( E => !string.IsNullOrEmpty ( E.Parent_Type ) )
          .GroupBy ( E => E.Parent_Type )
          .Select ( G => new { Name = G.Key, Count = G.Count ( ) } )
          .Where ( C => C.Count >= 20 )
          .OrderByDescending ( C => C.Count )
          .ToList ( );

      int GC_Col = Math.Max ( 10, Class_Member_Counts.Any ( ) ? Class_Member_Counts.Max ( C => C.Name.Length ) : 10 );
      foreach ( var C in Class_Member_Counts )
      {
        var Rating = C.Count switch
        {
          >= 50 => "Massive — split immediately",
          >= 35 => "Very Large — split soon",
          _ => "Large — monitor"
        };
        Lines.Add ( $"   {C.Name.PadRight ( GC_Col )} Members ={C.Count,4}  {Rating}" );
      }
      if ( !Class_Member_Counts.Any ( ) )
        Lines.Add ( "   None found." );

      // ── Duplicate Method Names ────────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " DUPLICATE METHOD NAMES (same name in 3+ classes):" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Duplicate_Methods = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method )
          .GroupBy ( E => E.Name )
          .Where ( G => G.Count ( ) >= 3 )
          .OrderByDescending ( G => G.Count ( ) )
          .ToList ( );

      int DM_Col = Math.Max ( 10, Duplicate_Methods.Any ( ) ? Duplicate_Methods.Max ( G => G.Key.Length ) : 10 );
      foreach ( var G in Duplicate_Methods )
      {
        Lines.Add ( $"   {G.Key.PadRight ( DM_Col )} appears {G.Count ( ),3}x" );
        foreach ( var M in G.Take ( 5 ) )
          Lines.Add ( $"      └─ {Path.GetFileName ( M.File_Path )}" );
        if ( G.Count ( ) > 5 )
          Lines.Add ( $"      └─ ... and {G.Count ( ) - 5} more" );
      }
      if ( !Duplicate_Methods.Any ( ) )
        Lines.Add ( "   None found." );



      var Files = Directory.GetFiles ( Root_Directory, "*.designer.cs", SearchOption.AllDirectories );
      foreach ( var F in Files )
        System.Diagnostics.Debug.WriteLine ( F );

      var Wired_Methods = Collect_Designer_Wired_Methods ( );

    

      // Temporary debug — remove after confirming
      foreach ( var Name in Wired_Methods )
        System.Diagnostics.Debug.WriteLine ( $"Wired: {Name}" );
      System.Diagnostics.Debug.WriteLine ( $"Total wired: {Wired_Methods.Count}" );

      // ── Dead Code Candidates ──────────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " DEAD CODE CANDIDATES (private methods not referenced in scan):" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

    

      var Dead_Candidates = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method
                        && E.Access_Modifier == "private"
                        && E.Line_Count > 3 )
          .Where ( M => _Entries.Count ( E => E.Name == M.Name ) == 1 )
          .Where ( M => !Wired_Methods.Contains ( M.Name ) )
          .OrderByDescending ( M => M.Line_Count )
          .Take ( 20 )
          .ToList ( );

      int DC_Col = Math.Max ( 10, Dead_Candidates.Any ( ) ? Dead_Candidates.Max ( M => M.Name.Length ) : 10 );
      foreach ( var M in Dead_Candidates )
        Lines.Add ( $"   {M.Name.PadRight ( DC_Col )} Lines ={M.Line_Count,4}  {Path.GetFileName ( M.File_Path )}" );

      if ( !Dead_Candidates.Any ( ) )
        Lines.Add ( "   None found." );

      Lines.Add ( "" );

     Lines.Add ( "   Note: Designer.cs event wires excluded. Verify remaining manually." );



      // ── Event Handler Methods ─────────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " EVENT HANDLER METHODS (wired via Designer.cs):" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Event_Handler_Methods = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method
                        && Wired_Methods.Contains ( E.Name )
                        && E.Line_Count > 0 )
          .OrderByDescending ( M => M.Line_Count )
          .ToList ( );

      int EH_Col = Math.Max ( 10, Event_Handler_Methods.Any ( )
          ? Event_Handler_Methods.Max ( M => M.Name.Length ) : 10 );

      foreach ( var M in Event_Handler_Methods )
        Lines.Add ( $"   {M.Name.PadRight ( EH_Col )} Lines ={M.Line_Count,4}  " +
                    $"Complexity ={M.Cyclomatic_Complexity,3}  " +
                    $"MI ={M.Maintainability_Index,3}  " +
                    $"{Path.GetFileName ( M.File_Path )}" );

      if ( !Event_Handler_Methods.Any ( ) )
        Lines.Add ( "   None found (no Designer.cs files in scan)." );



      // ── Comment Coverage ──────────────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " COMMENT COVERAGE:" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Methods_With_Lines = _Entries
          .Where ( E => ( E.Kind == Entry_Kind.Method || E.Kind == Entry_Kind.Constructor )
                        && E.Line_Count > 5 )
          .ToList ( );

      int Doc_Col = Math.Max ( 10, Methods_With_Lines.Any ( ) ? Methods_With_Lines.Max ( M => M.Name.Length ) : 10 );

      if ( Methods_With_Lines.Any ( ) )
      {
        var Total_Code = Methods_With_Lines.Sum ( E => E.Code_Lines );
        var Total_Comment = Methods_With_Lines.Sum ( E => E.Comment_Lines );
        var Total_Mixed = Methods_With_Lines.Sum ( E => E.Mixed_Lines );
        var Total_Blank = Methods_With_Lines.Sum ( E => E.Blank_Lines );
        var Total_All = Methods_With_Lines.Sum ( E => E.Line_Count );

        double Project_Comment_Ratio = Total_All > 0
            ? Math.Round ( (double) ( Total_Comment + Total_Mixed ) / Total_All * 100, 1 )
            : 0;

        Lines.Add ( $"   Total method lines:     {Total_All,8}" );
        Lines.Add ( $"   Code lines:             {Total_Code,8}" );
        Lines.Add ( $"   Comment lines:          {Total_Comment,8}" );
        Lines.Add ( $"   Mixed lines:            {Total_Mixed,8}" );
        Lines.Add ( $"   Blank lines:            {Total_Blank,8}" );
        Lines.Add ( $"   Project comment ratio:  {Project_Comment_Ratio,7:F1}%" );
        Lines.Add ( "-".PadRight ( 70, '-' ) );

        Lines.Add ( " TOP 10 LEAST DOCUMENTED METHODS (>5 lines, lowest comment ratio):" );
        foreach ( var M in Methods_With_Lines.OrderBy ( E => E.Comment_Ratio ).ThenByDescending ( E => E.Line_Count ).Take ( 10 ) )
          Lines.Add ( $"   {M.Name.PadRight ( Doc_Col )} Comments ={M.Comment_Ratio,5:F1}%  Code ={M.Code_Lines,4}  Blank ={M.Blank_Lines,3}" );

        Lines.Add ( "-".PadRight ( 70, '-' ) );
        Lines.Add ( " TOP 10 BEST DOCUMENTED METHODS:" );
        foreach ( var M in Methods_With_Lines.Where ( E => E.Comment_Ratio > 0 ).OrderByDescending ( E => E.Comment_Ratio ).Take ( 10 ) )
          Lines.Add ( $"   {M.Name.PadRight ( Doc_Col )} Comments ={M.Comment_Ratio,5:F1}%  Code ={M.Code_Lines,4}  Blank ={M.Blank_Lines,3}" );
      }

      // ── Maintainability Index ─────────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " MAINTAINABILITY INDEX (lowest 10 — hardest to maintain):" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var Methods_With_MI = _Entries
          .Where ( E => ( E.Kind == Entry_Kind.Method || E.Kind == Entry_Kind.Constructor )
                        && E.Maintainability_Index > 0
                        && E.Line_Count > 5 )
          .OrderBy ( E => E.Maintainability_Index )
          .Take ( 10 )
          .ToList ( );

      int MI_Col = Math.Max ( 10, Methods_With_MI.Any ( ) ? Methods_With_MI.Max ( M => M.Name.Length ) : 10 );
      foreach ( var M in Methods_With_MI )
        Lines.Add ( $"   {M.Name.PadRight ( MI_Col )} Index ={M.Maintainability_Index,3}  " +
                    $"{Code_Metrics.Rate_Maintainability ( M.Maintainability_Index ),-25}  " +
                    $"Complexity = {M.Cyclomatic_Complexity}" );

      // ── Technical Debt Estimate ───────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " TECHNICAL DEBT ESTIMATE:" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var All_Methods = _Entries
          .Where ( E => ( E.Kind == Entry_Kind.Method || E.Kind == Entry_Kind.Constructor )
                        && E.Maintainability_Index > 0
                        && E.Line_Count > 0 )
          .ToList ( );

      if ( All_Methods.Any ( ) )
      {
        double Total_Debt_Hours = All_Methods
            .Sum ( M => (double) ( 100 - M.Maintainability_Index ) / 100.0 * M.Code_Lines * 0.23 );

        double Avg_MI = All_Methods.Average ( M => M.Maintainability_Index );

        Lines.Add ( $"   Methods analysed: {All_Methods.Count,8}" );
        Lines.Add ( $"   Average MI score: {Avg_MI,8:F1}  {Code_Metrics.Rate_Maintainability ( (int) Avg_MI )}" );
        Lines.Add ( $"   Estimated debt  : {Total_Debt_Hours,8:F1} hours" );
        Lines.Add ( $"   Estimated debt  : {Total_Debt_Hours / 8,8:F1} days  (8hr days)" );
        Lines.Add ( "" );
        Lines.Add ( " TOP 10 HIGHEST DEBT METHODS:" );
        Lines.Add ( "-".PadRight ( 70, '-' ) );

        var High_Debt = All_Methods
            .Select ( M => new { Method = M, Debt = (double) ( 100 - M.Maintainability_Index ) / 100.0 * M.Code_Lines * 0.23 } )
            .OrderByDescending ( X => X.Debt )
            .Take ( 10 )
            .ToList ( );

        int HD_Col = Math.Max ( 10, High_Debt.Any ( ) ? High_Debt.Max ( X => X.Method.Name.Length ) : 10 );
        foreach ( var X in High_Debt )
          Lines.Add ( $"   {X.Method.Name.PadRight ( HD_Col )} Debt ={X.Debt,6:F1}h  Index ={X.Method.Maintainability_Index,3}  Lines ={X.Method.Code_Lines,4}" );
      }

      // ── File Level Summary ────────────────────────────────────────────────
      Lines.Add ( "=".PadRight ( 70, '=' ) );
      Lines.Add ( " FILE LEVEL SUMMARY (top 15 by total lines):" );
      Lines.Add ( "-".PadRight ( 70, '-' ) );

      var File_Groups = _Entries
          .GroupBy ( E => E.File_Path )
          .Select ( G =>
          {
            var Methods_In_File = G.Where ( E => E.Kind == Entry_Kind.Method || E.Kind == Entry_Kind.Constructor ).ToList ( );
            return new
            {
              File = Path.GetFileName ( G.Key ),
              Entries = G.Count ( ),
              Methods = Methods_In_File.Count,
              Total_Lines = Methods_In_File.Sum ( E => E.Line_Count ),
              Avg_MI = Methods_In_File.Any ( E => E.Maintainability_Index > 0 )
                              ? (int) Methods_In_File.Where ( E => E.Maintainability_Index > 0 ).Average ( E => E.Maintainability_Index )
                              : 0,
              Avg_CC = Methods_In_File.Any ( )
                              ? Math.Round ( Methods_In_File.Average ( E => E.Cyclomatic_Complexity ), 1 )
                              : 0.0
            };
          } )
          .OrderByDescending ( F => F.Total_Lines )
          .Take ( 15 )
          .ToList ( );

      int File_Col = Math.Max ( "File".Length, File_Groups.Any ( ) ? File_Groups.Max ( F => F.File.Length ) : 4 );
      const int Num_Col = 7;
      string Row_Sep = "-".PadRight ( File_Col + 3 + ( Num_Col + 1 ) * 5 + 2, '-' );

      Lines [ Lines.Count - 1 ] = Row_Sep;
      Lines.Add ( $"   {"File".PadRight ( File_Col )} {"Entries",Num_Col} {"Methods",Num_Col} {"Lines",Num_Col} {"Avg MI",Num_Col} {"Avg CC",Num_Col}" );
      Lines.Add ( Row_Sep );

      foreach ( var F in File_Groups )
      {
        var MI_Flag = F.Avg_MI > 0 && F.Avg_MI < 40 ? " !" : "";
        Lines.Add ( $"   {F.File.PadRight ( File_Col )} {F.Entries,Num_Col} {F.Methods,Num_Col} {F.Total_Lines,Num_Col} {F.Avg_MI,Num_Col} {F.Avg_CC,Num_Col}{MI_Flag}" );
      }

      return string.Join ( Environment.NewLine, Lines );
    }

    private HashSet<string> Collect_Designer_Wired_Methods ( )
    {
      var Wired = new HashSet<string> ( StringComparer.Ordinal );

      if ( string.IsNullOrEmpty ( Root_Directory ) )
        return Wired;

      try
      {
        // Style 1:  += new System.EventHandler(this.MyMethod)
        var Pattern_Full_This = new Regex ( @"\+=\s*new\s+\w+\s*\(\s*this\s*\.\s*(\w+)\s*\)", RegexOptions.Compiled );
        // Style 2:  += this.MyMethod;
        var Pattern_Short_This = new Regex ( @"\+=\s*this\s*\.\s*(\w+)\s*;", RegexOptions.Compiled );
        // Style 3:  += new System.EventHandler(MyMethod)
        var Pattern_Full_No_This = new Regex ( @"\+=\s*new\s+\w+\s*\(\s*(\w+)\s*\)", RegexOptions.Compiled );
        // Style 4:  += MyMethod;   (what your designer actually uses)
        var Pattern_Short_No_This = new Regex ( @"\+=\s*(\w+)\s*;", RegexOptions.Compiled );

        foreach ( var Designer_Path in Directory.GetFiles (
            Root_Directory, "*.designer.cs", SearchOption.AllDirectories ) )
        {
          foreach ( var Line in System.IO.File.ReadAllLines ( Designer_Path ) )
          {
            var M1 = Pattern_Full_This.Match ( Line );
            if ( M1.Success )
            {
              Wired.Add ( M1.Groups [ 1 ].Value );
              continue;
            }

            var M2 = Pattern_Short_This.Match ( Line );
            if ( M2.Success )
            {
              Wired.Add ( M2.Groups [ 1 ].Value );
              continue;
            }

            var M3 = Pattern_Full_No_This.Match ( Line );
            if ( M3.Success )
            {
              Wired.Add ( M3.Groups [ 1 ].Value );
              continue;
            }

            var M4 = Pattern_Short_No_This.Match ( Line );
            if ( M4.Success )
            {
              Wired.Add ( M4.Groups [ 1 ].Value );
              continue;
            }
          }
        }
      }
      catch ( Exception Ex )
      {
        System.Diagnostics.Debug.WriteLine ( $"Designer scan skipped: {Ex.Message}" );
      }

      return Wired;
    }
  }
}
