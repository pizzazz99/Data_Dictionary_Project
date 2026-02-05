using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;



/*
 * =============================================================================
 * Data Dictionary Class
 * =============================================================================
 * Scans a codebase from a specified root directory and catalogs all data
 * elements including classes, structs, enums, constants, fields, properties,
 * methods, constructors, events, delegates, and typedefs (C/C++).
 * Supports both C# and C/C++ source files.
 * =============================================================================
 *
 * USAGE EXAMPLES:
 * ---------------
 *
 * 1. BASIC SCANNING:
 *
 *    var dictionary = new Data_Dictionary();
 *    dictionary.Scan_Directory(@"C:\MyProject");
 *
 *    // With custom patterns
 *    dictionary.Scan_Directory(
 *        @"C:\MyProject",
 *        include_patterns: new[] { "*.cs" },
 *        exclude_patterns: new[] { "bin", "obj", "Tests" }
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
 *    var app_entries = dictionary.Get_By_Namespace_Pattern("MyApp.*");
 *
 *    // Filter by namespace AND kind
 *    var model_classes = dictionary.Get_By_Namespace_And_Kind("MyApp.Models", Entry_Kind.Class);
 *
 *    // Get summary of entries per namespace
 *    var summary = dictionary.Get_Namespace_Summary();
 *
 * 4. QUERY BY FILE:
 *
 *    var file_entries = dictionary.Get_By_File(@"C:\MyProject\Models\User.cs");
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
 *    - Entry_Kind.Field        : Private backing fields
 *    - Entry_Kind.Property     : C# properties
 *    - Entry_Kind.Method       : C#/C/C++ methods/functions
 *    - Entry_Kind.Constructor  : C# constructors
 *    - Entry_Kind.Event        : C# events
 *    - Entry_Kind.Delegate     : C# delegates
 *    - Entry_Kind.Typedef      : C/C++ typedefs
 *    - Entry_Kind.Define       : C/C++ #define macros
 *
 * =============================================================================
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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

        public override string ToString()
        {
            var mod = string.IsNullOrEmpty(Modifier) ? "" : $"{Modifier} ";
            var def = string.IsNullOrEmpty(Default_Value) ? "" : $" = {Default_Value}";
            return $"{mod}{Type} {Name}{def}";
        }
    }

    /// <summary>
    /// Represents a single entry in the data dictionary.
    /// </summary>
    public class Data_Dictionary_Entry
    {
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
        public List<string> Attributes { get; set; } = new List<string>();
        public List<Data_Dictionary_Entry> Members { get; set; } = new List<Data_Dictionary_Entry>();
        public List<Parameter_Info> Parameters { get; set; } = new List<Parameter_Info>();

        /// <summary>
        /// Gets the method signature (for methods/constructors).
        /// </summary>
        public string Signature
        {
            get
            {
                if (Kind != Entry_Kind.Method && Kind != Entry_Kind.Constructor && Kind != Entry_Kind.Delegate)
                    return Name ?? string.Empty;

                var param_str = Parameters != null
                    ? string.Join(", ", Parameters.Where(p => p != null).Select(p => p.ToString()))
                    : string.Empty;
                return $"{Name ?? ""}({param_str})";
            }
        }

        /// <summary>
        /// Gets the fully qualified name including namespace.
        /// </summary>
        public string Fully_Qualified_Name =>
            string.IsNullOrEmpty(Namespace)
                ? (string.IsNullOrEmpty(Parent_Type) ? (Name ?? "") : $"{Parent_Type}.{Name ?? ""}")
                : (string.IsNullOrEmpty(Parent_Type) ? $"{Namespace}.{Name ?? ""}" : $"{Namespace}.{Parent_Type}.{Name ?? ""}");

        public override string ToString()
        {
            var ns_prefix = string.IsNullOrEmpty(Namespace) ? "" : $"{Namespace}.";
            var file_name = string.IsNullOrEmpty(File_Path) ? "(unknown)" : Path.GetFileName(File_Path);
            return $"{Kind}: {ns_prefix}{Name ?? ""} ({Data_Type ?? ""}) in {file_name}:{Line_Number}";
        }
    }

    /// <summary>
    /// Data dictionary that scans and catalogs data elements from source code.
    /// </summary>
    public class Data_Dictionary
    {
        private readonly List<Data_Dictionary_Entry> _entries = new List<Data_Dictionary_Entry>();
        private readonly Dictionary<string, List<Data_Dictionary_Entry>> _entries_by_file = new Dictionary<string, List<Data_Dictionary_Entry>>();
        private readonly Dictionary<Entry_Kind, List<Data_Dictionary_Entry>> _entries_by_kind = new Dictionary<Entry_Kind, List<Data_Dictionary_Entry>>();
        private readonly Dictionary<string, Data_Dictionary_Entry> _entries_by_name = new Dictionary<string, Data_Dictionary_Entry>();
        private readonly Dictionary<string, List<Data_Dictionary_Entry>> _entries_by_namespace = new Dictionary<string, List<Data_Dictionary_Entry>>();

        public string Root_Directory { get; private set; } = string.Empty;
        public DateTime Scan_Time
        {
            get; private set;
        }
        public int Total_Files_Scanned
        {
            get; private set;
        }

        public IReadOnlyList<Data_Dictionary_Entry> Entries => _entries.AsReadOnly();

        /// <summary>
        /// Scans a directory tree for source files and extracts data elements.
        /// </summary>
        /// <param name="root_directory">Root directory to scan.</param>
        /// <param name="include_patterns">Optional file patterns to include (e.g., "*.cs").</param>
        /// <param name="exclude_patterns">Optional directory patterns to exclude.</param>
        /// <param name="progress_callback">Optional callback for progress reporting (current file index, total files).</param>
        public void Scan_Directory(string root_directory,
                                   string[]? include_patterns = null,
                                   string[]? exclude_patterns = null,
                                   Action<int, int>? progress_callback = null)
        {
            Root_Directory = Path.GetFullPath(root_directory);
            Scan_Time = DateTime.Now;
            Total_Files_Scanned = 0;

            _entries.Clear();
            _entries_by_file.Clear();
            _entries_by_kind.Clear();
            _entries_by_name.Clear();
            _entries_by_namespace.Clear();

            include_patterns ??= new[] { "*.cs", "*.c", "*.cpp", "*.h", "*.hpp" };
            exclude_patterns ??= new[] { "bin", "obj", ".git", ".vs", "node_modules" };

            var files = Get_Source_Files(root_directory, include_patterns, exclude_patterns).ToList();
            var total_files = files.Count;

            foreach (var file_path in files)
            {
                Total_Files_Scanned++;
                progress_callback?.Invoke(Total_Files_Scanned, total_files);
                Parse_File(file_path);
            }

            Build_Indexes();
        }

        /// <summary>
        /// Gets source files matching the specified patterns.
        /// </summary>
        private IEnumerable<string> Get_Source_Files(string root_directory,
                                                      string[] include_patterns,
                                                      string[] exclude_patterns)
        {
            var files = new List<string>();

            foreach (var pattern in include_patterns)
            {
                try
                {
                    var matched_files = Directory.GetFiles(root_directory, pattern, SearchOption.AllDirectories);
                    files.AddRange(matched_files);
                }
                catch (UnauthorizedAccessException)
                {
                    // Skip directories we can't access
                }
            }

            // Filter out excluded directories
            return files.Where(f =>
            {
                var relative_path = Path.GetRelativePath(root_directory, f);
                return !exclude_patterns.Any(ex =>
                    relative_path.Split(Path.DirectorySeparatorChar)
                                 .Any(part => part.Equals(ex, StringComparison.OrdinalIgnoreCase)));
            }).Distinct();
        }

        /// <summary>
        /// Parses a single source file and extracts data elements.
        /// </summary>
        private void Parse_File(string file_path)
        {
            var extension = Path.GetExtension(file_path).ToLowerInvariant();
            var language = extension switch
            {
                ".cs" => Source_Language.CSharp,
                ".c" => Source_Language.C,
                ".h" => Source_Language.C,
                ".cpp" => Source_Language.Cpp,
                ".hpp" => Source_Language.Cpp,
                _ => Source_Language.CSharp
            };

            string content;
            try
            {
                content = File.ReadAllText(file_path);
            }
            catch
            {
                return;
            }

            var lines = content.Split('\n');

            if (language == Source_Language.CSharp)
            {
                Parse_CSharp(file_path, content, lines);
            }
            else
            {
                Parse_C_Cpp(file_path, content, lines, language);
            }
        }

        /// <summary>
        /// Parses C# source code for data elements.
        /// </summary>
        private void Parse_CSharp(string file_path, string content, string[] lines)
        {
            // Parse namespaces and build a map of position ranges to namespace names
            var namespace_ranges = Parse_Namespace_Ranges(content);

            // Parse classes
            var class_pattern = new Regex(
                @"(?<access>public|private|protected|internal)?\s*(?<modifiers>static|abstract|sealed|partial)?\s*class\s+(?<name>\w+)",
                RegexOptions.Multiline);

            foreach (Match match in class_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Class,
                    Language = Source_Language.CSharp,
                    Data_Type = "class",
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index)
                };
                _entries.Add(entry);
            }

            // Parse structs
            var struct_pattern = new Regex(
                @"(?<access>public|private|protected|internal)?\s*(?<modifiers>readonly)?\s*struct\s+(?<name>\w+)",
                RegexOptions.Multiline);

            foreach (Match match in struct_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Struct,
                    Language = Source_Language.CSharp,
                    Data_Type = "struct",
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index)
                };
                _entries.Add(entry);
            }

            // Parse interfaces
            var interface_pattern = new Regex(
                @"(?<access>public|private|protected|internal)?\s*interface\s+(?<name>I\w+)",
                RegexOptions.Multiline);

            foreach (Match match in interface_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Interface,
                    Language = Source_Language.CSharp,
                    Data_Type = "interface",
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index)
                };
                _entries.Add(entry);
            }

            // Parse enums and their members
            var enum_pattern = new Regex(
                @"(?<access>public|private|protected|internal)?\s*enum\s+(?<name>\w+)\s*(?::\s*(?<basetype>\w+))?\s*\{(?<body>[^}]*)\}",
                RegexOptions.Singleline);

            foreach (Match match in enum_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var current_namespace = Get_Namespace_At_Position(namespace_ranges, match.Index);
                var enum_entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Enum,
                    Language = Source_Language.CSharp,
                    Data_Type = match.Groups["basetype"].Success ? match.Groups["basetype"].Value : "int",
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = current_namespace
                };

                // Parse enum members
                var body = match.Groups["body"].Value;
                var member_pattern = new Regex(@"(?<name>\w+)\s*(?:=\s*(?<value>[^,\r\n]+))?");
                foreach (Match member_match in member_pattern.Matches(body))
                {
                    if (!string.IsNullOrWhiteSpace(member_match.Groups["name"].Value))
                    {
                        var member_entry = new Data_Dictionary_Entry
                        {
                            Name = member_match.Groups["name"].Value,
                            Kind = Entry_Kind.Enum_Member,
                            Language = Source_Language.CSharp,
                            Data_Type = enum_entry.Name,
                            Value = member_match.Groups["value"].Success ? member_match.Groups["value"].Value.Trim() : "",
                            File_Path = file_path,
                            Parent_Type = enum_entry.Name,
                            Namespace = current_namespace
                        };
                        enum_entry.Members.Add(member_entry);
                        _entries.Add(member_entry);
                    }
                }

                _entries.Add(enum_entry);
            }

            // Parse constants
            var const_pattern = new Regex(
                @"(?<access>public|private|protected|internal)?\s*const\s+(?<type>[\w<>\[\],\s]+?)\s+(?<name>\w+)\s*=\s*(?<value>[^;]+);",
                RegexOptions.Multiline);

            foreach (Match match in const_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Constant,
                    Language = Source_Language.CSharp,
                    Data_Type = match.Groups["type"].Value.Trim(),
                    Value = match.Groups["value"].Value.Trim(),
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index)
                };
                _entries.Add(entry);
            }

            // Parse static readonly fields (often used as constants)
            var static_readonly_pattern = new Regex(
                @"(?<access>public|private|protected|internal)?\s*static\s+readonly\s+(?<type>[\w<>\[\],\s]+?)\s+(?<name>\w+)\s*=\s*(?<value>[^;]+);",
                RegexOptions.Multiline);

            foreach (Match match in static_readonly_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Constant,
                    Language = Source_Language.CSharp,
                    Data_Type = match.Groups["type"].Value.Trim(),
                    Value = match.Groups["value"].Value.Trim(),
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Description = "static readonly",
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index)
                };
                _entries.Add(entry);
            }

            // Parse fields (private backing fields)
            var field_pattern = new Regex(
                @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|readonly)\s+)*(?<type>[\w<>\[\],\s\?]+?)\s+(?<name>_\w+)\s*(?:=\s*(?<value>[^;]+))?;",
                RegexOptions.Multiline);

            foreach (Match match in field_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Field,
                    Language = Source_Language.CSharp,
                    Data_Type = match.Groups["type"].Value.Trim(),
                    Value = match.Groups["value"].Success ? match.Groups["value"].Value.Trim() : "",
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index)
                };
                _entries.Add(entry);
            }

            // Parse properties
            var property_pattern = new Regex(
                @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|virtual|override|abstract)\s+)*(?<type>[\w<>\[\],\s\?]+?)\s+(?<name>[A-Z]\w+)\s*\{",
                RegexOptions.Multiline);

            foreach (Match match in property_pattern.Matches(content))
            {
                // Skip if it looks like a method (has parentheses before the brace)
                var before_match = content.Substring(Math.Max(0, match.Index - 50), Math.Min(50, match.Index));
                if (before_match.Contains("("))
                    continue;

                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Property,
                    Language = Source_Language.CSharp,
                    Data_Type = match.Groups["type"].Value.Trim(),
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index)
                };
                _entries.Add(entry);
            }

            // Parse methods
            var method_pattern = new Regex(
                @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|virtual|override|abstract|async|extern|new|sealed|unsafe)\s+)*(?<return>[\w<>\[\],\s\?]+?)\s+(?<name>\w+)\s*\((?<params>[^)]*)\)\s*(?:where\s+[^{;]+)?[{;]",
                RegexOptions.Multiline);

            foreach (Match match in method_pattern.Matches(content))
            {
                var method_name = match.Groups["name"].Value;
                var return_type = match.Groups["return"].Value.Trim();

                // Skip if it's a property getter/setter, constructor, or known keywords
                if (method_name == "get" || method_name == "set" || method_name == "add" || method_name == "remove")
                    continue;
                if (return_type == "class" || return_type == "struct" || return_type == "interface" || return_type == "enum")
                    continue;
                if (return_type == "namespace" || return_type == "using")
                    continue;

                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = method_name,
                    Kind = Entry_Kind.Method,
                    Language = Source_Language.CSharp,
                    Data_Type = return_type,
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Modifiers = match.Groups["modifiers"].Value.Trim(),
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index),
                    Parameters = Parse_Parameters(match.Groups["params"].Value)
                };
                _entries.Add(entry);
            }

            // Parse constructors
            var constructor_pattern = new Regex(
                @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static)\s+)?(?<name>\w+)\s*\((?<params>[^)]*)\)\s*(?::\s*(?:base|this)\s*\([^)]*\))?\s*\{",
                RegexOptions.Multiline);

            foreach (Match match in constructor_pattern.Matches(content))
            {
                var ctor_name = match.Groups["name"].Value;

                // Verify it's a constructor by checking if the name matches a class name in this file
                // For simplicity, we'll check if the name starts with uppercase and there's no return type
                var before_match = content.Substring(Math.Max(0, match.Index - 100), Math.Min(100, match.Index));

                // Skip if this looks like a method (has a return type before access modifier pattern)
                if (Regex.IsMatch(before_match, @"\w+\s*$"))
                {
                    // Check if it's actually a class definition
                    if (!before_match.Contains("class " + ctor_name) && !before_match.Contains("class\n"))
                    {
                        // Might be a method, but let's include it as constructor if name matches common patterns
                    }
                }

                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = ctor_name,
                    Kind = Entry_Kind.Constructor,
                    Language = Source_Language.CSharp,
                    Data_Type = ctor_name,
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Modifiers = match.Groups["modifiers"].Value.Trim(),
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index),
                    Parameters = Parse_Parameters(match.Groups["params"].Value)
                };
                _entries.Add(entry);
            }

            // Parse events
            var event_pattern = new Regex(
                @"(?<access>public|private|protected|internal)\s+(?<modifiers>(?:static|virtual|override|abstract)\s+)*event\s+(?<type>[\w<>\[\],\s\?]+?)\s+(?<name>\w+)\s*[;{]",
                RegexOptions.Multiline);

            foreach (Match match in event_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Event,
                    Language = Source_Language.CSharp,
                    Data_Type = match.Groups["type"].Value.Trim(),
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index)
                };
                _entries.Add(entry);
            }

            // Parse delegates
            var delegate_pattern = new Regex(
                @"(?<access>public|private|protected|internal)?\s*delegate\s+(?<return>[\w<>\[\],\s\?]+?)\s+(?<name>\w+)\s*\((?<params>[^)]*)\)\s*;",
                RegexOptions.Multiline);

            foreach (Match match in delegate_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Delegate,
                    Language = Source_Language.CSharp,
                    Data_Type = match.Groups["return"].Value.Trim(),
                    File_Path = file_path,
                    Line_Number = line_number,
                    Access_Modifier = match.Groups["access"].Value,
                    Namespace = Get_Namespace_At_Position(namespace_ranges, match.Index),
                    Parameters = Parse_Parameters(match.Groups["params"].Value)
                };
                _entries.Add(entry);
            }
        }

        /// <summary>
        /// Parses a parameter list string into Parameter_Info objects.
        /// </summary>
        private List<Parameter_Info> Parse_Parameters(string param_string)
        {
            var parameters = new List<Parameter_Info>();
            if (string.IsNullOrWhiteSpace(param_string))
                return parameters;

            // Split by comma, but be careful of generic types like Dictionary<string, int>
            var param_parts = new List<string>();
            int depth = 0;
            int start = 0;
            for (int i = 0; i < param_string.Length; i++)
            {
                char c = param_string[i];
                if (c == '<' || c == '(' || c == '[')
                    depth++;
                else if (c == '>' || c == ')' || c == ']')
                    depth--;
                else if (c == ',' && depth == 0)
                {
                    param_parts.Add(param_string.Substring(start, i - start).Trim());
                    start = i + 1;
                }
            }
            if (start < param_string.Length)
                param_parts.Add(param_string.Substring(start).Trim());

            foreach (var part in param_parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                    continue;

                var param = new Parameter_Info();

                // Check for parameter modifiers
                var param_text = part;
                foreach (var mod in new[] { "ref ", "out ", "in ", "params " })
                {
                    if (param_text.StartsWith(mod))
                    {
                        param.Modifier = mod.Trim();
                        param_text = param_text.Substring(mod.Length);
                        break;
                    }
                }

                // Check for default value
                var equals_pos = param_text.IndexOf('=');
                if (equals_pos > 0)
                {
                    param.Default_Value = param_text.Substring(equals_pos + 1).Trim();
                    param_text = param_text.Substring(0, equals_pos).Trim();
                }

                // Split type and name (last word is name, rest is type)
                var last_space = param_text.LastIndexOf(' ');
                if (last_space > 0)
                {
                    param.Type = param_text.Substring(0, last_space).Trim();
                    param.Name = param_text.Substring(last_space + 1).Trim();
                }
                else
                {
                    param.Type = param_text;
                    param.Name = "";
                }

                parameters.Add(param);
            }

            return parameters;
        }

        /// <summary>
        /// Parses C/C++ source code for data elements.
        /// </summary>
        private void Parse_C_Cpp(string file_path, string content, string[] lines, Source_Language language)
        {
            // Parse #define constants
            var define_pattern = new Regex(
                @"#define\s+(?<name>\w+)(?:\s+(?<value>.+))?$",
                RegexOptions.Multiline);

            foreach (Match match in define_pattern.Matches(content))
            {
                // Skip macro functions
                var name = match.Groups["name"].Value;
                if (content.Substring(match.Index).StartsWith($"#define {name}("))
                    continue;

                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = name,
                    Kind = Entry_Kind.Define,
                    Language = language,
                    Data_Type = "macro",
                    Value = match.Groups["value"].Success ? match.Groups["value"].Value.Trim() : "",
                    File_Path = file_path,
                    Line_Number = line_number
                };
                _entries.Add(entry);
            }

            // Parse typedefs
            var typedef_pattern = new Regex(
                @"typedef\s+(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*;",
                RegexOptions.Multiline);

            foreach (Match match in typedef_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Typedef,
                    Language = language,
                    Data_Type = match.Groups["type"].Value.Trim(),
                    File_Path = file_path,
                    Line_Number = line_number
                };
                _entries.Add(entry);
            }

            // Parse structs
            var struct_pattern = new Regex(
                @"(?:typedef\s+)?struct\s+(?<name>\w+)?\s*\{(?<body>[^}]*)\}\s*(?<alias>\w+)?;",
                RegexOptions.Singleline);

            foreach (Match match in struct_pattern.Matches(content))
            {
                var name = match.Groups["name"].Success && !string.IsNullOrWhiteSpace(match.Groups["name"].Value)
                    ? match.Groups["name"].Value
                    : match.Groups["alias"].Value;

                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = name,
                    Kind = Entry_Kind.Struct,
                    Language = language,
                    Data_Type = "struct",
                    File_Path = file_path,
                    Line_Number = line_number
                };

                // Parse struct members
                var body = match.Groups["body"].Value;
                var member_pattern = new Regex(@"(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*(?:\[(?<array>\d+)\])?\s*;");
                foreach (Match member_match in member_pattern.Matches(body))
                {
                    var member_entry = new Data_Dictionary_Entry
                    {
                        Name = member_match.Groups["name"].Value,
                        Kind = Entry_Kind.Field,
                        Language = language,
                        Data_Type = member_match.Groups["type"].Value.Trim() +
                                   (member_match.Groups["array"].Success ? $"[{member_match.Groups["array"].Value}]" : ""),
                        File_Path = file_path,
                        Parent_Type = name
                    };
                    entry.Members.Add(member_entry);
                    _entries.Add(member_entry);
                }

                _entries.Add(entry);
            }

            // Parse enums
            var enum_pattern = new Regex(
                @"(?:typedef\s+)?enum\s+(?<name>\w+)?\s*\{(?<body>[^}]*)\}\s*(?<alias>\w+)?;",
                RegexOptions.Singleline);

            foreach (Match match in enum_pattern.Matches(content))
            {
                var name = match.Groups["name"].Success && !string.IsNullOrWhiteSpace(match.Groups["name"].Value)
                    ? match.Groups["name"].Value
                    : match.Groups["alias"].Value;

                var line_number = Get_Line_Number(content, match.Index);
                var enum_entry = new Data_Dictionary_Entry
                {
                    Name = name,
                    Kind = Entry_Kind.Enum,
                    Language = language,
                    Data_Type = "enum",
                    File_Path = file_path,
                    Line_Number = line_number
                };

                // Parse enum members
                var body = match.Groups["body"].Value;
                var member_pattern = new Regex(@"(?<name>\w+)\s*(?:=\s*(?<value>[^,\r\n]+))?");
                foreach (Match member_match in member_pattern.Matches(body))
                {
                    if (!string.IsNullOrWhiteSpace(member_match.Groups["name"].Value))
                    {
                        var member_entry = new Data_Dictionary_Entry
                        {
                            Name = member_match.Groups["name"].Value,
                            Kind = Entry_Kind.Enum_Member,
                            Language = language,
                            Data_Type = name,
                            Value = member_match.Groups["value"].Success ? member_match.Groups["value"].Value.Trim() : "",
                            File_Path = file_path,
                            Parent_Type = name
                        };
                        enum_entry.Members.Add(member_entry);
                        _entries.Add(member_entry);
                    }
                }

                _entries.Add(enum_entry);
            }

            // Parse const variables
            var const_pattern = new Regex(
                @"const\s+(?<type>[\w\s\*]+?)\s+(?<name>\w+)\s*=\s*(?<value>[^;]+);",
                RegexOptions.Multiline);

            foreach (Match match in const_pattern.Matches(content))
            {
                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = match.Groups["name"].Value,
                    Kind = Entry_Kind.Constant,
                    Language = language,
                    Data_Type = match.Groups["type"].Value.Trim(),
                    Value = match.Groups["value"].Value.Trim(),
                    File_Path = file_path,
                    Line_Number = line_number
                };
                _entries.Add(entry);
            }

            // Parse C/C++ functions
            var function_pattern = new Regex(
                @"(?<return>[\w\s\*]+?)\s+(?<name>\w+)\s*\((?<params>[^)]*)\)\s*\{",
                RegexOptions.Multiline);

            foreach (Match match in function_pattern.Matches(content))
            {
                var func_name = match.Groups["name"].Value;
                var return_type = match.Groups["return"].Value.Trim();

                // Skip if it's a control structure or keyword
                if (func_name == "if" || func_name == "while" || func_name == "for" || func_name == "switch")
                    continue;
                if (return_type == "struct" || return_type == "enum" || return_type == "typedef")
                    continue;
                if (return_type.Contains("#"))
                    continue;

                var line_number = Get_Line_Number(content, match.Index);
                var entry = new Data_Dictionary_Entry
                {
                    Name = func_name,
                    Kind = Entry_Kind.Method,
                    Language = language,
                    Data_Type = return_type,
                    File_Path = file_path,
                    Line_Number = line_number,
                    Parameters = Parse_C_Parameters(match.Groups["params"].Value)
                };
                _entries.Add(entry);
            }
        }

        /// <summary>
        /// Parses C/C++ function parameters.
        /// </summary>
        private List<Parameter_Info> Parse_C_Parameters(string param_string)
        {
            var parameters = new List<Parameter_Info>();
            if (string.IsNullOrWhiteSpace(param_string) || param_string.Trim() == "void")
                return parameters;

            var parts = param_string.Split(',');
            foreach (var part in parts)
            {
                var trimmed = part.Trim();
                if (string.IsNullOrWhiteSpace(trimmed))
                    continue;

                var param = new Parameter_Info();

                // Handle pointer types and find the name
                // Format is typically: type name or type *name or type* name
                var last_space = trimmed.LastIndexOf(' ');
                var last_star = trimmed.LastIndexOf('*');

                if (last_space > last_star)
                {
                    param.Type = trimmed.Substring(0, last_space).Trim();
                    param.Name = trimmed.Substring(last_space + 1).Trim();
                }
                else if (last_star >= 0)
                {
                    param.Type = trimmed.Substring(0, last_star + 1).Trim();
                    param.Name = trimmed.Substring(last_star + 1).Trim();
                }
                else
                {
                    param.Type = trimmed;
                    param.Name = "";
                }

                // Remove any array brackets from name
                var bracket_pos = param.Name.IndexOf('[');
                if (bracket_pos > 0)
                {
                    param.Type += param.Name.Substring(bracket_pos);
                    param.Name = param.Name.Substring(0, bracket_pos);
                }

                parameters.Add(param);
            }

            return parameters;
        }

        /// <summary>
        /// Gets the line number for a character position in the content.
        /// </summary>
        private int Get_Line_Number(string content, int position)
        {
            return content.Substring(0, position).Count(c => c == '\n') + 1;
        }

        /// <summary>
        /// Parses namespace declarations and returns a list of (start, end, name) ranges.
        /// Supports both block-scoped and file-scoped namespaces.
        /// </summary>
        private List<(int Start, int End, string Name)> Parse_Namespace_Ranges(string content)
        {
            var ranges = new List<(int Start, int End, string Name)>();

            // File-scoped namespace (C# 10+): namespace Foo.Bar;
            var file_scoped_pattern = new Regex(@"namespace\s+([\w.]+)\s*;", RegexOptions.Multiline);
            var file_scoped_match = file_scoped_pattern.Match(content);
            if (file_scoped_match.Success)
            {
                ranges.Add((file_scoped_match.Index, content.Length, file_scoped_match.Groups[1].Value));
                return ranges;
            }

            // Block-scoped namespaces: namespace Foo.Bar { ... }
            var block_pattern = new Regex(@"namespace\s+([\w.]+)\s*\{", RegexOptions.Multiline);
            foreach (Match match in block_pattern.Matches(content))
            {
                int start = match.Index;
                string name = match.Groups[1].Value;
                int brace_start = match.Index + match.Length - 1;

                // Find matching closing brace
                int depth = 1;
                int end = content.Length;
                for (int i = brace_start + 1; i < content.Length && depth > 0; i++)
                {
                    if (content[i] == '{')
                        depth++;
                    else if (content[i] == '}')
                        depth--;
                    if (depth == 0)
                        end = i;
                }

                ranges.Add((start, end, name));
            }

            return ranges;
        }

        /// <summary>
        /// Gets the namespace for a given position in the content.
        /// </summary>
        private string Get_Namespace_At_Position(List<(int Start, int End, string Name)> ranges, int position)
        {
            // Find the innermost namespace containing this position
            string result = string.Empty;
            foreach (var (start, end, name) in ranges)
            {
                if (position >= start && position <= end)
                {
                    // Prefer more specific (nested) namespace
                    if (string.IsNullOrEmpty(result) || name.Length > result.Length)
                    {
                        result = name;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Builds lookup indexes after scanning.
        /// </summary>
        private void Build_Indexes()
        {
            foreach (var entry in _entries)
            {
                // Index by file
                if (!_entries_by_file.ContainsKey(entry.File_Path))
                {
                    _entries_by_file[entry.File_Path] = new List<Data_Dictionary_Entry>();
                }
                _entries_by_file[entry.File_Path].Add(entry);

                // Index by kind
                if (!_entries_by_kind.ContainsKey(entry.Kind))
                {
                    _entries_by_kind[entry.Kind] = new List<Data_Dictionary_Entry>();
                }
                _entries_by_kind[entry.Kind].Add(entry);

                // Index by name (fully qualified)
                var qualified_name = string.IsNullOrEmpty(entry.Parent_Type)
                    ? entry.Name
                    : $"{entry.Parent_Type}.{entry.Name}";
                _entries_by_name[qualified_name] = entry;

                // Index by namespace
                var ns = string.IsNullOrEmpty(entry.Namespace) ? "(global)" : entry.Namespace;
                if (!_entries_by_namespace.ContainsKey(ns))
                {
                    _entries_by_namespace[ns] = new List<Data_Dictionary_Entry>();
                }
                _entries_by_namespace[ns].Add(entry);
            }
        }

        // =====================================================================
        // Query Methods
        // =====================================================================

        /// <summary>
        /// Gets entries by kind.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_By_Kind(Entry_Kind kind)
        {
            return _entries_by_kind.TryGetValue(kind, out var list) ? list : Enumerable.Empty<Data_Dictionary_Entry>();
        }

        /// <summary>
        /// Gets entries from a specific file.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_By_File(string file_path)
        {
            var full_path = Path.GetFullPath(file_path);
            return _entries_by_file.TryGetValue(full_path, out var list) ? list : Enumerable.Empty<Data_Dictionary_Entry>();
        }

        /// <summary>
        /// Gets an entry by name.
        /// </summary>
        public Data_Dictionary_Entry? Get_By_Name(string name)
        {
            return _entries_by_name.TryGetValue(name, out var entry) ? entry : null;
        }

        /// <summary>
        /// Searches entries by name pattern.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Search(string pattern, bool case_sensitive = false)
        {
            var regex = new Regex(pattern, case_sensitive ? RegexOptions.None : RegexOptions.IgnoreCase);
            return _entries.Where(e => regex.IsMatch(e.Name));
        }

        /// <summary>
        /// Gets all classes.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Classes() => Get_By_Kind(Entry_Kind.Class);

        /// <summary>
        /// Gets all structs.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Structs() => Get_By_Kind(Entry_Kind.Struct);

        /// <summary>
        /// Gets all enums.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Enums() => Get_By_Kind(Entry_Kind.Enum);

        /// <summary>
        /// Gets all constants (const and #define).
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Constants() =>
            Get_By_Kind(Entry_Kind.Constant).Concat(Get_By_Kind(Entry_Kind.Define));

        /// <summary>
        /// Gets all properties.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Properties() => Get_By_Kind(Entry_Kind.Property);

        /// <summary>
        /// Gets all fields.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Fields() => Get_By_Kind(Entry_Kind.Field);

        /// <summary>
        /// Gets all methods.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Methods() => Get_By_Kind(Entry_Kind.Method);

        /// <summary>
        /// Gets all constructors.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Constructors() => Get_By_Kind(Entry_Kind.Constructor);

        /// <summary>
        /// Gets all events.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Events() => Get_By_Kind(Entry_Kind.Event);

        /// <summary>
        /// Gets all delegates.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_Delegates() => Get_By_Kind(Entry_Kind.Delegate);

        // =====================================================================
        // Namespace Query Methods
        // =====================================================================

        /// <summary>
        /// Gets all unique namespaces found in the scanned code.
        /// </summary>
        public IEnumerable<string> Get_Namespaces()
        {
            return _entries_by_namespace.Keys.OrderBy(n => n);
        }

        /// <summary>
        /// Gets all entries in a specific namespace.
        /// Use "(global)" for entries without a namespace.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace(string namespace_name)
        {
            return _entries_by_namespace.TryGetValue(namespace_name, out var list)
                ? list
                : Enumerable.Empty<Data_Dictionary_Entry>();
        }

        /// <summary>
        /// Gets all entries in namespaces matching a pattern (supports wildcards).
        /// Example: "MyApp.*" matches "MyApp.Core", "MyApp.Data", etc.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace_Pattern(string pattern)
        {
            var regex_pattern = "^" + Regex.Escape(pattern).Replace("\\*", ".*") + "$";
            var regex = new Regex(regex_pattern, RegexOptions.IgnoreCase);

            return _entries_by_namespace
                .Where(kvp => regex.IsMatch(kvp.Key))
                .SelectMany(kvp => kvp.Value);
        }

        /// <summary>
        /// Gets entries filtered by namespace and kind.
        /// </summary>
        public IEnumerable<Data_Dictionary_Entry> Get_By_Namespace_And_Kind(string namespace_name, Entry_Kind kind)
        {
            return Get_By_Namespace(namespace_name).Where(e => e.Kind == kind);
        }

        /// <summary>
        /// Gets a summary of entry counts per namespace.
        /// </summary>
        public Dictionary<string, int> Get_Namespace_Summary()
        {
            return _entries_by_namespace
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Count)
                .OrderBy(kvp => kvp.Key)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        // =====================================================================
        // Export Methods
        // =====================================================================

        /// <summary>
        /// Exports the data dictionary to JSON.
        /// </summary>
        public string To_Json(bool indented = true)
        {
            var export_data = new
            {
                Root_Directory,
                Scan_Time,
                Total_Files_Scanned,
                Total_Entries = _entries.Count,
                Summary = new
                {
                    Classes = Get_By_Kind(Entry_Kind.Class).Count(),
                    Structs = Get_By_Kind(Entry_Kind.Struct).Count(),
                    Interfaces = Get_By_Kind(Entry_Kind.Interface).Count(),
                    Enums = Get_By_Kind(Entry_Kind.Enum).Count(),
                    Enum_Members = Get_By_Kind(Entry_Kind.Enum_Member).Count(),
                    Constants = Get_By_Kind(Entry_Kind.Constant).Count(),
                    Defines = Get_By_Kind(Entry_Kind.Define).Count(),
                    Fields = Get_By_Kind(Entry_Kind.Field).Count(),
                    Properties = Get_By_Kind(Entry_Kind.Property).Count(),
                    Methods = Get_By_Kind(Entry_Kind.Method).Count(),
                    Constructors = Get_By_Kind(Entry_Kind.Constructor).Count(),
                    Events = Get_By_Kind(Entry_Kind.Event).Count(),
                    Delegates = Get_By_Kind(Entry_Kind.Delegate).Count(),
                    Typedefs = Get_By_Kind(Entry_Kind.Typedef).Count()
                },
                Namespaces = Get_Namespace_Summary(),
                Entries = _entries.Where(e => e.Kind != Entry_Kind.Enum_Member && e.Kind != Entry_Kind.Field || !string.IsNullOrEmpty(e.Parent_Type) == false)
            };

            var options = new JsonSerializerOptions
            {
                WriteIndented = indented,
                Converters = { new JsonStringEnumConverter() }
            };

            return JsonSerializer.Serialize(export_data, options);
        }

        /// <summary>
        /// Exports the data dictionary to a JSON file.
        /// </summary>
        public void Save_To_Json(string file_path, bool indented = true)
        {
            File.WriteAllText(file_path, To_Json(indented));
        }

        /// <summary>
        /// Generates a summary report.
        /// </summary>
        public string Generate_Summary()
        {
            var lines = new List<string>
            {
                "=".PadRight(70, '='),
                " DATA DICTIONARY SUMMARY",
                "=".PadRight(70, '='),
                $" Root Directory:     {Root_Directory}",
                $" Scan Time:          {Scan_Time:yyyy-MM-dd HH:mm:ss}",
                $" Files Scanned:      {Total_Files_Scanned}",
                $" Total Entries:      {_entries.Count}",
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

            foreach (var kvp in Get_Namespace_Summary())
            {
                lines.Add($"   {kvp.Key,-40} {kvp.Value,5} entries");
            }

            lines.Add("=".PadRight(70, '='));

            return string.Join(Environment.NewLine, lines);
        }
    }
}
