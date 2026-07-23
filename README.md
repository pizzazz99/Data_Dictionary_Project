# Data Dictionary Generator

A Windows desktop tool that scans C#, C, and C++ codebases and produces a
comprehensive **data dictionary** — a searchable, filterable catalog of every
class, struct, interface, enum, constant, field, property, method, constructor,
event, delegate, typedef, and `#define` found in the source tree.

In addition to cataloging entries, the tool calculates **code quality metrics**
for every method and constructor: cyclomatic complexity, nesting depth, line
counts, Halstead volume and difficulty, and a maintainability index — then
surfaces the results as an actionable summary report.

---

## Features

### Scanning
- Recursively scans a root directory for `.cs`, `.c`, `.cpp`, `.h`, and `.hpp` files
- Configurable include patterns (glob) and exclude directories (comma-separated)
- Progress bar with live file count during scan
- Supports both block-scoped (`namespace Foo { }`) and file-scoped (`namespace Foo;`) C# namespaces

### Entry Types Detected

| Language | Entry Types |
|----------|-------------|
| C# | Class, Struct, Interface, Enum, Enum Member, Constant, Static Readonly, Field, Property, Method, Constructor, Event, Delegate |
| C / C++ | Struct, Enum, Enum Member, Typedef, `#define` macro, Constant, Function |

### Result Views

**Tree View**
- Entries grouped by file → namespace → kind → name
- Colored icons per entry kind
- Double-click any entry to open the source file at the correct line
- Right-click context menu: Copy Name, Copy Full Path, Open File

**Grid View**
- Sortable, resizable columns: Kind / Name / Type / Value / Access / Namespace / File / Line / Complexity / Lines / Nesting
- Complexity column color-coded: green ≤5, yellow ≤10, orange ≤20, red >20
- Hover tooltip shows full method signature, parameters, and metrics
- Double-click row opens source file at line

**Summary Report**
Plain-text report with the following sections:

| Section | Description |
|---------|-------------|
| Element Counts | Totals per entry kind |
| Namespaces | Entry count per namespace |
| Top 10 Complex Methods | Sorted by cyclomatic complexity |
| Top 10 Longest Methods | Sorted by line count |
| Top 10 Deepest Nesting | Sorted by max brace depth |
| Methods with 5+ Parameters | Parameter overload candidates |
| God Classes | Classes with 20+ members |
| Duplicate Method Names | Same name in 3+ files |
| Dead Code Candidates | Private methods with unique names |
| Comment Coverage | Project-wide ratio + least/best documented methods |
| Maintainability Index | Bottom 10 by MI score (0–100) |
| Technical Debt Estimate | Hours and days derived from MI × code lines |
| File Level Summary | Per-file entries / methods / lines / avg MI / avg CC |
| Halstead Effort | Top 10 hardest methods with estimated minutes to understand |

**Call Hierarchy**
Interactive call graph, built automatically after every scan by statically
tracing which methods call which. Three modes:

*Tree*
- Horizontal caller → callee tree rooted at a selected method, expanding left to right
- Left panel lists every root method (one nobody else calls) — click a name to re-root the tree there
- Single-click a node to expand or collapse its subtree
- Double-click a node to zoom in and centre the view on it
- Hover a node for a tooltip showing complexity, file:line, and its Calls / Called-by relationships
- Nodes colour-coded by cyclomatic complexity (same scale as Grid View)
- Minimap in the top-right corner shows the full tree at a glance — click anywhere on it to jump there
- Mouse wheel to zoom, drag to pan; **Fit** button zooms to fit the entire tree in view

*Force*
- Spring-repulsion simulation of the entire call graph, not limited to a single root
- Drag any node to reposition it
- Click a node to highlight its immediate neighbourhood (callers and callees) and dim everything else
- Hover a node for the same tooltip as Tree mode (complexity, file:line, Calls / Called-by)
- Node size reflects call count — methods called from more places appear larger
- Mouse wheel to zoom; **Fit** button re-fits all nodes to the current view

*Outline*
- Indented, expandable text tree (like a file explorer), rooted at each method nobody calls
- Click the +/− box, or double-click a row, to expand or collapse its callees
- Children are loaded on demand as you expand each branch, so even very large call graphs open instantly
- Rows colour-coded by cyclomatic complexity, with the cx score shown inline
- A call that loops back into an ancestor is tagged `[cycle]` instead of expanding forever
- **Expand All** opens every branch at once, up to the node cap set in **Expand cap** (default 4,000) — on a larger graph it stops early with a notice rather than freezing the window
- **Collapse All** folds the outline back down to root methods only
- Zoom, pan, and Fit don't apply in this mode, since it's a plain scrollable list rather than a canvas

**Toolbar** *(all Call Hierarchy modes)*
- Search box jumps to any method by name
- Min-cx filter narrows the graph to methods at or above a complexity threshold
- **Export** saves the current graph to JSON


### Filtering & Search
- Filter displayed entries by any combination of entry kinds
- Regex search by name (with case-sensitive option)
- Minimum complexity filter — show only methods at or above a threshold

