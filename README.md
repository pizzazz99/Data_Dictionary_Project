# Data Dictionary Generator

> A Windows desktop tool that scans C#, C, and C++ source code and produces a
> comprehensive, searchable, filterable, and exportable **data dictionary** of
> every significant code element in your codebase — complete with cyclomatic
> complexity metrics and colour-coded severity indicators.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Screenshots / UI Layout](#screenshots--ui-layout)
- [Supported Languages & Elements](#supported-languages--elements)
- [Complexity Metrics](#complexity-metrics)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Building](#building)
  - [Running](#running)
- [Usage Guide](#usage-guide)
  - [1. Select a Directory](#1-select-a-directory)
  - [2. Choose File Types](#2-choose-file-types)
  - [3. Scan](#3-scan)
  - [4. Browse Results](#4-browse-results)
  - [5. Filter & Search](#5-filter--search)
  - [6. Open Source Files](#6-open-source-files)
  - [7. Export](#7-export)
  - [8. Compare Scans](#8-compare-scans)
- [Export Formats](#export-formats)
- [Scan Comparison](#scan-comparison)
- [Display Customisation](#display-customisation)
- [Settings Persistence](#settings-persistence)
- [Project Structure](#project-structure)
- [Key Classes & Responsibilities](#key-classes--responsibilities)
- [Complexity Colour Scale](#complexity-colour-scale)
- [Keyboard Shortcuts & Tips](#keyboard-shortcuts--tips)
- [Known Limitations](#known-limitations)
- [License](#license)

---

## Overview

Data Dictionary Generator solves a practical problem faced by developers working
on large or legacy codebases: **"What is in this project, and where is it?"**

Rather than manually grepping through files or relying on IDE symbol search, this
tool performs a full directory scan and presents every class, method, property,
constant, enum, field, struct, interface, delegate, event, typedef, and `#define`
in a unified, cross-file view — alongside code quality metrics.

---

## Features

| Category | Details |
|---|---|
| **Language support** | C# (`.cs`), C (`.c`), C++ (`.cpp`), Headers (`.h`, `.hpp`) |
| **Element detection** | 16 distinct entry kinds (see table below) |
| **Code metrics** | Cyclomatic complexity, line count, max nesting depth per method |
| **Tree view** | Hierarchical: File → Namespace → Kind → Entry → Members |
| **Grid view** | Flat, sortable, all fields in one table, colour-coded complexity |
| **Summary panel** | Plain-text counts and breakdown, copyable / exportable |
| **Kind filter** | Multi-select checklist — show/hide any combination of entry types |
| **Search** | Regex or plain-text, optional case-sensitivity, matches name and FQN |
| **Complexity filter** | Minimum complexity threshold slider to surface problematic methods |
| **Export** | JSON, CSV, HTML (self-contained with live filter), plain-text summary |
| **Scan comparison** | Diff any two saved JSON scans to track Added / Removed entries |
| **Open in editor** | Double-click any entry to open the source file at the exact line in VS Code (or system default) |
| **Display settings** | Per-panel font, foreground, and background colour, persisted to disk |
| **Auto-save** | Optionally save all settings and last directory on exit |

---

## Screenshots / UI Layout

```
┌──────────────────────────────────────────────────────────────────────────┐
│  Menu Bar:  File | View | Options                                        │
├──────────────────────────────────────────────────────────────────────────┤
│  Root Directory: [___________________________]  [Browse]  [Scan]         │
│  File Types: [✓] C#   [✓] C/C++   [✓] Headers   Include: *.cs, *.cpp…  │
│  Exclude patterns: [bin, obj, .git]                                      │
├─────────────────────────────┬────────────────────────────────────────────┤
│  Tree View                  │  Grid View (sortable columns)              │
│                             │  Kind | Name | Type | Value | Access | … │
│  📄 MyProject/Foo.cs        │  ──────────────────────────────────────── │
│    namespace App            │  Class   | Foo       | …  |   | public |  │
│      [Class] Foo            │  Method  | Bar(…)    | …  |   | public |  │
│        [Method] Bar(…)      │  Field   | _count    | int|   | private|  │
│        [Field]  _count      │  …                                        │
│  📄 MyProject/Baz.h         ├────────────────────────────────────────────┤
│    …                        │  Summary Panel (plain text)                │
│                             │  Total entries: 412                        │
│  Colour Legend              │  Classes: 24 | Methods: 187 | …           │
├─────────────────────────────┴────────────────────────────────────────────┤
│  Kind Filter: [✓]Class [✓]Method [✓]Field … [Select All] [Clear All]   │
│  Search: [______________] [Search] [Clear]  [✓]Case sensitive           │
│  [✓] Min Complexity: [10 ▲▼]                                            │
├──────────────────────────────────────────────────────────────────────────┤
│  Status bar:  Scan complete. 412 entries in 38 files.   Total: 412 | …  │
└──────────────────────────────────────────────────────────────────────────┘
```

---

## Supported Languages & Elements

### C# (`.cs`)

| Kind | Example |
|---|---|
| `Class` | `public class MyService` |
| `Struct` | `public struct Vector3` |
| `Interface` | `public interface IRepository<T>` |
| `Enum` | `public enum Status` |
| `Enum_Member` | `Active, Inactive` (children of an Enum) |
| `Constant` | `public const int MaxRetries = 3;` |
| `Field` | `private int _count;` |
| `Property` | `public string Name { get; set; }` |
| `Method` | `public void ProcessData(…)` |
| `Constructor` | `public MyService(ILogger logger)` |
| `Event` | `public event EventHandler DataChanged;` |
| `Delegate` | `public delegate void Callback(int result);` |

### C / C++ (`.c`, `.cpp`, `.h`, `.hpp`)

| Kind | Example |
|---|---|
| `Struct` | `typedef struct { … } Point;` |
| `Enum` | `enum Color { Red, Green, Blue };` |
| `Typedef` | `typedef unsigned int uint32_t;` |
| `Define` | `#define MAX_BUFFER 4096` |
| `Constant` | `const int TIMEOUT = 30;` |
| `Function` | `int calculate_score(Player* p, int level)` |

---

## Complexity Metrics

For each **method**, **constructor**, and **function**, the scanner computes:

| Metric | Description |
|---|---|
| **Cyclomatic Complexity** | McCabe complexity — number of linearly independent paths through the code. Counts `if`, `else if`, `while`, `for`, `foreach`, `case`, `catch`, `&&`, `\|\|`, `??`, `?.` |
| **Line Count** | Total lines spanned by the method body |
| **Max Nesting Depth** | Deepest level of brace/block nesting within the method |

These metrics are shown in the grid view, in tooltips, in CSV export, and in the
HTML export with full colour coding.

---

## Getting Started

### Prerequisites

- **Windows** 10 or later (WinForms application)
- **.NET 6.0** or later (or .NET Framework 4.7.2+, depending on project target)
- **Visual Studio 2022** (recommended) or `dotnet` CLI
- Optional: **VS Code** on `PATH` for the open-at-line feature

### Building

```bash
# Clone the repository
git clone https://github.com/your-org/data-dictionary-generator.git
cd data-dictionary-generator

# Restore dependencies and build
dotnet build -c Release
```

Or open `DataDictionaryGenerator.sln` in Visual Studio and press **Ctrl+Shift+B**.

### Running

```bash
dotnet run --project DataDictionaryGenerator
```

Or launch the compiled `DataDictionaryGenerator.exe` from `bin/Release/`.

---

## Usage Guide

### 1. Select a Directory

Click **Browse** (or use **File → Open Directory**) and navigate to the root
folder of the project you want to scan. The full path appears in the text box.
The last used directory is remembered between sessions.

### 2. Choose File Types

Tick one or more of the file-type checkboxes:

| Checkbox | Patterns added |
|---|---|
| **C#** | `*.cs` |
| **C/C++** | `*.c`, `*.cpp` |
| **Headers** | `*.h`, `*.hpp` |

You can also type additional glob patterns in the **Include patterns** text box
(comma- or semicolon-separated), and add folders or patterns to **Exclude
patterns** (e.g., `bin, obj, .git, third_party`).

### 3. Scan

Click **Scan Directory**. A progress bar in the status strip shows scan
progress (`current / total files`). On completion the status bar reports the
total number of entries found and files scanned.

### 4. Browse Results

Results appear simultaneously in three panels:

- **Tree View** (left) — grouped by File → Namespace → Entry. Enum members and
  struct members appear as child nodes. Each node has a colour-coded icon
  matching the entry kind.
- **Grid View** (right-top) — flat, fully sortable table with columns for Kind,
  Name/Signature, Type, Value, Access, Namespace, File, Line, Complexity, Lines,
  and Nesting.
- **Summary Panel** (right-bottom) — plain-text statistical breakdown.

Hover over any grid row to see a tooltip with the full method signature,
parameter list, and metric details.

### 5. Filter & Search

**By Kind:**
Use the checklist at the bottom to include/exclude any combination of entry
types. Click **Select All** or **Clear All** for quick bulk changes.

**By Name:**
Type a search term in the Search box (supports regular expressions) and press
**Enter** or click **Search**. Toggle **Case sensitive** as needed. The search
matches both the short name and the fully-qualified name.

**By Complexity:**
Tick **Min Complexity** and set the threshold spinner to surface only methods at
or above that cyclomatic complexity score. Useful for identifying refactoring
candidates.

### 6. Open Source Files

- **Double-click** any tree node or grid row to open the source file at the
  exact line number.
- The tool first attempts to launch **VS Code** with `code --goto "file:line"`.
- If VS Code is not found on the `PATH`, it falls back to the OS default
  application for that file type.
- Right-clicking a tree node also offers **Copy Name**, **Copy Full Path**, and
  **Open File**.

### 7. Export

Use the **File** menu:

| Menu Item | Output |
|---|---|
| Export → JSON | Full structured data dictionary as JSON |
| Export → CSV | Flat comma-separated file, all visible (filtered) entries |
| Export → HTML | Self-contained HTML report with live filter and colour coding |
| Export → Summary | Plain-text summary matching the Summary panel |
| Save Scan | JSON snapshot suitable for later comparison |

All exports respect the current filter state — only the entries currently
visible in the grid are included.

### 8. Compare Scans

1. Save a baseline scan: **File → Save Scan** → save as `baseline.json`.
2. Later, scan the same (or modified) directory again.
3. **File → Load and Compare** → select your `baseline.json`.
4. A results window shows all **Added** and **Removed** entries with file and
   line locations.

This is useful for code-review workflows, CI change tracking, or auditing API
surface changes between releases.

---

## Export Formats

### JSON

Structured export of all `Data_Dictionary_Entry` objects plus scan metadata
(root directory, scan timestamp, file count). Can be re-loaded for comparison.

### CSV

RFC 4180-compliant. Columns: `Kind, Name, Type, Value, Access, Modifiers,
Namespace, File, Line, Complexity, Lines, Nesting`. Fields with embedded commas
or quotes are properly escaped.

### HTML

Self-contained single file with:
- Scan metadata header (root, timestamp, file/entry counts)
- Entry counts by kind
- Live JavaScript filter input (no server required)
- Colour-coded complexity cells
- Entry-kind colour classes for visual scanning
- Responsive table layout

### Plain-Text Summary

Human-readable breakdown: total counts by kind, file list, and aggregate
statistics. Matches the Summary panel displayed in the application.

---

## Scan Comparison

The comparison engine keys entries by `"{Namespace}.{Name}.{Kind}"`.

| Change | Detected |
|---|---|
| New class / method / field added | ✅ Shown as **Added** |
| Existing class / method / field removed | ✅ Shown as **Removed** |
| Entry renamed | ⚠️ Appears as one Remove + one Add |
| Signature changed (same name) | ⚠️ Not currently detected as Modified |
| Line number change only | Not reported (not a structural change) |

A **Modified** list is present in the data model for future enhancement.

---

## Display Customisation

All three result panels can be independently styled via **Options** menu:

| Panel | Configurable |
|---|---|
| Tree View | Font (family, size, bold, italic), text colour, background colour |
| Grid View | Font, text colour, background colour |
| Summary | Font, text colour, background colour |

**Options → Reset to Defaults** restores all panels to their original settings:
- Tree View: Consolas 9pt
- Grid View: Microsoft Sans Serif 8.25pt
- Summary: Consolas 10pt

---

## Settings Persistence

Settings are saved as JSON to:

```
%APPDATA%\DataDictionaryGenerator\settings.json
```

The file is created automatically on first save. It stores:

- Font family, size, bold, and italic flags for each panel
- Foreground and background colours as ARGB integers
- Last scanned directory path
- Auto-save-on-exit preference

**Auto-save** (enabled by default) writes settings automatically when the
application closes. Disable it via **Options → Auto-Save on Exit**. You can
also save manually at any time via **Options → Save Settings**.

---

## Project Structure

```
DataDictionaryGenerator/
├── MainForm.cs                  ← This file: UI, events, filters, export, comparison
├── MainForm.Designer.cs         ← Auto-generated WinForms layout
├── Data_Dictionary.cs           ← Model: entry list, Scan_Directory(), JSON I/O
├── Data_Dictionary_Entry.cs     ← Single entry POCO + parameter model
├── Entry_Kind.cs                ← Enum of all 16 recognised element categories
├── Code_Metrics.cs              ← Static helpers: complexity calculation, rating
├── Display_Settings_Class.cs    ← (also defined in MainForm.cs) Settings POCO
└── Program.cs                   ← Application entry point
```

---

## Key Classes & Responsibilities

### `MainForm`

The single WinForms `Form` acting as the application shell and primary
controller. Partial class — layout is in `MainForm.Designer.cs`.

### `Data_Dictionary`

The model. Owns the master `List<Data_Dictionary_Entry>` and drives the
directory scan. Provides `Save_To_Json()`, `Generate_Summary()`, and
`Get_By_Kind()`.

### `Data_Dictionary_Entry`

A single catalogued element. Key fields:

| Field | Description |
|---|---|
| `Kind` | `Entry_Kind` enum value |
| `Name` | Short identifier |
| `Fully_Qualified_Name` | Namespace-qualified name |
| `Signature` | Full method signature including parameters |
| `Parameters` | List of `Parameter_Info` (type, name, modifier, default) |
| `Data_Type` | Return type / field type |
| `Access_Modifier` | `public`, `private`, `protected`, etc. |
| `Modifiers` | `static`, `virtual`, `abstract`, `readonly`, etc. |
| `Namespace` | Enclosing namespace |
| `File_Path` | Absolute path to source file |
| `Line_Number` | 1-based line of declaration |
| `Cyclomatic_Complexity` | McCabe score (methods only) |
| `Line_Count` | Method body line span |
| `Nesting_Depth` | Maximum brace nesting depth |
| `Members` | Child entries (enum values, struct members) |

### `Entry_Kind`

```csharp
enum Entry_Kind {
    File, Namespace, Class, Struct, Interface,
    Enum, Enum_Member, Constant, Define, Field,
    Property, Method, Constructor, Event, Delegate, Typedef
}
```

### `Code_Metrics`

Static utility. `Rate_Complexity(int score)` returns a human-readable label:

| Score | Label |
|---|---|
| 1–5 | `"Simple"` |
| 6–10 | `"Moderate"` |
| 11–20 | `"Complex"` |
| > 20 | `"Very High"` |

### `Display_Settings_Class`

Serialisable POCO for all user display preferences. Default values are set in
the parameterless constructor so the application works correctly even if no
settings file exists.

---

## Complexity Colour Scale

| Cyclomatic Score | Colour | Hex | Meaning |
|---|---|---|---|
| 0 | *(none)* | — | Not a method / not calculated |
| 1 – 5 | 🟩 Green | `#C6EFCE` | Simple, low risk |
| 6 – 10 | 🟨 Yellow | `#FFEB9C` | Moderate, review recommended |
| 11 – 20 | 🟧 Orange | `#FFC784` | Complex, refactoring advisable |
| > 20 | 🟥 Red | `#FF9999` | Very high risk, hard to test |

The same scale applies in the grid view cells, the HTML export, and the tooltip
text shown on hover.

---

## Keyboard Shortcuts & Tips

| Action | Shortcut / Tip |
|---|---|
| Trigger search | Press **Enter** in the Search box |
| Open entry in editor | **Double-click** a tree node or grid row |
| Copy entry name | Right-click tree node → **Copy Name** |
| Copy file path + line | Right-click tree node → **Copy Full Path** |
| Expand all tree nodes | **View → Expand All** |
| Collapse all tree nodes | **View → Collapse All** |
| Select all kinds | **Select All** button in the filter panel |
| See full method signature | Hover over any grid row |
| Find complex methods | Tick **Min Complexity** and set threshold |

---

## Known Limitations

- **Scan comparison** does not detect signature changes for entries with the
  same name and kind — a rename appears as one Remove plus one Add.
- The C/C++ parser uses regex-based heuristics and may miss elements in heavily
  macro-generated or template-heavy code.
- **Modified** entries (same key, changed type/signature) are modelled but not
  yet populated by the comparison engine.
- The application is **Windows-only** (WinForms).
- Very large codebases (100k+ files) may experience UI lag during tree view
  rebuild; consider using exclude patterns to limit scope.

---

## License

[Your license here]
