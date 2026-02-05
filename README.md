<!-- @format -->

# Data Dictionary Generator

A powerful Windows desktop application for scanning and cataloging source code elements from C#, C, and C++ projects. Generate comprehensive data dictionaries that document all classes, structs, enums, constants, methods, properties, and more.

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Supported Languages and Elements](#supported-languages-and-elements)
- [Requirements](#requirements)
- [Building the Project](#building-the-project)
- [Usage Guide](#usage-guide)
  - [GUI Application](#gui-application)
  - [Programmatic API](#programmatic-api)
- [File Filters](#file-filters)
- [Search and Filtering](#search-and-filtering)
- [Export Options](#export-options)
- [Settings and Preferences](#settings-and-preferences)
- [Architecture Overview](#architecture-overview)
- [Project Structure](#project-structure)
- [License](#license)

---

## Overview

Data Dictionary Generator is a .NET 9.0 WinForms application designed to help developers, architects, and technical writers understand and document codebases. It recursively scans source directories, parses source files using regex-based analysis, and extracts structured information about all code elements.

The tool is particularly useful for:

- **Code Documentation**: Automatically generate documentation of all data types and members
- **Codebase Analysis**: Understand the structure and organization of unfamiliar codebases
- **Refactoring Planning**: Identify all constants, enums, and data structures before major refactoring
- **API Discovery**: Find all public classes, methods, and properties in a library
- **Cross-Language Projects**: Analyze mixed C#/C/C++ codebases in a single scan

---

## Features

### Core Functionality

- **Multi-Language Support**: Parses C# (.cs), C (.c, .h), and C++ (.cpp, .hpp) source files
- **Recursive Directory Scanning**: Automatically traverses subdirectories with configurable exclusion patterns
- **Namespace-Aware**: Properly tracks C# namespaces (both block-scoped and file-scoped)
- **Member Extraction**: Captures enum members, struct fields, method parameters with full details

### User Interface

- **Tree View**: Hierarchical display organized by file, namespace, and entry type with color-coded icons
- **Grid View**: Sortable table with all entry details, tooltips with full method signatures
- **Summary View**: Text-based statistical overview of the scanned codebase
- **Color Legend**: Visual guide mapping each entry kind to its tree view icon color
- **Context Menus**: Right-click to copy names, file paths, or open files in your editor

### Navigation

- **Double-Click to Open**: Jump directly to source code locations in VS Code or your default editor
- **Regex Search**: Powerful pattern matching to find specific elements by name
- **Kind Filtering**: Show/hide specific entry types (classes, methods, constants, etc.)
- **Case-Sensitive Search**: Optional case sensitivity for precise matching

### Export and Persistence

- **JSON Export**: Full data dictionary export with hierarchical structure
- **CSV Export**: Comma-separated values for spreadsheet analysis
- **HTML Export**: Styled, interactive HTML page with live filtering
- **Summary Export**: Text-based report suitable for documentation
- **Settings Persistence**: Save and restore display preferences (fonts, colors)
- **Auto-Save**: Optionally save settings on application exit

### Scan Comparison

- **Save Scan**: Save the current scan results as a JSON baseline
- **Load & Compare**: Load a previously saved scan and compare it against the current scan
- **Diff Report**: View added and removed entries between two scans in a dedicated results window

### Customization

- **Font Selection**: Customize fonts for Tree View, Grid View, and Summary
- **Color Themes**: Set foreground and background colors for each view
- **Configurable Filters**: Include/exclude patterns for file types and directories

---

## Supported Languages and Elements

### C# Elements

| Element Type    | Description                              | Example                                       |
| --------------- | ---------------------------------------- | --------------------------------------------- |
| **Class**       | Class declarations                       | `public class MyClass`                        |
| **Struct**      | Struct declarations (including readonly) | `public readonly struct Point`                |
| **Interface**   | Interface declarations                   | `public interface IMyInterface`               |
| **Enum**        | Enum declarations with base type         | `public enum Status : byte`                   |
| **Enum Member** | Individual enum values                   | `Active = 1`                                  |
| **Constant**    | `const` declarations                     | `public const int MaxSize = 100`              |
| **Field**       | Private backing fields                   | `private int _count`                          |
| **Property**    | Property declarations                    | `public string Name { get; set; }`            |
| **Method**      | Method declarations with parameters      | `public void Process(int id)`                 |
| **Constructor** | Constructor declarations                 | `public MyClass(string name)`                 |
| **Event**       | Event declarations                       | `public event EventHandler Changed`           |
| **Delegate**    | Delegate declarations                    | `public delegate void Handler(object sender)` |

### C/C++ Elements

| Element Type    | Description                            | Example                            |
| --------------- | -------------------------------------- | ---------------------------------- |
| **Struct**      | Struct definitions (including typedef) | `typedef struct { int x; } Point;` |
| **Enum**        | Enum definitions                       | `enum Status { OK, ERROR };`       |
| **Enum Member** | Individual enum values                 | `OK = 0`                           |
| **Constant**    | `const` variable declarations          | `const int MAX_SIZE = 100;`        |
| **Define**      | `#define` macro constants              | `#define BUFFER_SIZE 1024`         |
| **Typedef**     | Type alias definitions                 | `typedef unsigned int uint32;`     |
| **Method**      | Function definitions                   | `int calculate(int x, int y)`      |
| **Field**       | Struct member fields                   | `int width;`                       |

---

## Requirements

- **Operating System**: Windows 7 or later
- **Runtime**: .NET 9.0 Runtime (Windows Desktop)
- **Development**: Visual Studio 2022 or later (for building from source)

---

## Building the Project

### Using Visual Studio

1. Open `Data_Dictionary_Generator.csproj` in Visual Studio 2022
2. Select **Build** > **Build Solution** (or press `Ctrl+Shift+B`)
3. Run the application with **Debug** > **Start Debugging** (or press `F5`)

### Using .NET CLI

```bash
# Navigate to the project directory
cd Data_Dictionary_Generator

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

### Creating a Release Build

```bash
# Build optimized release version
dotnet build -c Release

# Or publish as a self-contained executable
dotnet publish -c Release -r win-x64 --self-contained
```

---

## Usage Guide

### GUI Application

#### 1. Select a Directory

1. Click the **Browse (...)** button or use **File > Open Directory** (`Ctrl+O`)
2. Navigate to the root folder of your source code project
3. The path will appear in the "Root Directory" text box

#### 2. Configure File Filters

- **C# (.cs)**: Check to include C# source files
- **C/C++ (.c/.cpp)**: Check to include C and C++ source files
- **Headers (.h/.hpp)**: Check to include header files

You can also specify:

- **Include Patterns**: Comma-separated glob patterns (e.g., `*.cs, *.h`)
- **Exclude Dirs**: Directories to skip (default: `bin, obj, .git, .vs, node_modules`)

#### 3. Scan the Directory

Click **Scan Directory** to begin analysis. The status bar shows progress and results.

#### 4. Navigate Results

**Tree View Tab**:

- Entries are organized hierarchically: File > Namespace > Entry Type
- Expand/collapse nodes to explore the structure
- Double-click an entry to open it in VS Code at the exact line number
- Right-click for context menu options (Copy Name, Copy Path, Open)

**Grid View Tab**:

- All entries displayed in a sortable table
- Click column headers to sort
- Columns: Kind, Name, Type, Value, Access, Namespace, File, Line
- Double-click a row to open the source file

**Summary Tab**:

- Statistical overview of the scanned codebase
- Shows counts by entry type and namespace breakdown

#### 5. Filter and Search

**Kind Filter** (left panel):

- Check/uncheck entry types to show or hide them
- Use "Select All" or "Clear All" buttons for quick selection

**Search Box**:

- Enter a regex pattern to filter by name
- Check "Case Sensitive" for exact case matching
- Press Enter or click "Search" to apply
- Click "Clear" to reset the search

#### 6. Export Results

- **File > Export to JSON** (`Ctrl+S`): Save full data dictionary as JSON
- **File > Export Summary**: Save text summary report
- **File > Export to CSV**: Save data dictionary as a CSV file for spreadsheets
- **File > Export to HTML**: Save as a styled HTML page with interactive filtering

#### 7. Save and Compare Scans

- **File > Save Scan**: Save the current scan as a JSON baseline file
- **File > Load & Compare**: Load a previously saved scan and compare it to the current results to see what entries were added or removed

### Programmatic API

The `Data_Dictionary` class can be used directly in your own .NET applications:

```csharp
using Data_Dictionary_Generator;

// Create a new data dictionary
var dictionary = new Data_Dictionary();

// Scan a directory with default patterns
dictionary.Scan_Directory(@"C:\MyProject");

// Or scan with custom patterns
dictionary.Scan_Directory(
    @"C:\MyProject",
    include_patterns: new[] { "*.cs" },
    exclude_patterns: new[] { "bin", "obj", "Tests" }
);

// Query by kind
var classes = dictionary.Get_Classes();
var enums = dictionary.Get_Enums();
var constants = dictionary.Get_Constants();
var methods = dictionary.Get_Methods();

// Query by namespace
var namespaces = dictionary.Get_Namespaces();
var coreEntries = dictionary.Get_By_Namespace("MyApp.Core");
var appEntries = dictionary.Get_By_Namespace_Pattern("MyApp.*");

// Search by name (regex)
var results = dictionary.Search("Motor.*", case_sensitive: false);

// Get entry by exact name
var entry = dictionary.Get_By_Name("MyClass");

// Access entry properties
foreach (var cls in dictionary.Get_Classes())
{
    Console.WriteLine($"Class: {cls.Name}");
    Console.WriteLine($"  Namespace: {cls.Namespace}");
    Console.WriteLine($"  File: {cls.File_Path}:{cls.Line_Number}");
    Console.WriteLine($"  Access: {cls.Access_Modifier}");
}

// For methods, access parameters
foreach (var method in dictionary.Get_Methods())
{
    Console.WriteLine($"Method: {method.Signature}");
    Console.WriteLine($"  Return Type: {method.Data_Type}");
    foreach (var param in method.Parameters)
    {
        Console.WriteLine($"  Param: {param.Type} {param.Name}");
    }
}

// Export to JSON
string json = dictionary.To_Json(indented: true);
dictionary.Save_To_Json(@"C:\output\data_dictionary.json");

// Generate summary report
string summary = dictionary.Generate_Summary();
Console.WriteLine(summary);
```

---

## File Filters

### Include Patterns

Specify which file types to scan using glob patterns:

| Pattern | Files Matched    |
| ------- | ---------------- |
| `*.cs`  | C# source files  |
| `*.c`   | C source files   |
| `*.cpp` | C++ source files |
| `*.h`   | C header files   |
| `*.hpp` | C++ header files |

Multiple patterns can be combined: `*.cs, *.c, *.cpp, *.h`

### Exclude Patterns

Directories matching these patterns are skipped during scanning:

| Default Exclusions | Description              |
| ------------------ | ------------------------ |
| `bin`              | Build output directories |
| `obj`              | Intermediate build files |
| `.git`             | Git repository data      |
| `.vs`              | Visual Studio settings   |
| `node_modules`     | Node.js dependencies     |

Add custom exclusions as comma-separated values: `bin, obj, Tests, Generated`

---

## Search and Filtering

### Regex Search

The search box supports full .NET regular expression syntax:

| Pattern             | Matches                                                 |
| ------------------- | ------------------------------------------------------- |
| `Motor`             | Any name containing "Motor"                             |
| `^Motor`            | Names starting with "Motor"                             |
| `Motor$`            | Names ending with "Motor"                               |
| `Motor.*Controller` | "Motor" followed by anything, then "Controller"         |
| `^Get\w+Async$`     | Async getter methods (GetUserAsync, GetDataAsync, etc.) |
| `^I[A-Z]`           | Interface names (IService, IRepository, etc.)           |

### Kind Filter

Filter entries by type using the checkbox list:

- **Class**: C# class declarations
- **Struct**: C#/C/C++ struct definitions
- **Interface**: C# interface declarations
- **Enum**: Enumeration types
- **Enum_Member**: Individual enum values
- **Constant**: const declarations and static readonly fields
- **Field**: Private backing fields
- **Property**: C# properties
- **Method**: Methods and functions
- **Constructor**: Class constructors
- **Event**: C# events
- **Delegate**: Delegate types
- **Typedef**: C/C++ type aliases
- **Define**: C/C++ preprocessor macros

---

## Export Options

### JSON Export

The JSON export includes:

```json
{
  "Root_Directory": "C:\\MyProject",
  "Scan_Time": "2024-01-15T10:30:00",
  "Total_Files_Scanned": 42,
  "Total_Entries": 256,
  "Summary": {
    "Classes": 15,
    "Structs": 8,
    "Interfaces": 5,
    "Enums": 12,
    "Methods": 89,
    ...
  },
  "Namespaces": {
    "MyApp.Core": 45,
    "MyApp.Data": 32,
    ...
  },
  "Entries": [
    {
      "Name": "MyClass",
      "Kind": "Class",
      "Language": "CSharp",
      "Data_Type": "class",
      "File_Path": "...",
      "Line_Number": 15,
      "Access_Modifier": "public",
      "Namespace": "MyApp.Core"
    },
    ...
  ]
}
```

### CSV Export

The CSV export produces a standard comma-separated file with the following columns:

```
Kind,Name,Type,Value,Access,Modifiers,Namespace,File,Line
```

This format can be opened directly in Excel, Google Sheets, or any spreadsheet application for further analysis, sorting, and filtering.

### HTML Export

The HTML export generates a self-contained, styled web page featuring:

- Responsive design with a clean, modern layout
- Summary statistics at the top (root directory, scan time, file/entry counts)
- Entry counts by kind displayed as colored badges
- Full data table with color-coded kind labels
- **Interactive filtering**: A search box that filters the table in real time by entry name
- No external dependencies -- works offline in any browser

### Summary Export

The text summary provides a human-readable overview:

```
======================================================================
 DATA DICTIONARY SUMMARY
======================================================================
 Root Directory:     C:\MyProject
 Scan Time:          2024-01-15 10:30:00
 Files Scanned:      42
 Total Entries:      256
----------------------------------------------------------------------
 ELEMENT COUNTS:
----------------------------------------------------------------------
   Classes:          15
   Structs:          8
   Interfaces:       5
   Enums:            12
   Enum Members:     48
   Constants:        23
   ...
----------------------------------------------------------------------
 NAMESPACES:
----------------------------------------------------------------------
   MyApp.Core                                    45 entries
   MyApp.Data                                    32 entries
   ...
======================================================================
```

---

## Settings and Preferences

### Display Settings

Access via **Options** menu:

| Setting              | Description                                   |
| -------------------- | --------------------------------------------- |
| Tree View Font       | Font family and size for tree view            |
| Tree View Text Color | Foreground color for tree view text           |
| Tree View Background | Background color for tree view                |
| Grid View Font       | Font for data grid cells and headers          |
| Grid View Text Color | Foreground color for grid cells               |
| Grid View Background | Background color for grid                     |
| Summary Font         | Font for summary text (monospace recommended) |
| Summary Text Color   | Foreground color for summary                  |
| Summary Background   | Background color for summary                  |

### Persistence

- **Save Settings Now**: Manually save current settings
- **Auto-Save on Exit**: Automatically save settings when closing the application

Settings are stored in: `%AppData%\DataDictionaryGenerator\settings.json`

### Reset to Defaults

Use **Options > Reset to Defaults** to restore original settings:

- Tree View: Consolas 9pt, system colors
- Grid View: Microsoft Sans Serif 8.25pt, system colors
- Summary: Consolas 10pt, system colors

---

## Architecture Overview

### Core Components

```
Data_Dictionary_Generator/
├── Data_Dictionary.cs      # Core parsing engine and data model
├── MainForm.cs             # UI logic and event handlers
├── MainForm.Designer.cs    # WinForms designer-generated code
└── Program.cs              # Application entry point
```

### Class Hierarchy

```
Data_Dictionary_Generator
├── Entry_Kind (enum)           # Types of code elements
├── Source_Language (enum)      # Supported languages
├── Parameter_Info (class)      # Method parameter details
├── Data_Dictionary_Entry       # Single code element
├── Data_Dictionary             # Main scanning engine
├── Display_Settings_Class             # Serializable preferences
└── MainForm                    # WinForms application
```

### Data Flow

```
[Source Directory]
       │
       ▼
[File Discovery] ─── Include/Exclude Patterns
       │
       ▼
[Language Detection] ─── .cs → C# Parser
       │                 .c/.h → C Parser
       │                 .cpp/.hpp → C++ Parser
       ▼
[Regex-Based Parsing]
       │
       ▼
[Index Building] ─── By File
       │             By Kind
       │             By Name
       │             By Namespace
       ▼
[Data_Dictionary_Entry Collection]
       │
       ▼
[UI Display] ─── Tree View
       │         Grid View
       │         Summary
       ▼
[Export] ─── JSON
       │     CSV
       │     HTML
       │     Text Summary
       ▼
[Scan Comparison] ─── Save Baseline
                      Load & Compare
                      Diff Report
```

---

## Project Structure

```
Data_Dictionary_Generator/
│
├── Data_Dictionary_Generator.csproj   # Project configuration
├── Program.cs                          # Entry point
│
├── Data_Dictionary.cs                  # Core library
│   ├── Entry_Kind                      # Enum of entry types
│   ├── Source_Language                 # Enum of languages
│   ├── Parameter_Info                  # Method parameter model
│   ├── Data_Dictionary_Entry           # Code element model
│   └── Data_Dictionary                 # Main engine class
│       ├── Scan_Directory()            # Entry point for scanning
│       ├── Parse_CSharp()              # C# parser
│       ├── Parse_C_Cpp()               # C/C++ parser
│       ├── Get_By_Kind()               # Query by type
│       ├── Get_By_Namespace()          # Query by namespace
│       ├── Search()                    # Regex search
│       ├── To_Json()                   # JSON export
│       └── Generate_Summary()          # Text summary
│
├── MainForm.cs                         # UI code-behind
│   ├── Display_Settings_Class          # Settings model
│   ├── SaveSettings()                  # Persist preferences
│   ├── LoadSettings()                  # Load preferences
│   ├── Update_Tree_View()              # Populate tree
│   ├── Update_Grid_View()              # Populate grid
│   ├── Update_Summary()                # Generate summary text
│   ├── Export_To_Csv()                 # CSV export
│   ├── Export_To_Html()                # HTML export
│   └── Compare_With_Saved_Scan()       # Scan comparison
│
├── MainForm.Designer.cs                # WinForms designer code
│
├── bin/                                # Build output
│   ├── Debug/
│   └── Release/
│
└── obj/                                # Intermediate files
```

---

## Keyboard Shortcuts

| Shortcut                | Action           |
| ----------------------- | ---------------- |
| `Ctrl+O`                | Open Directory   |
| `Ctrl+S`                | Export to JSON   |
| `Alt+F4`                | Exit Application |
| `Enter` (in search box) | Execute Search   |

---

## Troubleshooting

### Common Issues

**No entries found after scanning**

- Verify the selected directory contains source files
- Check that file type checkboxes (C#, C/C++, Headers) are enabled
- Ensure files aren't being excluded by exclude patterns

**Double-click doesn't open file**

- VS Code must be installed and in the system PATH
- Alternatively, the default application for the file type will be used

**Settings not persisting**

- Ensure "Auto-Save on Exit" is checked
- Verify write permissions to `%AppData%\DataDictionaryGenerator\`

**Slow scanning on large codebases**

- Add frequently changing directories (node_modules, packages) to exclude list
- Limit file types to only those needed

---

## License

This project is provided as-is for educational and personal use.

---

## Contributing

Contributions are welcome! Areas for potential enhancement:

- Additional language support (Java, Python, TypeScript)
- Roslyn-based parsing for improved C# accuracy
- Cross-reference analysis (who calls what)
- Batch processing / command-line interface
- Documentation comment extraction (XML docs, Doxygen)

---

## Version History

### v1.0.0

- Initial release
- C#, C, and C++ source file parsing
- Tree View with color-coded icons, Grid View with tooltips, and Summary displays
- Export to JSON, CSV, HTML, and text summary
- Save scan baselines and compare against new scans
- Customizable display settings with persistence
- Color legend for entry kind identification