### Export
| Format | Contents |
|--------|----------|
| JSON | Full dictionary with all fields and metrics |
| CSV | Filtered entries with all metric columns |
| HTML | Self-contained interactive page with live name filter |
| TXT | Full summary report as plain text |

### Scan Comparison
- **Save Scan (Baseline)** — saves current scan as a JSON snapshot
- **Load & Compare** — loads a saved baseline and diffs it against the current scan, showing added and removed entries

### Display Customization
- Font, text color, and background color configurable independently for Tree View, Grid View, and Summary
- Settings auto-saved to `%APPDATA%\DataDictionaryGenerator\settings.json`
- **Reset to Defaults** restores all display settings in one click

---

## Code Quality Metrics

Every method and constructor body is analyzed for:

| Metric | Description |
|--------|-------------|
| **Cyclomatic Complexity** | Decision point count + 1. ≤5 Simple, ≤10 Moderate, ≤20 Complex, >20 Very Complex |
| **Nesting Depth** | Maximum brace depth inside the body |
| **Line Count** | Total / code / comment / blank / mixed lines |
| **Comment Ratio** | Percentage of lines containing comments |
| **Halstead Volume** | Program size based on operator and operand counts |
| **Halstead Difficulty** | How hard the code is to write or understand |
| **Halstead Effort** | Volume × Difficulty — predicts comprehension time |
| **Maintainability Index** | 0–100 composite score. ≥85 Highly Maintainable, ≥65 Maintainable, ≥40 Difficult, <40 Hard to Maintain |
| **Technical Debt** | `(100 - MI) / 100 × code_lines × 0.23` hours per method |

---

## Requirements

- Windows 7 or later
- .NET 9 (net9.0-windows)
- Visual Studio 2022 or the .NET 9 SDK to build

---

## Building

```
git clone <repo>
cd DataDictionaryGenerator
dotnet build
dotnet run
```

Or open `Data_Dictionary_Generator.sln` in Visual Studio 2022 and press **F5**.

---

## Project Structure

```
Data_Dictionary_Generator/
├── Data_Dictionary.cs       # Scanning engine, entry model, query & export methods
├── Code_Metrics.cs          # Line/complexity/Halstead/maintainability calculators
├── Call_Graph_Builder.cs    # Static call-graph extraction (caller → callee edges)
├── Call_Hierarchy_Form.cs   # Tree / Force / Outline call-graph viewer
├── MainForm.cs              # Main UI — views, filters, menus, export handlers
├── MainForm.Designer.cs     # Auto-generated control layout
├── MainForm.resx            # Embedded resources
├── Program.cs               # Entry point
└── Data_Dictionary_Generator.csproj
```

### Key Classes

**`Data_Dictionary`** *(Data_Dictionary.cs)*
Core scanning engine. Calls `Parse_CSharp()` or `Parse_C_Cpp()` per file,
builds four lookup indexes (by file, kind, name, namespace), and exposes
query methods (`Get_Classes()`, `Search()`, `Get_By_Namespace_Pattern()`, etc.)
and export methods (`To_Json()`, `Save_To_Json()`, `Generate_Summary()`).

**`Data_Dictionary_Entry`** *(Data_Dictionary.cs)*
Represents a single discovered symbol. Holds identity fields (Name, Kind,
Language, Namespace, File_Path, Line_Number), type information (Data_Type,
Value, Access_Modifier, Modifiers, Parameters), and all metric fields
(Line_Count, Code_Lines, Comment_Lines, Cyclomatic_Complexity, Nesting_Depth,
Maintainability_Index, Halstead_Volume, Halstead_Difficulty, etc.).

**`Code_Metrics`** *(Code_Metrics.cs)*
Static utility class. Contains `Count_Lines()`, `Get_Cyclomatic_Complexity()`,
`Get_Nesting_Depth()`, `Get_Halstead()`, `Get_Maintainability_Index()`, and
rating helpers (`Rate_Complexity()`, `Rate_Maintainability()`, etc.).

**`Call_Graph_Builder`** *(Call_Graph_Builder.cs)*
Builds the static call graph from a completed scan by reading each method's
source body and matching calls against every other known method name. Produces
a `Call_Graph` of `Call_Node`s and `Call_Edge`s (caller → callee), consumed by
`Call_Hierarchy_Form`.

**`Call_Hierarchy_Form`** *(Call_Hierarchy_Form.cs)*
Renders the call graph as a GDI+ Tree/Force canvas or a `TreeView`-based
Outline. Handles layout, zoom/pan, hit-testing, search, complexity filtering,
lazy on-demand expansion (Outline), and JSON export.

**`Display_Settings_Class`** *(MainForm.cs)*
JSON-serializable settings bag covering font/color preferences for all three
views plus last directory and auto-save flag.

---

## Settings File

Location: `%APPDATA%\DataDictionaryGenerator\settings.json`

Written automatically on exit (if Auto-save is enabled) or manually via
**Options → Save Settings**. Loaded on startup and applied to all views.

---

## Opening Files

Double-clicking any entry in the Tree View or Grid View opens the source file
at the correct line number. The tool first attempts to launch **VS Code** with
`code --goto file:line`. If VS Code is not on the PATH, it falls back to the
system default application for the file type.

---

## License

Open Source

---

## Author

Mike Wheeler
