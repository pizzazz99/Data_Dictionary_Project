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
  /// <summary>
  /// Represents the type/category of a data dictionary entry.
  /// </summary>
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

  /// <summary>
  /// Represents the source language of a data dictionary entry.
  /// </summary>
  public enum Source_Language
  {
    CSharp,
    C,
    Cpp
  }

  /// <summary>
  /// Represents a method/function parameter.
  /// </summary>
  public class Parameter_Info
  {
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Default_Value { get; set; } = string.Empty;
    public string Modifier { get; set; } = string.Empty;  // ref, out, in, params

    public override string ToString ( )
    {
      var Mod = string.IsNullOrEmpty ( Modifier ) ? "" : $"{Modifier} ";
      var Default = string.IsNullOrEmpty ( Default_Value ) ? "" : $" = {Default_Value}";
      return $"{Mod}{Type} {Name}{Default}";
    }
  }



  public static class Code_Metrics
  {
    // Count decision points for cyclomatic complexity
    static readonly Regex Decision_Pattern = new Regex (
        @"\b(if|else|for|foreach|while|case|catch|&&|\|\||\?)\b",
        RegexOptions.Multiline );

    public static int Get_Cyclomatic_Complexity ( string Method_Body )
    {
      return 1 + Decision_Pattern.Matches ( Method_Body ).Count;
    }

    public static int Get_Nesting_Depth ( string Method_Body )
    {
      int Max_Depth = 0;
      int Current = 0;
      foreach ( char C in Method_Body )
      {
        if ( C == '{' )
        {
          Current++;
          Max_Depth = Math.Max ( Max_Depth, Current );
        }
        if ( C == '}' )
          Current--;
      }
      return Max_Depth;
    }

    public static int Get_Line_Count ( string Content, int Start_Line, int End_Line )
    {
      return End_Line - Start_Line + 1;
    }

    // Complexity rating
    public static string Rate_Complexity ( int Score ) => Score switch
    {
      <= 5 => "Simple",
      <= 10 => "Moderate",
      <= 20 => "Complex",
      _ => "Very Complex — refactor"
    };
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
    } // decision points
    public int Nesting_Depth
    {
      get; set;
    }   // max brace depth
    public int Member_Count
    {
      get; set;
    }   // for classes/structs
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


    /// <summary>
    /// Gets the method signature (for methods/constructors).
    /// </summary>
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

    /// <summary>
    /// Gets the fully qualified name including namespace.
    /// </summary>
    public string Fully_Qualified_Name =>
        string.IsNullOrEmpty ( Namespace )
            ? ( string.IsNullOrEmpty ( Parent_Type ) ? ( Name ?? "" ) : $"{Parent_Type}.{Name ?? ""}" )
            : ( string.IsNullOrEmpty ( Parent_Type ) ? $"{Namespace}.{Name ?? ""}" : $"{Namespace}.{Parent_Type}.{Name ?? ""}" );

    public override string ToString ( )
    {
      var Namespace_Prefix = string.IsNullOrEmpty ( Namespace ) ? "" : $"{Namespace}.";
      var File_Name = string.IsNullOrEmpty ( File_Path ) ? "(unknown)" : Path.GetFileName ( File_Path );
      return $"{Kind}: {Namespace_Prefix}{Name ?? ""} ({Data_Type ?? ""}) in {File_Name}:{Line_Number}";
    }
  }

  /// <summary>
  /// Data dictionary that scans and catalogs data elements from source code.
  /// </summary>
  public class Data_Dictionary
  {

    /// <summary>
    /// Extracts the body of a method/function starting from a given position.
    /// Returns the content between the opening and closing braces.
    /// </summary>
    private string? Extract_Body ( string Content, int Match_Index )
    {
      // Find the opening brace
      int Brace_Start = Content.IndexOf ( '{', Match_Index );
      if ( Brace_Start < 0 )
        return null;

      // Make sure we didn't jump past the next method signature
      int Next_Semicolon = Content.IndexOf ( ';', Match_Index );
      if ( Next_Semicolon >= 0 && Next_Semicolon < Brace_Start )
        return null;  // abstract or interface method — no body

      // Walk forward counting braces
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

    /// <summary>
    /// Counts lines in a body string.
    /// </summary>
    private int Count_Lines ( string Body )
    {
      return Body.Split ( '\n' ).Length;
    }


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


    public static readonly Regex Enumeration_Pattern_2 =
    new Regex (
        @"(?:typedef\s+)?enum\s+(?<name>\w+)?\s*\{(?<body>[^}]*)\}\s*(?<alias>\w+)?;",
        RegexOptions.Singleline );


    // Parse delegates
    public static readonly Regex Delegate_Pattern =
    new Regex (
        @"(?<access>public|private|protected|internal)?\s*delegate\s+(?<return>[\w<>\[\],\s\?]+?)\s+(?<name>\w+)\s*\((?<params>[^)]*)\)\s*;",
        RegexOptions.Multiline );


    // Parse enums and their members
    public static readonly Regex Enumeration_Pattern =
    new Regex (
              @"(?<access>public|private|protected|internal)?\s*enum\s+(?<name>\w+)\s*(?::\s*(?<basetype>\w+))?\s*\{(?<body>[^}]*)\}",
              RegexOptions.Singleline );




    // Block-scoped namespaces: namespace Foo.Bar { ... }
    public static readonly Regex Block_Pattern =
    new Regex ( @"namespace\s+([\w.]+)\s*\{", RegexOptions.Multiline );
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


    // Parse fields (private backing fields)
    public static readonly Regex Field_Pattern =
    new Regex (
        @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|readonly)\s+)*(?<type>[\w<>\[\],\s\?]+?)\s+(?<name>_\w+)\s*(?:=\s*(?<value>[^;]+))?;",
        RegexOptions.Multiline );

    public static readonly Regex Member_Pattern_2 =
         new Regex ( @"(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*(?:\[(?<array>\d+)\])?\s*;" );

    // Parse const variables
    public static readonly Regex Constant_Variable_Pattern =
    new Regex (
        @"const\s+(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*=\s*(?<value>[^;]+);",
        RegexOptions.Multiline );


    public static readonly Regex Function_Pattern =
        new Regex (
            @"(?<return>[\w\s\*]+?)\s+(?<name>\w+)\s*\((?<params>[^)]*)\)\s*\{",
            RegexOptions.Multiline );

    public static readonly Regex Member_Pattern_3 =
          new Regex ( @"(?<name>\w+)\s*(?:=\s*(?<value>[^,\r\n]+))?" );


    // Parse typedefs
    public static readonly Regex Typedef_Pattern =
      new Regex (
          @"typedef\s+(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*;",
          RegexOptions.Multiline );




    // Parse structs
    public static readonly Regex Structure_Pattern_1 =
    new Regex (
        @"(?<access>public|private|protected|internal)?\s*(?<modifiers>readonly)?\s*struct\s+(?<name>\w+)",
        RegexOptions.Multiline );


    // Parse structs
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

    /// <summary>
    /// Scans a directory tree for source files and extracts data elements.
    /// </summary>
    /// <param name="root_directory">Root directory to scan.</param>
    /// <param name="include_patterns">Optional file patterns to include (e.g., "*.cs").</param>
    /// <param name="exclude_patterns">Optional directory patterns to exclude.</param>
    /// <param name="progress_callback">Optional callback for progress reporting (current file index, total files).</param>
    public void Scan_Directory ( string Root_Directory,
                               string [ ]? Include_Patterns = null,
                               string [ ]? Exclude_Patterns = null,
                               Action<int, int>? Progress_Callback = null )
    {
      Root_Directory = Path.GetFullPath ( Root_Directory );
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

    /// <summary>
    /// Gets source files matching the specified patterns.
    /// </summary>
    private IEnumerable<string> Get_Source_Files ( string Root_Directory,
                                                  string [ ] Include_Patterns,
                                                  string [ ] Exclude_Patterns )
    {
      var Files = new List<string> ( );

      foreach ( var Pattern in Include_Patterns )
      {
        try
        {
          var Matched_Files = Directory.GetFiles ( Root_Directory, Pattern, SearchOption.AllDirectories );
          Files.AddRange ( Matched_Files );
        }
        catch ( UnauthorizedAccessException )
        {
          // Skip directories we can't access
        }
      }

      // Filter out excluded directories
      return Files.Where ( F =>
      {
        var Relative_Path = Path.GetRelativePath ( Root_Directory, F );
        return !Exclude_Patterns.Any ( Ex =>
                  Relative_Path.Split ( Path.DirectorySeparatorChar )
                               .Any ( Part => Part.Equals ( Ex, StringComparison.OrdinalIgnoreCase ) ) );
      } ).Distinct ( );
    }

    /// <summary>
    /// Parses a single source file and extracts data elements.
    /// </summary>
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
      {
        Parse_CSharp ( File_Path, Content, Lines );
      }
      else
      {
        Parse_C_Cpp ( File_Path, Content, Lines, Language );
      }
    }

    /// <summary>
    /// Parses C# source code for data elements.
    /// </summary>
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
          Entry.Line_Count = Count_Lines ( Body );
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
          Entry.Line_Count = Count_Lines ( Body );
          Entry.Cyclomatic_Complexity = Code_Metrics.Get_Cyclomatic_Complexity ( Body );
          Entry.Nesting_Depth = Code_Metrics.Get_Nesting_Depth ( Body );
        }
        _Entries.Add ( Entry );
      }

      // ── Constructors ──────────────────────────────────────────
      foreach ( Match Match in Constructor_Pattern.Matches ( Content ) )
      {
        var Ctor_Name = Match.Groups [ "name" ].Value;
        var Before_Match = Content.Substring ( Math.Max ( 0, Match.Index - 100 ), Math.Min ( 100, Match.Index ) );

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
          Entry.Line_Count = Count_Lines ( Body );
          Entry.Cyclomatic_Complexity = Code_Metrics.Get_Cyclomatic_Complexity ( Body );
          Entry.Nesting_Depth = Code_Metrics.Get_Nesting_Depth ( Body );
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

    /// <summary>
    /// Parses a parameter list string into Parameter_Info objects.
    /// </summary>
    private List<Parameter_Info> Parse_Parameters ( string Param_String )
    {
      var Parameters = new List<Parameter_Info> ( );
      if ( string.IsNullOrWhiteSpace ( Param_String ) )
        return Parameters;

      // Split by comma, but be careful of generic types like Dictionary<string, int>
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

        // Check for parameter modifiers
        var Param_Text = Part;

        foreach ( var Mod in new [ ] { "ref ", "out ", "in ", "params " } )
        {
          if ( Param_Text.StartsWith ( Mod ) )
          {
            Param.Modifier = Mod.Trim ( );
            Param_Text = Param_Text.Substring ( Mod.Length );
            break;
          }
        }

        // Check for default value
        var Equals_Pos = Param_Text.IndexOf ( '=' );
        if ( Equals_Pos > 0 )
        {
          Param.Default_Value = Param_Text.Substring ( Equals_Pos + 1 ).Trim ( );
          Param_Text = Param_Text.Substring ( 0, Equals_Pos ).Trim ( );
        }

        // Split type and name (last word is name, rest is type)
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

    /// <summary>
    /// Parses C/C++ source code for data elements.
    /// </summary>
    private void Parse_C_Cpp ( string File_Path, string Content, string [ ] Lines, Source_Language Language )
    {


      foreach ( Match Match in Define_Pattern.Matches ( Content ) )
      {
        // Skip macro functions
        var Name = Match.Groups [ "name" ].Value;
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


      foreach ( Match Match in Structure_Pattern.Matches ( Content ) )
      {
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

        // Parse struct members
        var Body = Match.Groups [ "body" ].Value;



        foreach ( Match Member_Match in Member_Pattern_2.Matches ( Body ) )
        {
          var Member_Entry = new Data_Dictionary_Entry
          {
            Name = Member_Match.Groups [ "name" ].Value,
            Kind = Entry_Kind.Field,
            Language = Language,
            Data_Type = Member_Match.Groups [ "type" ].Value.Trim ( ) +
                         ( Member_Match.Groups [ "array" ].Success ? $"[{Member_Match.Groups [ "array" ].Value}]" : "" ),
            File_Path = File_Path,
            Parent_Type = Name
          };
          Entry.Members.Add ( Member_Entry );
          _Entries.Add ( Member_Entry );
        }

        _Entries.Add ( Entry );
      }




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

        // Parse enum members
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


      foreach ( Match Match in Function_Pattern.Matches ( Content ) )
      {
        var Func_Name = Match.Groups [ "name" ].Value;
        var Return_Type = Match.Groups [ "return" ].Value.Trim ( );

        Return_Type = Regex.Replace ( Return_Type, @"^[\s\*]+(?=\w)", "" ).Trim ( );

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
          Entry.Line_Count = Count_Lines ( Body );
          Entry.Cyclomatic_Complexity = Code_Metrics.Get_Cyclomatic_Complexity ( Body );
          Entry.Nesting_Depth = Code_Metrics.Get_Nesting_Depth ( Body );
        }

        _Entries.Add ( Entry );
      }
    }
 


    /// <summary>
    /// Parses C/C++ function parameters.
    /// </summary>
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

        // Handle pointer types and find the name
        // Format is typically: type name or type *name or type* name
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

        // Remove any array brackets from name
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

    /// <summary>
    /// Gets the line number for a character position in the content.
    /// </summary>
    private int Get_Line_Number ( string Content, int Position )
    {
      return Content.Substring ( 0, Position ).Count ( C => C == '\n' ) + 1;
    }

    /// <summary>
    /// Parses namespace declarations and returns a list of (start, end, name) ranges.
    /// Supports both block-scoped and file-scoped namespaces.
    /// </summary>
    private List<(int Start, int End, string Name)> Parse_Namespace_Ranges ( string Content )
    {
      var Ranges = new List<(int Start, int End, string Name)> ( );

      // File-scoped namespace (C# 10+): namespace Foo.Bar;
      var File_Scoped_Pattern = new Regex ( @"namespace\s+([\w.]+)\s*;", RegexOptions.Multiline );
      var File_Scoped_Match = File_Scoped_Pattern.Match ( Content );

      if ( File_Scoped_Match.Success )
      {
        Ranges.Add ( (File_Scoped_Match.Index, Content.Length, File_Scoped_Match.Groups [ 1 ].Value) );
        return Ranges;
      }



      foreach ( Match Match in Block_Pattern.Matches ( Content ) )
      {
        int Start = Match.Index;
        string Name = Match.Groups [ 1 ].Value;
        int Brace_Start = Match.Index + Match.Length - 1;

        // Find matching closing brace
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

    /// <summary>
    /// Gets the namespace for a given position in the content.
    /// </summary>
    private string Get_Namespace_At_Position ( List<(int Start, int End, string Name)> Ranges, int Position )
    {
      // Find the innermost namespace containing this position
      string Result = string.Empty;
      foreach ( var (Start, End, Name) in Ranges )
      {
        if ( Position >= Start && Position <= End )
        {
          // Prefer more specific (nested) namespace
          if ( string.IsNullOrEmpty ( Result ) || Name.Length > Result.Length )
          {
            Result = Name;
          }
        }
      }
      return Result;
    }

    /// <summary>
    /// Builds lookup indexes after scanning.
    /// </summary>
    private void Build_Indexes ( )
    {
      foreach ( var Entry in _Entries )
      {
        // Index by file
        if ( !_Entries_By_File.ContainsKey ( Entry.File_Path ) )
        {
          _Entries_By_File [ Entry.File_Path ] = new List<Data_Dictionary_Entry> ( );
        }
        _Entries_By_File [ Entry.File_Path ].Add ( Entry );

        // Index by kind
        if ( !_Entries_By_Kind.ContainsKey ( Entry.Kind ) )
        {
          _Entries_By_Kind [ Entry.Kind ] = new List<Data_Dictionary_Entry> ( );
        }
        _Entries_By_Kind [ Entry.Kind ].Add ( Entry );
        // Index by name (fully qualified)
        var Qualified_Name = string.IsNullOrEmpty ( Entry.Parent_Type )
            ? Entry.Name
            : $"{Entry.Parent_Type}.{Entry.Name}";
        _Entries_By_Name [ Qualified_Name ] = Entry;

        // Index by namespace
        var Name_Space = string.IsNullOrEmpty ( Entry.Namespace ) ? "(global)" : Entry.Namespace;
        if ( !_Entries_By_Namespace.ContainsKey ( Name_Space ) )
        {
          _Entries_By_Namespace [ Name_Space ] = new List<Data_Dictionary_Entry> ( );
        }
        _Entries_By_Namespace [ Name_Space ].Add ( Entry );
      }
    }


    // =====================================================================
    // Query Methods
    // =====================================================================

    /// <summary>
    /// Gets entries by kind.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_By_Kind ( Entry_Kind Kind )
    {
      return _Entries_By_Kind.TryGetValue ( Kind, out var List ) ? List : Enumerable.Empty<Data_Dictionary_Entry> ( );
    }

    /// <summary>
    /// Gets entries from a specific file.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_By_File ( string File_Path )
    {
      var Full_Path = Path.GetFullPath ( File_Path );
      return _Entries_By_File.TryGetValue ( Full_Path, out var List ) ? List : Enumerable.Empty<Data_Dictionary_Entry> ( );
    }

    /// <summary>
    /// Gets an entry by name.
    /// </summary>
    public Data_Dictionary_Entry? Get_By_Name ( string Name )
    {
      return _Entries_By_Name.TryGetValue ( Name, out var Entry ) ? Entry : null;
    }

    /// <summary>
    /// Searches entries by name pattern.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Search ( string Pattern, bool Case_Sensitive = false )
    {
      var Regex = new Regex ( Pattern, Case_Sensitive ? RegexOptions.None : RegexOptions.IgnoreCase );
      return _Entries.Where ( E => Regex.IsMatch ( E.Name ) );
    }

    /// <summary>
    /// Gets all classes.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Classes ( ) => Get_By_Kind ( Entry_Kind.Class );

    /// <summary>
    /// Gets all structs.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Structs ( ) => Get_By_Kind ( Entry_Kind.Struct );

    /// <summary>
    /// Gets all enums.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Enums ( ) => Get_By_Kind ( Entry_Kind.Enum );

    /// <summary>
    /// Gets all constants (const and #define).
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Constants ( ) =>
        Get_By_Kind ( Entry_Kind.Constant ).Concat ( Get_By_Kind ( Entry_Kind.Define ) );

    /// <summary>
    /// Gets all properties.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Properties ( ) => Get_By_Kind ( Entry_Kind.Property );

    /// <summary>
    /// Gets all fields.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Fields ( ) => Get_By_Kind ( Entry_Kind.Field );

    /// <summary>
    /// Gets all methods.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Methods ( ) => Get_By_Kind ( Entry_Kind.Method );

    /// <summary>
    /// Gets all constructors.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Constructors ( ) => Get_By_Kind ( Entry_Kind.Constructor );

    /// <summary>
    /// Gets all events.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Events ( ) => Get_By_Kind ( Entry_Kind.Event );

    /// <summary>
    /// Gets all delegates.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_Delegates ( ) => Get_By_Kind ( Entry_Kind.Delegate );

    // =====================================================================
    // Namespace Query Methods
    // =====================================================================

    /// <summary>
    /// Gets all unique namespaces found in the scanned code.
    /// </summary>
    public IEnumerable<string> Get_Namespaces ( )
    {
      return _Entries_By_Namespace.Keys.OrderBy ( N => N );
    }

    /// <summary>
    /// Gets all entries in a specific namespace.
    /// Use "(global)" for entries without a namespace.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace ( string Namespace_Name )
    {
      return _Entries_By_Namespace.TryGetValue ( Namespace_Name, out var List )
          ? List
          : Enumerable.Empty<Data_Dictionary_Entry> ( );
    }

    /// <summary>
    /// Gets all entries in namespaces matching a pattern (supports wildcards).
    /// Example: "MyApp.*" matches "MyApp.Core", "MyApp.Data", etc.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace_Pattern ( string Pattern )
    {
      var Regex_Pattern = "^" + Regex.Escape ( Pattern ).Replace ( "\\*", ".*" ) + "$";
      var Regex_Expression = new Regex ( Regex_Pattern, RegexOptions.IgnoreCase );

      return _Entries_By_Namespace
          .Where ( Kvp => Regex_Expression.IsMatch ( Kvp.Key ) )
          .SelectMany ( Kvp => Kvp.Value );
    }

    /// <summary>
    /// Gets entries filtered by namespace and kind.
    /// </summary>
    public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace_And_Kind ( string Namespace_Name, Entry_Kind Kind )
    {
      return Get_By_Namespace ( Namespace_Name ).Where ( E => E.Kind == Kind );
    }

    /// <summary>
    /// Gets a summary of entry counts per namespace.
    /// </summary>
    public Dictionary<string, int> Get_Namespace_Summary ( )
    {
      return _Entries_By_Namespace
          .ToDictionary ( Kvp => Kvp.Key, Kvp => Kvp.Value.Count )
          .OrderBy ( Kvp => Kvp.Key )
          .ToDictionary ( Kvp => Kvp.Key, Kvp => Kvp.Value );
    }

    // =====================================================================
    // Export Methods
    // =====================================================================

    /// <summary>
    /// Exports the data dictionary to JSON.
    /// </summary>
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
        Entries = _Entries.Where ( E => E.Kind != Entry_Kind.Enum_Member && E.Kind != Entry_Kind.Field || !string.IsNullOrEmpty ( E.Parent_Type ) == false )
      };

      var Options = new JsonSerializerOptions
      {
        WriteIndented = Indented,
        Converters = { new JsonStringEnumConverter ( ) }
      };

      return JsonSerializer.Serialize ( Export_Data, Options );
    }

    /// <summary>
    /// Exports the data dictionary to a JSON file.
    /// </summary>
    public void Save_To_Json ( string File_Path, bool Indented = true )
    {
      File.WriteAllText ( File_Path, To_Json ( Indented ) );
    }

    /// <summary>
    /// Generates a summary report.
    /// </summary>
    public string Generate_Summary ( )
    {
      var Lines = new List<string>
            {
                "=".PadRight(70, '='),
                " DATA DICTIONARY SUMMARY",
                "=".PadRight(70, '='),
                $" Root Directory:     {Root_Directory}",
                $" Scan Time:          {Scan_Time:yyyy-MM-dd HH:mm:ss}",
                $" Files Scanned:      {Total_Files_Scanned}",
                $" Total Entries:      {_Entries.Count}",
                "-".PadRight(70, '-'),
                " ELEMENT COUNTS:",
                "-".PadRight(70, '-'),
                $"   Classes:          {Get_By_Kind(Entry_Kind.Class).Count()}",
                $"   Structs:          {Get_By_Kind(Entry_Kind.Struct).Count()}",
                $"   Interfaces:       {Get_By_Kind(Entry_Kind.Interface).Count()}",
                $"   Enums:            {Get_By_Kind(Entry_Kind.Enum).Count()}",
                $"   Enum Members:     {Get_By_Kind(Entry_Kind.Enum_Member).Count()}",
                $"   Constants:        {Get_By_Kind(Entry_Kind.Constant).Count()}",
                $"   #Defines:         {Get_By_Kind(Entry_Kind.Define).Count()}",
                $"   Fields:           {Get_By_Kind(Entry_Kind.Field).Count()}",
                $"   Properties:       {Get_By_Kind(Entry_Kind.Property).Count()}",
                $"   Methods:          {Get_By_Kind(Entry_Kind.Method).Count()}",
                $"   Constructors:     {Get_By_Kind(Entry_Kind.Constructor).Count()}",
                $"   Events:           {Get_By_Kind(Entry_Kind.Event).Count()}",
                $"   Delegates:        {Get_By_Kind(Entry_Kind.Delegate).Count()}",
                $"   Typedefs:         {Get_By_Kind(Entry_Kind.Typedef).Count()}",
                "-".PadRight(70, '-'),
                " NAMESPACES:",
                "-".PadRight(70, '-')
            };

      foreach ( var Kvp in Get_Namespace_Summary ( ) )
      {
        Lines.Add ( $"   {Kvp.Key,-40} {Kvp.Value,5} entries" );
      }

      Lines.Add ( "=".PadRight ( 70, '=' ) );

      // Top 10 most complex methods
      var Complex_Methods = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method )
          .OrderByDescending ( E => E.Cyclomatic_Complexity )
          .Take ( 10 );

      Lines.Add ( " TOP 10 COMPLEX METHODS:" );
      foreach ( var M in Complex_Methods )
        Lines.Add ( $"   {M.Name,-40} complexity={M.Cyclomatic_Complexity}  {Code_Metrics.Rate_Complexity ( M.Cyclomatic_Complexity )}" );

      // Top 10 longest methods
      var Long_Methods = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method )
          .OrderByDescending ( E => E.Line_Count )
          .Take ( 10 );

      Lines.Add ( " TOP 10 LONGEST METHODS:" );
      foreach ( var M in Long_Methods )
        Lines.Add ( $"   {M.Name,-40} lines={M.Line_Count}" );

      // Methods with too many parameters
      var Param_Heavy = _Entries
          .Where ( E => E.Kind == Entry_Kind.Method && E.Parameter_Count > 4 )
          .OrderByDescending ( E => E.Parameter_Count );

      Lines.Add ( " METHODS WITH 5+ PARAMETERS:" );
      foreach ( var M in Param_Heavy )
        Lines.Add ( $"   {M.Name,-40} params={M.Parameter_Count}" );


      return string.Join ( Environment.NewLine, Lines );
    }
  }
}
