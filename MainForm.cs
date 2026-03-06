// =============================================================================
// FILE:        MainForm.cs
// PROJECT:     Data Dictionary Generator
// NAMESPACE:   Data_Dictionary_Generator
// =============================================================================
//
// DESCRIPTION:
//   Main application form and primary controller for the Data Dictionary
//   Generator tool. This file contains all UI event handlers, filter logic,
//   view update routines, import/export functionality, scan comparison logic,
//   and display settings management.
//
//   The application scans C#, C, and C++ source code directories and produces
//   a structured "data dictionary" cataloguing every significant code element
//   found — classes, structs, interfaces, enums, methods, properties, fields,
//   constants, delegates, events, typedefs, and preprocessor #define macros.
//   Results are presented in a tree view, a sortable grid view, and a plain-
//   text summary panel. Cyclomatic complexity, line count, and nesting depth
//   metrics are computed for methods and displayed with colour-coded severity.
//
// -----------------------------------------------------------------------------
// ARCHITECTURE / RESPONSIBILITIES:
//
//   MainForm owns:
//     · _Dictionary          — the live Data_Dictionary model (entries + meta)
//     · _Filtered_Entries    — the subset of entries currently visible
//     · _Settings            — persisted display preferences (fonts, colours,
//                              last directory, auto-save flag)
//
//   Key logical sections (marked by region-style comment banners):
//     1. Form Lifecycle          — Load, FormClosing
//     2. Settings Save/Load      — JSON persistence via AppData
//     3. Menu Item Handlers      — File, View, Options menus
//     4. Button Handlers         — Browse, Scan, Search, Clear, Select/Clear Kinds
//     5. Filter Event Handlers   — Kind checklist, complexity checkbox/spinner
//     6. Tree View Events        — Double-click to open file at line
//     7. Grid View Events        — Double-click, tooltip, cell formatting
//     8. Context Menu Handlers   — Copy name, copy path, open file
//     9. Key Event Handlers      — Enter key in search box
//    10. Helper Methods          — Pattern building, filter application,
//                                  view refresh, file opening, path utilities
//    11. Export Methods          — CSV, HTML, JSON, plain-text summary
//    12. Scan Comparison         — Diff two saved JSON scans
//    13. Tree View Icon Methods  — Dynamic colour-coded icon generation
//
// -----------------------------------------------------------------------------
// KEY CLASSES DEFINED IN THIS FILE:
//
//   MainForm
//     The single WinForms Form that constitutes the application window.
//     Partial class — the designer-generated counterpart is in MainForm.Designer.cs.
//
//   Display_Settings_Class
//     Plain serialisable POCO holding all user-configurable display preferences:
//       - Font family, size, bold, italic for Tree View / Grid View / Summary panel
//       - Foreground and background colours (stored as ARGB int)
//       - Last scanned directory path
//       - Auto-save-on-exit flag
//     Serialised to / deserialised from JSON at:
//       %APPDATA%\DataDictionaryGenerator\settings.json
//
//   Comparison_Result  (private nested class)
//     Transient result of comparing the current scan against a saved baseline:
//       - Added   : entries present in current scan but absent from baseline
//       - Removed : entries present in baseline but absent from current scan
//       - Modified: entries present in both but with changed properties
//       - Baseline metadata (directory, scan timestamp)
//
// -----------------------------------------------------------------------------
// NOTABLE METHODS:
//
//   MainForm_Load
//     Initialises the kind-filter checklist from the Entry_Kind enum, wires up
//     the colour-legend paint handler, restores saved settings, and prepares
//     the DataGridView tooltip and tree view icon list.
//
//   Button_Scan_Click
//     Validates the selected root directory and include/exclude patterns, then
//     delegates to Data_Dictionary.Scan_Directory() with a progress callback
//     that updates the status bar and progress indicator. On completion calls
//     Apply_Filters() and Update_All_Views().
//
//   Apply_Filters
//     Combines the kind-checklist filter, optional regex / substring search
//     (with case-sensitivity toggle), and optional minimum cyclomatic-complexity
//     threshold to produce _Filtered_Entries from _Dictionary.Entries.
//
//   Update_All_Views
//     Orchestrates a full UI refresh: Update_Tree_View → Update_Grid_View →
//     Update_Summary.
//
//   Update_Tree_View
//     Rebuilds the TreeView hierarchy:  File → Namespace → Kind → Entry.
//     Members of enums and structs are added as child nodes under their parent.
//     Each node is tagged with either a Data_Dictionary_Entry (leaf) or a
//     file-path string (file root node), enabling double-click navigation.
//
//   Update_Grid_View
//     Populates a DataTable and binds it as the DataGridView's DataSource.
//     Columns: Kind, Name (or full signature for methods), Type, Value, Access,
//     Namespace, File (relative), Line, Complexity, Lines, Nesting.
//     Hooks Data_Grid_View_Complexity_Cell_Formatting for colour coding.
//
//   Data_Grid_View_Complexity_Cell_Formatting
//     Applies background colours to the Complexity column cells:
//       ≤ 5   → green   (simple / low risk)
//       ≤ 10  → yellow  (moderate)
//       ≤ 20  → orange  (complex / high risk)
//       > 20  → red     (very high risk / refactor candidate)
//
//   Export_To_Html
//     Generates a self-contained, single-file HTML report with inline CSS and
//     JavaScript. Includes a live filter input box, colour-coded complexity
//     cells, entry-kind colour classes, and a scan metadata header.
//
//   Export_To_Csv
//     Writes a UTF-8 CSV with columns: Kind, Name, Type, Value, Access,
//     Modifiers, Namespace, File, Line, Complexity, Lines, Nesting.
//     Fields containing commas, quotes, or newlines are properly quoted and
//     internal double-quotes are escaped per RFC 4180.
//
//   Compare_With_Saved_Scan / Show_Comparison_Results
//     Loads a previously saved JSON baseline, builds lookup dictionaries keyed
//     by "{Namespace}.{Name}.{Kind}", then computes Added / Removed sets.
//     Results are displayed in a modal Consolas-font TextBox form.
//
//   Open_File_At_Line
//     Attempts to open the source file in VS Code using the --goto flag
//     ("code --goto \"<path>:<line>\""). Falls back to the OS default
//     application if VS Code is not available on the PATH.
//
//   Initialize_Tree_View_Icons / Get_Complexity_Color / Get_Color_For_Entry_Kind
//     Programmatically generates 16×16 colour-coded bitmap icons for the
//     TreeView ImageList, one per Entry_Kind value plus File and Namespace.
//     The same colour palette is reused for the legend panel and grid cells.
//
//   Save_Settings / LoadSettings / ApplySettings
//     Round-trip JSON serialisation of Display_Settings_Class.
//     ApplySettings reconstructs Font objects from stored family/size/style
//     scalars and restores Color values from stored ARGB integers.
//
// -----------------------------------------------------------------------------
// DEPENDENCIES:
//
//   Internal types (defined elsewhere in this project):
//     · Data_Dictionary          — model: entry list, scan method, JSON I/O
//     · Data_Dictionary_Entry    — single catalogued code element
//     · Entry_Kind               — enum of all recognised element categories
//     · Code_Metrics             — static helper: Rate_Complexity(int) → string
//
//   Framework / BCL:
//     · System.Data              — DataTable / DataColumn for grid binding
//     · System.Diagnostics       — Process / ProcessStartInfo (open-in-editor)
//     · System.Text              — StringBuilder
//     · System.Text.Json         — JsonSerializer, JsonElement
//     · System.Text.RegularExpressions — Regex (search filter)
//     · System.Web               — HttpUtility.HtmlEncode (HTML export)
//     · System.Windows.Forms     — entire WinForms UI surface
//
// -----------------------------------------------------------------------------
// SETTINGS PERSISTENCE:
//
//   Path  : %APPDATA%\DataDictionaryGenerator\settings.json
//   Format: Indented JSON (System.Text.Json, WriteIndented = true)
//   Trigger: Saved automatically on exit when Auto_Save_On_Exit = true,
//            or manually via Options → Save Settings.
//   Fallback: If the file is absent or corrupt, default values from the
//             Display_Settings_Class constructor are used silently.
//
// -----------------------------------------------------------------------------
// COMPLEXITY COLOUR SCALE (McCabe Cyclomatic Complexity):
//
//   Score   Class / Colour    Meaning
//   ------  ----------------  -------------------------------------------------
//   0       (none)            Not a method, or metric not calculated
//   1–5     Green  #C6EFCE    Simple logic, low risk
//   6–10    Yellow #FFEB9C    Moderate complexity, review recommended
//   11–20   Orange #FFC784    High complexity, refactoring advisable
//   > 20    Red    #FF9999    Very high risk, difficult to test / maintain
//
// -----------------------------------------------------------------------------
// AUTHOR:      [Your Name / Team]
// CREATED:     [Creation Date]
// MODIFIED:    [Last Modified Date]
// VERSION:     1.0.0
// LICENSE:     [Your License]
// =============================================================================


using System.Data;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Data_Dictionary_Generator
{
    public partial class MainForm : Form
    {
        private Data_Dictionary _Dictionary = new Data_Dictionary ( );
        private List<Data_Dictionary_Entry> _Filtered_Entries = new List<Data_Dictionary_Entry> ( );
        private string _Current_Search_Pattern = string.Empty;
        private bool _Is_Updating_Kind_Filter = false;
        private Display_Settings_Class _Settings = new Display_Settings_Class ( );
        private static readonly string _Settings_File_Path = Path.Combine (
            Environment.GetFolderPath ( Environment.SpecialFolder.ApplicationData ),
            "DataDictionaryGenerator",
            "settings.json" );

        public MainForm ( )
        {
            InitializeComponent ( );
        }

        private void MainForm_Load ( object? Sender, EventArgs Args )
        {
            this.Text = "Data Dictionary Generator";

            // Initialize kind filter checkboxes with all Entry_Kind values
            _Is_Updating_Kind_Filter = true;
            clbKindFilter.Items.Clear ( );

            foreach ( Entry_Kind Kind in Enum.GetValues ( typeof ( Entry_Kind ) ) )
            {
                clbKindFilter.Items.Add ( Kind, true );
            }
            _Is_Updating_Kind_Filter = false;

            // Set up the color legend panel
            panelColorLegend.Paint += Panel_Color_Legend_Paint;

            // Load saved settings
            LoadSettings ( );

            // Update auto-save checkbox from loaded settings
            autoSaveOnExitToolStripMenuItem.Checked = _Settings.Auto_Save_On_Exit;

            // Set directory from settings or current working directory
            if ( !string.IsNullOrEmpty ( _Settings.Last_Directory ) && Directory.Exists ( _Settings.Last_Directory ) )
                txtRootDirectory.Text = _Settings.Last_Directory;
            else
                txtRootDirectory.Text = Environment.CurrentDirectory;

            Update_Status ( "Ready. Select a directory to scan." );

            // Enable tooltips on the grid for showing full method signatures
            Data_Grid_View_Results.ShowCellToolTips = true;
            Data_Grid_View_Results.CellToolTipTextNeeded += Data_Grid_View_Results_Cell_Tool_Tip_Text_Needed;

            // Initialize tree view icons
            Initialize_Tree_View_Icons ( );

      Numeric_Min_Complexity.Enabled = false;  // disabled until checkbox ticked


    }

    private void Check_Complexity_Filter_Changed ( object? Sender, EventArgs E )
    {
      Numeric_Min_Complexity.Enabled = Check_Complexity_Filter.Checked;
      Apply_Filters ( );
      Update_All_Views ( );
    }

    private void Numeric_Min_Complexity_Changed ( object? Sender, EventArgs E )
    {
      if ( Check_Complexity_Filter.Checked )
      {
        Apply_Filters ( );
        Update_All_Views ( );
      }
    }
    private void Data_Grid_View_Complexity_Cell_Formatting ( object? Sender, DataGridViewCellFormattingEventArgs E )
    {
      if ( E.RowIndex < 0 || Sender is not DataGridView Grid )
        return;

      if ( Grid.Columns [ E.ColumnIndex ].Name != "Complexity" )
        return;

      if ( E.Value == null || E.Value == DBNull.Value )
        return;

      var Score = (int) E.Value;
      var Back = Get_Complexity_Color ( Score );

      if ( Back != Color.Empty )
      {
        E.CellStyle.BackColor = Back;
        E.CellStyle.ForeColor = Color.Black;
      }
    }

    private void MainForm_FormClosing ( object? Sender, FormClosingEventArgs E )
        {
            // Save settings on exit if auto-save is enabled
            if ( _Settings.Auto_Save_On_Exit )
            {
                _Settings.Last_Directory = txtRootDirectory.Text;
                Save_Settings ( );
            }
        }

        // =====================================================================
        // Settings Save/Load
        // =====================================================================

        private void Save_Settings ( )
        {
            try
            {
                // Capture current settings from controls
                _Settings.Tree_View_Font_Family = treeViewResults.Font.FontFamily.Name;
                _Settings.Tree_View_Font_Size = treeViewResults.Font.Size;
                _Settings.Tree_View_Font_Bold = treeViewResults.Font.Bold;
                _Settings.Tree_View_Font_Italic = treeViewResults.Font.Italic;
                _Settings.Tree_View_Fore_Color = treeViewResults.ForeColor.ToArgb ( );
                _Settings.Tree_View_Back_Color = treeViewResults.BackColor.ToArgb ( );

                var Grid_Font = Data_Grid_View_Results.DefaultCellStyle.Font ?? Data_Grid_View_Results.Font;
                _Settings.Grid_View_Font_Family = Grid_Font.FontFamily.Name;
                _Settings.Grid_View_Font_Size = Grid_Font.Size;
                _Settings.Grid_View_Font_Bold = Grid_Font.Bold;
                _Settings.Grid_View_Font_Italic = Grid_Font.Italic;
                _Settings.Grid_View_Fore_Color = Data_Grid_View_Results.DefaultCellStyle.ForeColor.ToArgb ( );
                _Settings.Grid_View_Back_Color = Data_Grid_View_Results.DefaultCellStyle.BackColor.ToArgb ( );

                _Settings.Summary_Font_Family = txtSummary.Font.FontFamily.Name;
                _Settings.Summary_Font_Size = txtSummary.Font.Size;
                _Settings.Summary_Font_Bold = txtSummary.Font.Bold;
                _Settings.Summary_Font_Italic = txtSummary.Font.Italic;
                _Settings.Summary_Fore_Color = txtSummary.ForeColor.ToArgb ( );
                _Settings.Summary_Back_Color = txtSummary.BackColor.ToArgb ( );

                _Settings.Last_Directory = txtRootDirectory.Text;

                // Ensure directory exists
                var Dir = Path.GetDirectoryName ( _Settings_File_Path );
                if ( !string.IsNullOrEmpty ( Dir ) && !Directory.Exists ( Dir ) )
                    Directory.CreateDirectory ( Dir );

                // Serialize and save
                var Options = new JsonSerializerOptions { WriteIndented = true };
                var Json = JsonSerializer.Serialize ( _Settings, Options );
                File.WriteAllText ( _Settings_File_Path, Json );
            }
            catch ( Exception Ex )
            {
                System.Diagnostics.Debug.WriteLine ( $"Error saving settings: {Ex.Message}" );
            }
        }

        private void LoadSettings ( )
        {
            try
            {
                if ( !File.Exists ( _Settings_File_Path ) )
                    return;

                var Json = File.ReadAllText ( _Settings_File_Path );
                var Loaded = JsonSerializer.Deserialize<Display_Settings_Class> ( Json );
                if ( Loaded == null )
                    return;

                _Settings = Loaded;
                // Apply settings to controls
                ApplySettings ( );
            }
            catch ( Exception Ex )
            {
                System.Diagnostics.Debug.WriteLine ( $"Error loading settings: {Ex.Message}" );
            }
        }

        private void ApplySettings ( )
        {
            try
            {
                // Tree View
                var Tree_Style = FontStyle.Regular;

                if ( _Settings.Tree_View_Font_Bold )
                {
                    Tree_Style |= FontStyle.Bold;
                }

                if ( _Settings.Tree_View_Font_Italic )
                {
                    Tree_Style |= FontStyle.Italic;
                }

                treeViewResults.Font = new Font ( _Settings.Tree_View_Font_Family, _Settings.Tree_View_Font_Size, Tree_Style );
                treeViewResults.ForeColor = Color.FromArgb ( _Settings.Tree_View_Fore_Color );
                treeViewResults.BackColor = Color.FromArgb ( _Settings.Tree_View_Back_Color );
                // Grid View
                var Grid_Style = FontStyle.Regular;

                if ( _Settings.Grid_View_Font_Bold )
                {
                    Grid_Style |= FontStyle.Bold;
                }

                if ( _Settings.Grid_View_Font_Italic )
                {
                    Grid_Style |= FontStyle.Italic;
                }

                var Grid_Font = new Font ( _Settings.Grid_View_Font_Family, _Settings.Grid_View_Font_Size, Grid_Style );
                Data_Grid_View_Results.DefaultCellStyle.Font = Grid_Font;
                Data_Grid_View_Results.ColumnHeadersDefaultCellStyle.Font = Grid_Font;
                Data_Grid_View_Results.DefaultCellStyle.ForeColor = Color.FromArgb ( _Settings.Grid_View_Fore_Color );
                Data_Grid_View_Results.DefaultCellStyle.BackColor = Color.FromArgb ( _Settings.Grid_View_Back_Color );
                Data_Grid_View_Results.BackgroundColor = Color.FromArgb ( _Settings.Grid_View_Back_Color );
                // Summary
                var Summary_Style = FontStyle.Regular;

                if ( _Settings.Summary_Font_Bold )
                {
                    Summary_Style |= FontStyle.Bold;
                }

                if ( _Settings.Summary_Font_Italic )
                {
                    Summary_Style |= FontStyle.Italic;
                }


                txtSummary.Font = new Font ( _Settings.Summary_Font_Family, _Settings.Summary_Font_Size, Summary_Style );
                txtSummary.ForeColor = Color.FromArgb ( _Settings.Summary_Fore_Color );
                txtSummary.BackColor = Color.FromArgb ( _Settings.Summary_Back_Color );
            }
            catch ( Exception Ex )
            {
                System.Diagnostics.Debug.WriteLine ( $"Error applying settings: {Ex.Message}" );
            }
        }

        // =====================================================================
        // Menu Item Handlers
        // =====================================================================

        private void Open_Directory_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            Button_Browse_Click ( Sender, E );
        }

        private void Export_Json_Tool_Strip_Menu_Itm_Click ( object Sender, EventArgs E )
        {
            if ( _Dictionary.Entries.Count == 0 )
            {
                MessageBox.Show ( "No data to export. Please scan a directory first.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information );
                return;
            }

            saveFileDialog1.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            saveFileDialog1.DefaultExt = "json";
            saveFileDialog1.FileName = "data_dictionary.json";

            if ( saveFileDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                try
                {
                    _Dictionary.Save_To_Json ( saveFileDialog1.FileName );

                    Update_Status ( $"Exported to {saveFileDialog1.FileName}" );

                    MessageBox.Show ( $"Data dictionary exported successfully to:\n{saveFileDialog1.FileName}",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information );
                }
                catch ( Exception Ex )
                {
                    MessageBox.Show ( $"Error exporting file:\n{Ex.Message}",
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                }
            }
        }

        private void Export_Summary_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            if ( _Dictionary.Entries.Count == 0 )
            {
                MessageBox.Show ( "No data to export. Please scan a directory first.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information );
                return;
            }

            saveFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.FileName = "data_dictionary_summary.txt";

            if ( saveFileDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                try
                {
                    File.WriteAllText ( saveFileDialog1.FileName, _Dictionary.Generate_Summary ( ) );

                    Update_Status ( $"Summary exported to {saveFileDialog1.FileName}" );

                    MessageBox.Show ( $"Summary exported successfully to:\n{saveFileDialog1.FileName}",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information );
                }
                catch ( Exception Ex )
                {
                    MessageBox.Show ( $"Error exporting file:\n{Ex.Message}",
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                }
            }
        }

        private void Export_Csv_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            if ( _Dictionary.Entries.Count == 0 )
            {
                MessageBox.Show ( "No data to export. Please scan a directory first.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information );
                return;
            }

            saveFileDialog1.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            saveFileDialog1.DefaultExt = "csv";
            saveFileDialog1.FileName = "data_dictionary.csv";

            if ( saveFileDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                try
                {
                    Export_To_Csv ( saveFileDialog1.FileName );
                    Update_Status ( $"Exported to {saveFileDialog1.FileName}" );
                    MessageBox.Show ( $"Data dictionary exported successfully to:\n{saveFileDialog1.FileName}",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information );
                }
                catch ( Exception Ex )
                {
                    MessageBox.Show ( $"Error exporting file:\n{Ex.Message}",
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                }
            }
        }

        private void Export_Html_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            if ( _Dictionary.Entries.Count == 0 )
            {
                MessageBox.Show ( "No data to export. Please scan a directory first.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information );
                return;
            }

            saveFileDialog1.Filter = "HTML files (*.html)|*.html|All files (*.*)|*.*";
            saveFileDialog1.DefaultExt = "html";
            saveFileDialog1.FileName = "data_dictionary.html";

            if ( saveFileDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                try
                {
                    Export_To_Html ( saveFileDialog1.FileName );
                    Update_Status ( $"Exported to {saveFileDialog1.FileName}" );
                    MessageBox.Show ( $"Data dictionary exported successfully to:\n{saveFileDialog1.FileName}",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information );
                }
                catch ( Exception Ex )
                {
                    MessageBox.Show ( $"Error exporting file:\n{Ex.Message}",
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                }
            }
        }

        private void Save_Scan_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            if ( _Dictionary.Entries.Count == 0 )
            {
                MessageBox.Show ( "No data to save. Please scan a directory first.",
                    "Save Scan", MessageBoxButtons.OK, MessageBoxIcon.Information );
                return;
            }

            saveFileDialog1.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            saveFileDialog1.DefaultExt = "json";
            saveFileDialog1.FileName = "scan_baseline.json";

            if ( saveFileDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                try
                {
                    _Dictionary.Save_To_Json ( saveFileDialog1.FileName );
                    Update_Status ( $"Scan saved to {saveFileDialog1.FileName}" );
                    MessageBox.Show ( $"Scan saved successfully to:\n{saveFileDialog1.FileName}\n\nYou can use this file later to compare against a new scan.",
                        "Save Complete", MessageBoxButtons.OK, MessageBoxIcon.Information );
                }
                catch ( Exception Ex )
                {
                    MessageBox.Show ( $"Error saving scan:\n{Ex.Message}",
                        "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                }
            }
        }

        private void Load_And_Compare_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            if ( _Dictionary.Entries.Count == 0 )
            {
                MessageBox.Show ( "No current scan to compare. Please scan a directory first.",
                    "Compare", MessageBoxButtons.OK, MessageBoxIcon.Information );
                return;
            }

            if ( openFileDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                try
                {
                    var Comparison_Result = Compare_With_Saved_Scan ( openFileDialog1.FileName );
                    Show_Comparison_Results ( Comparison_Result );
                }
                catch ( Exception Ex )
                {
                    MessageBox.Show ( $"Error loading scan for comparison:\n{Ex.Message}",
                        "Compare Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                }
            }
        }

        private void Exit_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            Close ( );
        }

        private void Expand_All_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            treeViewResults.BeginUpdate ( );
            treeViewResults.ExpandAll ( );
            treeViewResults.EndUpdate ( );

            if ( treeViewResults.Nodes.Count > 0 )
            {
                treeViewResults.Nodes [ 0 ].EnsureVisible ( );
            }
        }

        private void Collapse_All_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            treeViewResults.BeginUpdate ( );
            treeViewResults.CollapseAll ( );
            treeViewResults.EndUpdate ( );
        }

        private void About_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            var About_Text = new StringBuilder ( );
            About_Text.AppendLine ( "DATA DICTIONARY GENERATOR" );
            About_Text.AppendLine ( "Version 1.0.0" );
            About_Text.AppendLine ( );
            About_Text.AppendLine ( "A source code analysis tool that scans C#, C, and C++" );
            About_Text.AppendLine ( "projects to generate comprehensive data dictionaries." );
            About_Text.AppendLine ( );
            About_Text.AppendLine ( "SUPPORTED ELEMENTS:" );
            About_Text.AppendLine ( "  C#:     Classes, Structs, Interfaces, Enums, Constants," );
            About_Text.AppendLine ( "          Fields, Properties, Methods, Constructors," );
            About_Text.AppendLine ( "          Events, Delegates" );
            About_Text.AppendLine ( "  C/C++:  Structs, Enums, Typedefs, #define macros," );
            About_Text.AppendLine ( "          Constants, Functions" );
            About_Text.AppendLine ( );
            About_Text.AppendLine ( "FEATURES:" );
            About_Text.AppendLine ( "  - Tree view grouped by file/namespace/kind" );
            About_Text.AppendLine ( "  - Sortable grid view with all entry details" );
            About_Text.AppendLine ( "  - Filter by entry type (class, method, etc.)" );
            About_Text.AppendLine ( "  - Regex search by name" );
            About_Text.AppendLine ( "  - Export to JSON or text summary" );
            About_Text.AppendLine ( "  - Double-click to open source file at line" );
            About_Text.AppendLine ( );
            About_Text.AppendLine ( "USAGE:" );
            About_Text.AppendLine ( "  1. Select a root directory containing source files" );
            About_Text.AppendLine ( "  2. Choose file types to scan (C#, C/C++, headers)" );
            About_Text.AppendLine ( "  3. Click 'Scan Directory' to analyze the codebase" );
            About_Text.AppendLine ( "  4. Use filters and search to find specific elements" );
            About_Text.AppendLine ( "  5. Export results as JSON or summary text" );

            MessageBox.Show (
                About_Text.ToString ( ),
                "About Data Dictionary Generator",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information );
        }

        // =====================================================================
        // Options Menu Handlers
        // =====================================================================

        private void Tree_View_Font_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            fontDialog1.Font = treeViewResults.Font;

            if ( fontDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                treeViewResults.Font = fontDialog1.Font;
                Update_Status ( $"Tree View font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt" );
            }
        }

        private void Tree_View_Fore_Color_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            colorDialog1.Color = treeViewResults.ForeColor;
            if ( colorDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                treeViewResults.ForeColor = colorDialog1.Color;
                Update_Status ( "Tree View text color changed" );
            }
        }

        private void Tree_View_Back_Color_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            colorDialog1.Color = treeViewResults.BackColor;
            if ( colorDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                treeViewResults.BackColor = colorDialog1.Color;
                Update_Status ( "Tree View background color changed" );
            }
        }

        private void Grid_View_Font_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            fontDialog1.Font = Data_Grid_View_Results.DefaultCellStyle.Font ?? Data_Grid_View_Results.Font;
            if ( fontDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                Data_Grid_View_Results.DefaultCellStyle.Font = fontDialog1.Font;
                Data_Grid_View_Results.ColumnHeadersDefaultCellStyle.Font = fontDialog1.Font;
                Update_Status ( $"Grid View font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt" );
            }
        }

        private void Grid_View_Fore_Color_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            colorDialog1.Color = Data_Grid_View_Results.DefaultCellStyle.ForeColor;
            if ( colorDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                Data_Grid_View_Results.DefaultCellStyle.ForeColor = colorDialog1.Color;
                Update_Status ( "Grid View text color changed" );
            }
        }

        private void Grid_View_Back_Color_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            colorDialog1.Color = Data_Grid_View_Results.DefaultCellStyle.BackColor;
            if ( colorDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                Data_Grid_View_Results.DefaultCellStyle.BackColor = colorDialog1.Color;
                Data_Grid_View_Results.BackgroundColor = colorDialog1.Color;
                Update_Status ( "Grid View background color changed" );
            }
        }

        private void Summary_Font_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            fontDialog1.Font = txtSummary.Font;
            if ( fontDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                txtSummary.Font = fontDialog1.Font;
                Update_Status ( $"Summary font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt" );
            }
        }

        private void Summary_ForeColor_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            colorDialog1.Color = txtSummary.ForeColor;
            if ( colorDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                txtSummary.ForeColor = colorDialog1.Color;
                Update_Status ( "Summary text color changed" );
            }
        }

        private void Summary_Back_Color_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            colorDialog1.Color = txtSummary.BackColor;
            if ( colorDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                txtSummary.BackColor = colorDialog1.Color;
                Update_Status ( "Summary background color changed" );
            }
        }

        private void Reset_To_Defaults_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            // Reset Tree View
            treeViewResults.Font = new Font ( "Consolas", 9F, FontStyle.Regular );
            treeViewResults.ForeColor = SystemColors.WindowText;
            treeViewResults.BackColor = SystemColors.Window;

            // Reset Grid View
            Data_Grid_View_Results.DefaultCellStyle.Font = new Font ( "Microsoft Sans Serif", 8.25F );
            Data_Grid_View_Results.ColumnHeadersDefaultCellStyle.Font = new Font ( "Microsoft Sans Serif", 8.25F );
            Data_Grid_View_Results.DefaultCellStyle.ForeColor = SystemColors.ControlText;
            Data_Grid_View_Results.DefaultCellStyle.BackColor = SystemColors.Window;
            Data_Grid_View_Results.BackgroundColor = SystemColors.Window;
            // Reset Summary
            txtSummary.Font = new Font ( "Consolas", 10F, FontStyle.Regular );
            txtSummary.ForeColor = SystemColors.WindowText;
            txtSummary.BackColor = SystemColors.Window;

            // Reset settings object to defaults
            _Settings = new Display_Settings_Class ( );

            Update_Status ( "All display settings reset to defaults" );
        }

        private void Save_Settings_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            _Settings.Last_Directory = txtRootDirectory.Text;
            Save_Settings ( );
            Update_Status ( $"Settings saved to {_Settings_File_Path}" );
        }

        private void Auto_Save_On_Exit_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            _Settings.Auto_Save_On_Exit = autoSaveOnExitToolStripMenuItem.Checked;
            Update_Status ( _Settings.Auto_Save_On_Exit ? "Auto-save on exit enabled" : "Auto-save on exit disabled" );
        }

        // =====================================================================
        // Button Handlers
        // =====================================================================

        public void Button_Browse_Click ( object Sender, EventArgs E )
        {
            if ( !string.IsNullOrEmpty ( txtRootDirectory.Text ) && Directory.Exists ( txtRootDirectory.Text ) )
            {
                folderBrowserDialog1.InitialDirectory = txtRootDirectory.Text;
            }

            if ( folderBrowserDialog1.ShowDialog ( ) == DialogResult.OK )
            {
                txtRootDirectory.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void Button_Scan_Click ( object? Sender, EventArgs Args )
        {
            var Root_Dir = txtRootDirectory.Text.Trim ( );

            if ( string.IsNullOrEmpty ( Root_Dir ) )
            {
                MessageBox.Show ( "Please select a root directory to scan.",
                    "Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                return;
            }

            if ( !Directory.Exists ( Root_Dir ) )
            {
                MessageBox.Show ( $"Directory does not exist:\n{Root_Dir}",
                    "Scan", MessageBoxButtons.OK, MessageBoxIcon.Error );
                return;
            }

            // Build include patterns from checkboxes
            var Include_Patterns = Build_Include_Patterns ( );

            if ( Include_Patterns.Length == 0 )
            {
                MessageBox.Show ( "Please select at least one file type to scan.",
                    "Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                return;
            }

            // Get exclude patterns from text box
            var Exclude_Patterns = txtExcludePatterns.Text
                .Split ( new [ ] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries )
                .Select ( p => p.Trim ( ) )
                .Where ( p => !string.IsNullOrEmpty ( p ) )
                .ToArray ( );

            // Update UI for scanning
            Button_Scan.Enabled = false;
            toolStripProgressBar1.Visible = true;
            toolStripProgressBar1.Style = ProgressBarStyle.Continuous;
            toolStripProgressBar1.Minimum = 0;
            toolStripProgressBar1.Maximum = 100;
            toolStripProgressBar1.Value = 0;
            Update_Status ( "Scanning..." );
            Application.DoEvents ( );

            try
            {
                _Dictionary.Scan_Directory ( Root_Dir, Include_Patterns, Exclude_Patterns, ( Current, Total ) =>
                {
                    if ( Total > 0 )
                    {
                        int Percent = (int) ( ( Current * 100 ) / Total );
                        toolStripProgressBar1.Value = Math.Min ( Percent, 100 );
                        Update_Status ( $"Scanning... ({Current}/{Total} files)" );
                        Application.DoEvents ( );
                    }
                } );
                _Current_Search_Pattern = string.Empty;
                txtSearch.Text = string.Empty;

                Apply_Filters ( );
                Update_All_Views ( );

                Update_Status ( $"Scan complete. Found {_Dictionary.Entries.Count} entries in {_Dictionary.Total_Files_Scanned} files." );
            }
            catch ( Exception ex )
            {
                MessageBox.Show ( $"Error scanning directory:\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Scan Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                Update_Status ( "Scan failed." );
            }
            finally
            {
                Button_Scan.Enabled = true;
                toolStripProgressBar1.Visible = false;
            }
        }

        private void Button_Search_Click ( object? Sender, EventArgs Args )
        {
            _Current_Search_Pattern = txtSearch.Text.Trim ( );
            Apply_Filters ( );
            Update_All_Views ( );

            if ( !string.IsNullOrEmpty ( _Current_Search_Pattern ) )
            {
                Update_Status ( $"Search results: {_Filtered_Entries.Count} matches for '{_Current_Search_Pattern}'" );
            }
        }

        private void Button_Clear_Search_Click ( object? Sender, EventArgs Args )
        {
            txtSearch.Text = string.Empty;
            _Current_Search_Pattern = string.Empty;
            Apply_Filters ( );
            Update_All_Views ( );
            Update_Status ( $"Search cleared. Showing {_Filtered_Entries.Count} entries." );
        }

        private void Button_Select_All_Kinds_Click ( object? Sender, EventArgs Args )
        {
            _Is_Updating_Kind_Filter = true;
            for ( int Count = 0; Count < clbKindFilter.Items.Count; Count++ )
            {
                clbKindFilter.SetItemChecked ( Count, true );
            }
            _Is_Updating_Kind_Filter = false;

            Apply_Filters ( );
            Update_All_Views ( );
        }

        private void Button_Clear_All_Kinds_Click ( object? Sender, EventArgs Args )
        {
            _Is_Updating_Kind_Filter = true;
            for ( int Count = 0; Count < clbKindFilter.Items.Count; Count++ )
            {
                clbKindFilter.SetItemChecked ( Count, false );
            }
            _Is_Updating_Kind_Filter = false;

            Apply_Filters ( );
            Update_All_Views ( );
        }

        // =====================================================================
        // Filter Event Handlers
        // =====================================================================

        private void Check_File_Type_Checked_Changed ( object? Sender, EventArgs Args )
        {
            // Update the include patterns text based on checkboxes
            Update_Include_Patterns_Text ( );
        }

        private void Clb_Kind_FilterItem_Check ( object? Sender, ItemCheckEventArgs Args )
        {
            if ( _Is_Updating_Kind_Filter )
                return;

            // Use BeginInvoke to handle the filter after the check state has changed
            this.BeginInvoke ( new Action ( ( ) =>
            {
                Apply_Filters ( );
                Update_All_Views ( );
            } ) );
        }

        private void Panel_Color_Legend_Paint ( object? Sender, PaintEventArgs E )
        {
            var G = E.Graphics;
            var Kinds = Enum.GetValues ( typeof ( Entry_Kind ) ).Cast<Entry_Kind> ( ).ToArray ( );

            // Calculate layout - single column with larger font
            var Box_Size = 10;
            var Row_Height = 14;
            var Start_X = 4;
            var Start_Y = 4;

            using ( var Label_Font = new Font ( "Segoe UI", 8F ) )
            {
                for ( int I = 0; I < Kinds.Length; I++ )
                {
                    var Kind = Kinds [ I ];
                    var Y = Start_Y + ( I * Row_Height );

                    // Draw colored box
                    var Entry_Color = Get_Color_For_Entry_Kind ( Kind.ToString ( ) );
                    using ( var Fill_Brush = new SolidBrush ( Entry_Color ) )
                    {
                        G.FillRectangle ( Fill_Brush, Start_X, Y, Box_Size, Box_Size );
                    }
                    G.DrawRectangle ( Pens.Black, Start_X, Y, Box_Size, Box_Size );

                    // Draw label
                    var Label_Text = Kind.ToString ( ).Replace ( "_", " " );
                    G.DrawString ( Label_Text, Label_Font, Brushes.Black, Start_X + Box_Size + 3, Y - 2 );
                }
            }
        }

        private Color Get_Color_For_Entry_Kind ( string kind_name )
        {
            return kind_name switch
            {
                "File" => Color.Gray,
                "Namespace" => Color.DarkBlue,
                "Class" => Color.Brown,
                "Struct" => Color.DarkGreen,
                "Interface" => Color.Purple,
                "Enum" => Color.Orange,
                "Enum_Member" => Color.DarkOrange,
                "Constant" => Color.Red,
                "Define" => Color.DarkRed,
                "Field" => Color.Teal,
                "Property" => Color.Blue,
                "Method" => Color.DarkMagenta,
                "Constructor" => Color.Magenta,
                "Event" => Color.Gold,
                "Delegate" => Color.Indigo,
                "Typedef" => Color.DarkCyan,
                _ => Color.Gray
            };
        }

        // =====================================================================
        // Tree View Event Handlers
        // =====================================================================

        private void Tree_View_Results_Node_Mouse_Double_Click ( object Sender, TreeNodeMouseClickEventArgs E )
        {
            if ( E.Node.Tag is Data_Dictionary_Entry Entry )
            {
                Open_File_At_Line ( Entry.File_Path, Entry.Line_Number );
            }
        }

        // =====================================================================
        // Grid View Event Handlers
        // =====================================================================

        private void Dat_Grid_View_Results_Cell_Double_Click ( object Sender, DataGridViewCellEventArgs E )
        {
            if ( E.RowIndex >= 0 && E.RowIndex < Data_Grid_View_Results.Rows.Count )
            {
                var Row = Data_Grid_View_Results.Rows [ E.RowIndex ];
                var File_Cell = Row.Cells [ "File" ].Value?.ToString ( );
                var Line_Cell = Row.Cells [ "Line" ].Value;

                if ( !string.IsNullOrEmpty ( File_Cell ) && Line_Cell is int Line_Number )
                {
                    // Resolve relative path back to absolute
                    var File_Path = Path.IsPathRooted ( File_Cell )
                        ? File_Cell
                        : Path.Combine ( _Dictionary.Root_Directory, File_Cell );
                    Open_File_At_Line ( File_Path, Line_Number );
                }
            }
        }

        private void Data_Grid_View_Results_Cell_Tool_Tip_Text_Needed ( object? Sender, DataGridViewCellToolTipTextNeededEventArgs E )
        {
            if ( E.RowIndex < 0 || E.RowIndex >= _Filtered_Entries.Count )
                return;

            // Get the sorted entries to match the grid order
            var Sorted_Entries = _Filtered_Entries
                .Where ( Entry => Entry != null )
                .OrderBy ( Entry => Entry.Kind )
                .ThenBy ( Entry => Entry.Name ?? "" )
                .ToList ( );

            if ( E.RowIndex >= Sorted_Entries.Count )
                return;

            var Entry = Sorted_Entries [ E.RowIndex ];

            // Build detailed tooltip for methods and constructors
            if ( Entry.Kind == Entry_Kind.Method || Entry.Kind == Entry_Kind.Constructor || Entry.Kind == Entry_Kind.Delegate )
            {
                var Tooltip = new StringBuilder ( );

                // Full signature line
                if ( !string.IsNullOrEmpty ( Entry.Access_Modifier ) )
                    Tooltip.Append ( Entry.Access_Modifier + " " );
                if ( !string.IsNullOrEmpty ( Entry.Modifiers ) )
                    Tooltip.Append ( Entry.Modifiers + " " );
                if ( Entry.Kind != Entry_Kind.Constructor && !string.IsNullOrEmpty ( Entry.Data_Type ) )
                    Tooltip.Append ( Entry.Data_Type + " " );
                Tooltip.AppendLine ( Entry.Signature );

                // Parameter details
                if ( Entry.Parameters.Count > 0 )
                {
                    Tooltip.AppendLine ( );
                    Tooltip.AppendLine ( "Parameters:" );
                    foreach ( var Param in Entry.Parameters )
                    {
                        Tooltip.Append ( $"  {Param.Type} {Param.Name}" );
                        if ( !string.IsNullOrEmpty ( Param.Modifier ) )
                            Tooltip.Append ( $" [{Param.Modifier}]" );
                        if ( !string.IsNullOrEmpty ( Param.Default_Value ) )
                            Tooltip.Append ( $" = {Param.Default_Value}" );
                        Tooltip.AppendLine ( );
                    }
                }

                // Location
                Tooltip.AppendLine ( );

        // Metrics
        if ( Entry.Line_Count > 0 || Entry.Cyclomatic_Complexity > 0 )
        {
          Tooltip.AppendLine ( );
          if ( Entry.Cyclomatic_Complexity > 0 )
            Tooltip.AppendLine ( $"Complexity: {Entry.Cyclomatic_Complexity}  ({Code_Metrics.Rate_Complexity ( Entry.Cyclomatic_Complexity )})" );
          if ( Entry.Line_Count > 0 )
            Tooltip.AppendLine ( $"Lines: {Entry.Line_Count}" );
          if ( Entry.Nesting_Depth > 0 )
            Tooltip.AppendLine ( $"Max Nesting: {Entry.Nesting_Depth}" );
        }


        Tooltip.Append ( $"File: {Path.GetFileName ( Entry.File_Path )}:{Entry.Line_Number}" );

                E.ToolTipText = Tooltip.ToString ( );
            }
            else
            {
                // Simple tooltip for other entry types
                var Tooltip = new StringBuilder ( );
                Tooltip.Append ( $"{Entry.Kind}: {Entry.Name}" );
                if ( !string.IsNullOrEmpty ( Entry.Data_Type ) && Entry.Data_Type != Entry.Name )
                    Tooltip.Append ( $" : {Entry.Data_Type}" );
                if ( !string.IsNullOrEmpty ( Entry.Value ) )
                    Tooltip.Append ( $" = {Entry.Value}" );
                Tooltip.AppendLine ( );
                Tooltip.Append ( $"File: {Path.GetFileName ( Entry.File_Path )}:{Entry.Line_Number}" );

                E.ToolTipText = Tooltip.ToString ( );
            }
        }

        // =====================================================================
        // Context Menu Handlers
        // =====================================================================

        private void Copy_Name_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            var node = treeViewResults.SelectedNode;
            if ( node != null )
            {
                if ( node.Tag is Data_Dictionary_Entry entry )
                {
                    Clipboard.SetText ( entry.Name );
                    Update_Status ( $"Copied name: {entry.Name}" );
                }
                else
                {
                    Clipboard.SetText ( node.Text );
                    Update_Status ( $"Copied: {node.Text}" );
                }
            }
        }

        private void Copy_Full_Path_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            var Node = treeViewResults.SelectedNode;
            if ( Node?.Tag is Data_Dictionary_Entry Entry )
            {
                var Path_With_Line = $"{Entry.File_Path}:{Entry.Line_Number}";
                Clipboard.SetText ( Path_With_Line );
                Update_Status ( $"Copied path: {Path_With_Line}" );
            }
        }

        private void Open_File_Tool_Strip_Menu_Item_Click ( object Sender, EventArgs E )
        {
            var Node = treeViewResults.SelectedNode;
            if ( Node?.Tag is Data_Dictionary_Entry Entry )
            {
                Open_File_At_Line ( Entry.File_Path, Entry.Line_Number );
            }
        }

        // =====================================================================
        // Key Event Handlers
        // =====================================================================

        private void Text_Search_Key_Down ( object Sender, KeyEventArgs E )
        {
            if ( E.KeyCode == Keys.Enter )
            {
                Button_Search_Click ( Sender, E );
                E.Handled = true;
                E.SuppressKeyPress = true;
            }
        }

        // =====================================================================
        // Helper Methods
        // =====================================================================

        private string [ ] Build_Include_Patterns ( )
        {
            var Patterns = new List<string> ( );

            if ( Check_CSharp.Checked )
                Patterns.Add ( "*.cs" );
            if ( Check_Cpp.Checked )
            {
                Patterns.Add ( "*.c" );
                Patterns.Add ( "*.cpp" );
            }
            if ( Check_Headers.Checked )
            {
                Patterns.Add ( "*.h" );
                Patterns.Add ( "*.hpp" );
            }

            // Also add any custom patterns from text box
            var Custom_Patterns = txtIncludePatterns.Text
                .Split ( new [ ] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries )
                .Select ( p => p.Trim ( ) )
                .Where ( p => !string.IsNullOrEmpty ( p ) && !Patterns.Contains ( p ) );

            Patterns.AddRange ( Custom_Patterns );

            return Patterns.ToArray ( );
        }

        private void Update_Include_Patterns_Text ( )
        {
            var Patterns = new List<string> ( );

            if ( Check_CSharp.Checked )
                Patterns.Add ( "*.cs" );
            if ( Check_Cpp.Checked )
            {
                Patterns.Add ( "*.c" );
                Patterns.Add ( "*.cpp" );
            }
            if ( Check_Headers.Checked )
            {
                Patterns.Add ( "*.h" );
                Patterns.Add ( "*.hpp" );
            }

            txtIncludePatterns.Text = string.Join ( ", ", Patterns );
        }

        private HashSet<Entry_Kind> Get_Selected_Kinds ( )
        {
            var Kinds = new HashSet<Entry_Kind> ( );

            foreach ( var Item in clbKindFilter.CheckedItems )
            {
                if ( Item is Entry_Kind kind )
                {
                    Kinds.Add ( kind );
                }
            }
            return Kinds;
        }

        private void Apply_Filters ( )
        {
            var Selected_Kinds = Get_Selected_Kinds ( );

            _Filtered_Entries = _Dictionary.Entries
                .Where ( E => Selected_Kinds.Contains ( E.Kind ) )
                .ToList ( );

            // Apply search filter if there's a search pattern
            if ( !string.IsNullOrEmpty ( _Current_Search_Pattern ) )
            {
                try
                {
                    var Options = Check_CaseSensitive.Checked
                        ? RegexOptions.None
                        : RegexOptions.IgnoreCase;
                    var Regex = new Regex ( _Current_Search_Pattern, Options );
                    _Filtered_Entries = _Filtered_Entries
                        .Where ( E => Regex.IsMatch ( E.Name ) || Regex.IsMatch ( E.Fully_Qualified_Name ) )
                        .ToList ( );
          // Apply complexity filter
          if ( Check_Complexity_Filter.Checked )
          {
            var Min = (int) Numeric_Min_Complexity.Value;
            _Filtered_Entries = _Filtered_Entries
                .Where ( E => E.Cyclomatic_Complexity >= Min )
                .ToList ( );
          }

        }
                catch ( ArgumentException )
                {
                    // Invalid regex pattern - fall back to simple contains
                    var Comparison = Check_CaseSensitive.Checked
                        ? StringComparison.Ordinal
                        : StringComparison.OrdinalIgnoreCase;
                    _Filtered_Entries = _Filtered_Entries
                        .Where ( E => E.Name.Contains ( _Current_Search_Pattern, Comparison ) ||
                                    E.Fully_Qualified_Name.Contains ( _Current_Search_Pattern, Comparison ) )
                        .ToList ( );
                }
            }
        }

        private void Update_All_Views ( )
        {
            Update_Tree_View ( );
            Update_Grid_View ( );
            Update_Summary ( );
        }

        private void Update_Tree_View ( )
        {
            treeViewResults.BeginUpdate ( );
            treeViewResults.Nodes.Clear ( );

            // Group entries by file (filter out any with null/empty file paths)
            var Entries_By_File = _Filtered_Entries
                .Where ( e => !string.IsNullOrEmpty ( e.File_Path ) )
                .GroupBy ( e => e.File_Path )
                .OrderBy ( g => g.Key );

            var File_Icon_Index = Get_Image_Index_For_Key ( "File" );
            var Namespace_Icon_Index = Get_Image_Index_For_Key ( "Namespace" );

            foreach ( var File_Group in Entries_By_File )
            {
                var relative_path = Get_Relative_Path ( _Dictionary.Root_Directory, File_Group.Key );
                var File_Node = new TreeNode ( relative_path ?? File_Group.Key )
                {
                    Tag = File_Group.Key,
                    ImageIndex = File_Icon_Index,
                    SelectedImageIndex = File_Icon_Index
                };

                // Group by namespace within file
                var Entries_By_Namespace = File_Group
                    .GroupBy ( E => string.IsNullOrEmpty ( E.Namespace ) ? "(global)" : E.Namespace )
                    .OrderBy ( G => G.Key );

                foreach ( var Ns_Group in Entries_By_Namespace )
                {
                    TreeNode Parent_Node;
                    if ( Ns_Group.Key != "(global)" )
                    {
                        Parent_Node = new TreeNode ( $"namespace {Ns_Group.Key}" )
                        {
                            ImageIndex = Namespace_Icon_Index,
                            SelectedImageIndex = Namespace_Icon_Index
                        };
                        File_Node.Nodes.Add ( Parent_Node );
                    }
                    else
                    {
                        Parent_Node = File_Node;
                    }

                    // Group by kind within namespace
                    var Entries_By_Kind = Ns_Group
                        .GroupBy ( E => E.Kind )
                        .OrderBy ( G => G.Key );

                    foreach ( var Kind_Group in Entries_By_Kind )
                    {
                        foreach ( var Entry in Kind_Group.OrderBy ( E => E.Name ) )
                        {
                            var Display_Text = Format_Entry_For_Tree ( Entry );
                            var Icon_Index = Get_Image_Index_For_Entry ( Entry );
                            var Entry_Node = new TreeNode ( Display_Text )
                            {
                                Tag = Entry,
                                ToolTipText = $"{Entry.File_Path}:{Entry.Line_Number}",
                                ImageIndex = Icon_Index,
                                SelectedImageIndex = Icon_Index
                            };

                            // Add members as child nodes (for enums, structs with members)
                            if ( Entry.Members.Count > 0 )
                            {
                                foreach ( var Member in Entry.Members )
                                {
                                    var Member_Text = Format_Entry_For_Tree ( Member );
                                    var Member_Icon_Index = Get_Image_Index_For_Entry ( Member );
                                    var Member_Node = new TreeNode ( Member_Text )
                                    {
                                        Tag = Member,
                                        ImageIndex = Member_Icon_Index,
                                        SelectedImageIndex = Member_Icon_Index
                                    };
                                    Entry_Node.Nodes.Add ( Member_Node );
                                }
                            }

                            Parent_Node.Nodes.Add ( Entry_Node );
                        }
                    }
                }

                treeViewResults.Nodes.Add ( File_Node );
            }

            treeViewResults.EndUpdate ( );
        }

        private string Format_Entry_For_Tree ( Data_Dictionary_Entry Entry )
        {
            if ( Entry == null )
                return "(null entry)";

            var Sb = new StringBuilder ( );
            Sb.Append ( $"[{Entry.Kind}] " );
            if ( !string.IsNullOrEmpty ( Entry.Access_Modifier ) )
                Sb.Append ( $"{Entry.Access_Modifier} " );

            if ( !string.IsNullOrEmpty ( Entry.Modifiers ) )
                Sb.Append ( $"{Entry.Modifiers} " );

            if ( Entry.Kind == Entry_Kind.Method || Entry.Kind == Entry_Kind.Constructor || Entry.Kind == Entry_Kind.Delegate )
            {
                Sb.Append ( Entry.Signature ?? Entry.Name ?? "(unnamed)" );
                if ( !string.IsNullOrEmpty ( Entry.Data_Type ) && Entry.Kind != Entry_Kind.Constructor )
                    Sb.Append ( $" : {Entry.Data_Type}" );
            }
            else
            {
                Sb.Append ( Entry.Name ?? "(unnamed)" );
                if ( !string.IsNullOrEmpty ( Entry.Data_Type ) && Entry.Data_Type != Entry.Name )
                    Sb.Append ( $" : {Entry.Data_Type}" );
                if ( !string.IsNullOrEmpty ( Entry.Value ) )
                    Sb.Append ( $" = {Entry.Value}" );
            }

            return Sb.ToString ( );
        }

    private void Update_Grid_View ( )
    {
      Data_Grid_View_Results.DataSource = null;

      var table = new DataTable ( );
      table.Columns.Add ( "Kind", typeof ( string ) );
      table.Columns.Add ( "Name", typeof ( string ) );
      table.Columns.Add ( "Type", typeof ( string ) );
      table.Columns.Add ( "Value", typeof ( string ) );
      table.Columns.Add ( "Access", typeof ( string ) );
      table.Columns.Add ( "Namespace", typeof ( string ) );
      table.Columns.Add ( "File", typeof ( string ) );
      table.Columns.Add ( "Line", typeof ( int ) );
      table.Columns.Add ( "Complexity", typeof ( int ) );
      table.Columns.Add ( "Lines", typeof ( int ) );
      table.Columns.Add ( "Nesting", typeof ( int ) );

      foreach ( var Entry in _Filtered_Entries
          .Where ( E => E != null )
          .OrderBy ( E => E.Kind )
          .ThenBy ( E => E.Name ?? "" ) )
      {
        var Name = Entry.Kind == Entry_Kind.Method || Entry.Kind == Entry_Kind.Constructor
            ? ( Entry.Signature ?? Entry.Name ?? "" )
            : ( Entry.Name ?? "" );

        table.Rows.Add (
            Entry.Kind.ToString ( ),
            Name,
            Entry.Data_Type ?? "",
            Entry.Value ?? "",
            Entry.Access_Modifier ?? "",
            Entry.Namespace ?? "",
            Get_Relative_Path ( _Dictionary.Root_Directory, Entry.File_Path ) ?? "",
            Entry.Line_Number,
            Entry.Cyclomatic_Complexity > 0 ? Entry.Cyclomatic_Complexity : (object) DBNull.Value,
            Entry.Line_Count > 0 ? Entry.Line_Count : (object) DBNull.Value,
            Entry.Nesting_Depth > 0 ? Entry.Nesting_Depth : (object) DBNull.Value
        );

      }

      Data_Grid_View_Results.DataSource = table;

      try
      {
        if ( Data_Grid_View_Results.Columns.Count > 0 )
        {
          Data_Grid_View_Results.Columns [ "Kind" ].FillWeight = 60;
          Data_Grid_View_Results.Columns [ "Name" ].FillWeight = 140;
          Data_Grid_View_Results.Columns [ "Type" ].FillWeight = 70;
          Data_Grid_View_Results.Columns [ "Value" ].FillWeight = 55;
          Data_Grid_View_Results.Columns [ "Access" ].FillWeight = 45;
          Data_Grid_View_Results.Columns [ "Namespace" ].FillWeight = 90;
          Data_Grid_View_Results.Columns [ "File" ].FillWeight = 110;
          Data_Grid_View_Results.Columns [ "Line" ].FillWeight = 35;
          Data_Grid_View_Results.Columns [ "Complexity" ].FillWeight = 45;
          Data_Grid_View_Results.Columns [ "Lines" ].FillWeight = 35;
          Data_Grid_View_Results.Columns [ "Nesting" ].FillWeight = 35;
        }
      }
      catch { }


      Data_Grid_View_Results.CellFormatting -= Data_Grid_View_Complexity_Cell_Formatting;
      Data_Grid_View_Results.CellFormatting += Data_Grid_View_Complexity_Cell_Formatting;
    }

    private void Update_Summary ( )
        {
            if ( _Dictionary.Entries.Count == 0 )
            {
                txtSummary.Text = "No data. Scan a directory to generate a data dictionary.";
                return;
            }

            txtSummary.Text = _Dictionary.Generate_Summary ( );
        }

        private void Update_Status ( string message )
        {
            toolStripStatusLabel1.Text = message;
            toolStripStatusLabel2.Text = _Dictionary.Entries.Count > 0
                ? $"Total: {_Dictionary.Entries.Count} | Showing: {_Filtered_Entries.Count}"
                : "";
        }

        private void Open_File_At_Line ( string file_path, int line_number )
        {
            if ( string.IsNullOrEmpty ( file_path ) || !File.Exists ( file_path ) )
            {
                MessageBox.Show ( $"File not found:\n{file_path}",
                    "Open File", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                return;
            }

            try
            {
                // Try to open with VS Code first (supports goto line)
                var vscode_args = $"\"{file_path}:{line_number}\"";
                var process_info = new ProcessStartInfo
                {
                    FileName = "code",
                    Arguments = $"--goto {vscode_args}",
                    UseShellExecute = true
                };

                try
                {
                    Process.Start ( process_info );
                    return;
                }
                catch
                {
                    // VS Code not available, try default editor
                }

                // Fall back to default application
                Process.Start ( new ProcessStartInfo
                {
                    FileName = file_path,
                    UseShellExecute = true
                } );
            }
            catch ( Exception ex )
            {
                MessageBox.Show ( $"Error opening file:\n{ex.Message}",
                    "Open File", MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
        }

        private string Get_Relative_Path ( string root, string path )
        {
            if ( string.IsNullOrEmpty ( root ) || string.IsNullOrEmpty ( path ) )
                return path;

            try
            {
                return Path.GetRelativePath ( root, path );
            }
            catch
            {
                return path;
            }
        }

        // =====================================================================
        // Export Methods
        // =====================================================================

        private void Export_To_Csv ( string file_path )
        {
            var Sb = new StringBuilder ( );

      // Header row
      Sb.AppendLine ( "Kind,Name,Type,Value,Access,Modifiers,Namespace,File,Line,Complexity,Lines,Nesting" );


      // Data rows
      foreach ( var Entry in _Filtered_Entries.Where ( E => E != null ).OrderBy ( E => E.Kind ).ThenBy ( E => E.Name ?? "" ) )
      {
        var Name = Entry.Kind == Entry_Kind.Method || Entry.Kind == Entry_Kind.Constructor
            ? ( Entry.Signature ?? Entry.Name ?? "" )
            : ( Entry.Name ?? "" );

        var Has_Metrics = Entry.Cyclomatic_Complexity > 0;

        Sb.AppendLine ( string.Join ( ",",
            Escape_Csv ( Entry.Kind.ToString ( ) ),
            Escape_Csv ( Name ),
            Escape_Csv ( Entry.Data_Type ?? "" ),
            Escape_Csv ( Entry.Value ?? "" ),
            Escape_Csv ( Entry.Access_Modifier ?? "" ),
            Escape_Csv ( Entry.Modifiers ?? "" ),
            Escape_Csv ( Entry.Namespace ?? "" ),
            Escape_Csv ( Get_Relative_Path ( _Dictionary.Root_Directory, Entry.File_Path ) ?? "" ),
            Entry.Line_Number.ToString ( ),
            Has_Metrics ? Entry.Cyclomatic_Complexity.ToString ( ) : "",
            Has_Metrics ? Entry.Line_Count.ToString ( ) : "",
            Has_Metrics ? Entry.Nesting_Depth.ToString ( ) : ""
        ) );
      }

      File.WriteAllText ( file_path, Sb.ToString ( ) );
        }

        private string Escape_Csv ( string value )
        {
            if ( string.IsNullOrEmpty ( value ) )
                return "";

            // If value contains comma, quote, or newline, wrap in quotes and escape quotes
            if ( value.Contains ( ',' ) || value.Contains ( '"' ) || value.Contains ( '\n' ) || value.Contains ( '\r' ) )
            {
                return $"\"{value.Replace ( "\"", "\"\"" )}\"";
            }
            return value;
        }

        private void Export_To_Html ( string file_path )
        {
            var Sb = new StringBuilder ( );

            Sb.AppendLine ( "<!DOCTYPE html>" );
            Sb.AppendLine ( "<html lang=\"en\">" );
            Sb.AppendLine ( "<head>" );
            Sb.AppendLine ( "    <meta charset=\"UTF-8\">" );
            Sb.AppendLine ( "    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">" );
            Sb.AppendLine ( $"    <title>Data Dictionary - {Path.GetFileName ( _Dictionary.Root_Directory )}</title>" );
            Sb.AppendLine ( "    <style>" );
            Sb.AppendLine ( "        body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 20px; background: #f5f5f5; }" );
            Sb.AppendLine ( "        h1 { color: #333; border-bottom: 2px solid #007acc; padding-bottom: 10px; }" );
            Sb.AppendLine ( "        h2 { color: #555; margin-top: 30px; }" );
            Sb.AppendLine ( "        .summary { background: #fff; padding: 15px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); margin-bottom: 20px; }" );
            Sb.AppendLine ( "        .summary span { display: inline-block; margin-right: 20px; padding: 5px 10px; background: #e8f4fc; border-radius: 4px; }" );
            Sb.AppendLine ( "        table { border-collapse: collapse; width: 100%; background: #fff; box-shadow: 0 2px 4px rgba(0,0,0,0.1); border-radius: 8px; overflow: hidden; }" );
            Sb.AppendLine ( "        th { background: #007acc; color: white; padding: 12px 8px; text-align: left; font-weight: 600; }" );
            Sb.AppendLine ( "        td { padding: 10px 8px; border-bottom: 1px solid #eee; }" );
            Sb.AppendLine ( "        tr:hover { background: #f8f9fa; }" );
            Sb.AppendLine ( "        .kind { font-weight: bold; color: #007acc; }" );
            Sb.AppendLine ( "        .kind-Class { color: #795548; }" );
            Sb.AppendLine ( "        .kind-Method { color: #7b1fa2; }" );
            Sb.AppendLine ( "        .kind-Property { color: #0277bd; }" );
            Sb.AppendLine ( "        .kind-Field { color: #0097a7; }" );
            Sb.AppendLine ( "        .kind-Enum { color: #ff8f00; }" );
            Sb.AppendLine ( "        .kind-Constant { color: #c62828; }" );
            Sb.AppendLine ( "        .kind-Struct { color: #2e7d32; }" );
            Sb.AppendLine ( "        .name { font-family: 'Consolas', 'Monaco', monospace; }" );
            Sb.AppendLine ( "        .file { color: #666; font-size: 0.9em; }" );
            Sb.AppendLine ( "        .filter-bar { margin-bottom: 15px; }" );
            Sb.AppendLine ( "        .filter-bar input { padding: 8px 12px; width: 300px; border: 1px solid #ddd; border-radius: 4px; }" );
      Sb.AppendLine ( "        .complexity-simple   { background: #c6efce; color: #276221; font-weight: bold; text-align: center; }" );
      Sb.AppendLine ( "        .complexity-moderate { background: #ffeb9c; color: #9c6500; font-weight: bold; text-align: center; }" );
      Sb.AppendLine ( "        .complexity-complex  { background: #ffc784; color: #7b3200; font-weight: bold; text-align: center; }" );
      Sb.AppendLine ( "        .complexity-verybad  { background: #ff9999; color: #7b0000; font-weight: bold; text-align: center; }" );
      Sb.AppendLine ( "        .metric-num          { text-align: center; color: #555; }" );
      Sb.AppendLine ( "    </style>" );
            Sb.AppendLine ( "</head>" );
            Sb.AppendLine ( "<body>" );
            Sb.AppendLine ( $"    <h1>Data Dictionary</h1>" );
            Sb.AppendLine ( $"    <div class=\"summary\">" );
            Sb.AppendLine ( $"        <strong>Root:</strong> {System.Web.HttpUtility.HtmlEncode ( _Dictionary.Root_Directory )}<br>" );
            Sb.AppendLine ( $"        <strong>Scanned:</strong> {_Dictionary.Scan_Time:yyyy-MM-dd HH:mm:ss}<br>" );
            Sb.AppendLine ( $"        <strong>Files:</strong> {_Dictionary.Total_Files_Scanned} | <strong>Entries:</strong> {_Dictionary.Entries.Count}<br><br>" );

            // Entry counts by kind
            foreach ( Entry_Kind Kind in Enum.GetValues ( typeof ( Entry_Kind ) ) )
            {
                var Count = _Dictionary.Get_By_Kind ( Kind ).Count ( );
                if ( Count > 0 )
                {
                    Sb.AppendLine ( $"        <span>{Kind}: {Count}</span>" );
                }
            }
            Sb.AppendLine ( "    </div>" );

            Sb.AppendLine ( "    <div class=\"filter-bar\">" );
            Sb.AppendLine ( "        <input type=\"text\" id=\"filterInput\" placeholder=\"Filter by name...\" onkeyup=\"filterTable()\">" );
            Sb.AppendLine ( "    </div>" );

            Sb.AppendLine ( "    <table id=\"dataTable\">" );
            Sb.AppendLine ( "        <thead>" );
            
            Sb.AppendLine ( "        </thead>" );
            Sb.AppendLine ( "        <tbody>" );

            foreach ( var Entry in _Filtered_Entries.Where ( E => E != null ).OrderBy ( E => E.Kind ).ThenBy ( E => E.Name ?? "" ) )
            {
                var Name = Entry.Kind == Entry_Kind.Method || Entry.Kind == Entry_Kind.Constructor
                    ? ( Entry.Signature ?? Entry.Name ?? "" )
                    : ( Entry.Name ?? "" );

        var Has_Metrics = Entry.Cyclomatic_Complexity > 0;
        var Complexity_Class = Entry.Cyclomatic_Complexity switch
        {
          0 => "",
          <= 5 => "complexity-simple",
          <= 10 => "complexity-moderate",
          <= 20 => "complexity-complex",
          _ => "complexity-verybad"
        };
        var Complexity_Label = Has_Metrics
    ? $"{Entry.Cyclomatic_Complexity} ({Code_Metrics.Rate_Complexity ( Entry.Cyclomatic_Complexity )})"
    : "";
        
        Sb.AppendLine ( $"            <tr>" );
        Sb.AppendLine ( $"                <td class=\"kind kind-{Entry.Kind}\">{Entry.Kind}</td>" );
        Sb.AppendLine ( $"                <td class=\"name\">{System.Web.HttpUtility.HtmlEncode ( Name )}</td>" );
        Sb.AppendLine ( $"                <td>{System.Web.HttpUtility.HtmlEncode ( Entry.Data_Type ?? "" )}</td>" );
        Sb.AppendLine ( $"                <td>{System.Web.HttpUtility.HtmlEncode ( Entry.Access_Modifier ?? "" )}</td>" );
        Sb.AppendLine ( $"                <td>{System.Web.HttpUtility.HtmlEncode ( Entry.Namespace ?? "" )}</td>" );
        Sb.AppendLine ( $"                <td class=\"file\">{System.Web.HttpUtility.HtmlEncode ( Get_Relative_Path ( _Dictionary.Root_Directory, Entry.File_Path ) ?? "" )}</td>" );
        Sb.AppendLine ( $"                <td class=\"metric-num\">{Entry.Line_Number}</td>" );
        Sb.AppendLine ( $"                <td class=\"{Complexity_Class}\">{Complexity_Label}</td>" );
        Sb.AppendLine ( $"                <td class=\"metric-num\">{( Has_Metrics ? Entry.Line_Count.ToString ( ) : "" )}</td>" );
        Sb.AppendLine ( $"                <td class=\"metric-num\">{( Has_Metrics ? Entry.Nesting_Depth.ToString ( ) : "" )}</td>" );
        Sb.AppendLine ( $"            </tr>" );
      }

            Sb.AppendLine ( "        </tbody>" );
            Sb.AppendLine ( "    </table>" );

            // JavaScript for filtering
            Sb.AppendLine ( "    <script>" );
            Sb.AppendLine ( "        function filterTable() {" );
            Sb.AppendLine ( "            var input = document.getElementById('filterInput');" );
            Sb.AppendLine ( "            var filter = input.value.toLowerCase();" );
            Sb.AppendLine ( "            var table = document.getElementById('dataTable');" );
            Sb.AppendLine ( "            var rows = table.getElementsByTagName('tr');" );
            Sb.AppendLine ( "            for (var i = 1; i < rows.length; i++) {" );
            Sb.AppendLine ( "                var nameCell = rows[i].getElementsByTagName('td')[1];" );
            Sb.AppendLine ( "                if (nameCell) {" );
            Sb.AppendLine ( "                    var text = nameCell.textContent || nameCell.innerText;" );
            Sb.AppendLine ( "                    rows[i].style.display = text.toLowerCase().indexOf(filter) > -1 ? '' : 'none';" );
            Sb.AppendLine ( "                }" );
            Sb.AppendLine ( "            }" );
            Sb.AppendLine ( "        }" );
            Sb.AppendLine ( "    </script>" );
            Sb.AppendLine ( "</body>" );
            Sb.AppendLine ( "</html>" );

            File.WriteAllText ( file_path, Sb.ToString ( ) );
        }

        // =====================================================================
        // Scan Comparison Methods
        // =====================================================================

        private class Comparison_Result
        {
            public List<Data_Dictionary_Entry> Added { get; set; } = new List<Data_Dictionary_Entry> ( );
            public List<Data_Dictionary_Entry> Removed { get; set; } = new List<Data_Dictionary_Entry> ( );
            public List<(Data_Dictionary_Entry Old, Data_Dictionary_Entry New)> Modified { get; set; } = new List<(Data_Dictionary_Entry, Data_Dictionary_Entry)> ( );
            public string Baseline_Directory { get; set; } = "";
            public DateTime Baseline_Time { get; set; }
        }

        private Comparison_Result Compare_With_Saved_Scan ( string baseline_path )
        {
            var Json = File.ReadAllText ( baseline_path );
            var Baseline_Data = JsonSerializer.Deserialize<JsonElement> ( Json );

            var Result = new Comparison_Result ( );

            if ( Baseline_Data.TryGetProperty ( "Root_Directory", out var Root_Dir ) )
                Result.Baseline_Directory = Root_Dir.GetString ( ) ?? "";
            if ( Baseline_Data.TryGetProperty ( "Scan_Time", out var Scan_Time ) )
                Result.Baseline_Time = Scan_Time.GetDateTime ( );

            // Build lookup of baseline entries by fully qualified name
            var Baseline_Entries = new Dictionary<string, JsonElement> ( );
            if ( Baseline_Data.TryGetProperty ( "Entries", out var Entries_Array ) )
            {
                foreach ( var Entry in Entries_Array.EnumerateArray ( ) )
                {
                    var Name = Entry.TryGetProperty ( "Name", out var N ) ? N.GetString ( ) ?? "" : "";
                    var Namespace = Entry.TryGetProperty ( "Namespace", out var Ns ) ? Ns.GetString ( ) ?? "" : "";
                    var Kind = Entry.TryGetProperty ( "Kind", out var K ) ? K.GetString ( ) ?? "" : "";
                    var Key = $"{Namespace}.{Name}.{Kind}";
                    Baseline_Entries [ Key ] = Entry;
                }
            }

            // Build lookup of current entries
            var Current_Entries = new Dictionary<string, Data_Dictionary_Entry> ( );
            foreach ( var Entry in _Dictionary.Entries )
            {
                var Key = $"{Entry.Namespace}.{Entry.Name}.{Entry.Kind}";
                Current_Entries [ Key ] = Entry;
            }

            // Find added entries (in current but not in baseline)
            foreach ( var Kvp in Current_Entries )
            {
                if ( !Baseline_Entries.ContainsKey ( Kvp.Key ) )
                {
                    Result.Added.Add ( Kvp.Value );
                }
            }

            // Find removed entries (in baseline but not in current)
            foreach ( var Kvp in Baseline_Entries )
            {
                if ( !Current_Entries.ContainsKey ( Kvp.Key ) )
                {
                    // Create a minimal entry for display
                    var Entry = Kvp.Value;
                    var Removed_Entry = new Data_Dictionary_Entry
                    {
                        Name = Entry.TryGetProperty ( "Name", out var N ) ? N.GetString ( ) ?? "" : "",
                        Namespace = Entry.TryGetProperty ( "Namespace", out var Ns ) ? Ns.GetString ( ) ?? "" : "",
                        Data_Type = Entry.TryGetProperty ( "Data_Type", out var Dt ) ? Dt.GetString ( ) ?? "" : "",
                        File_Path = Entry.TryGetProperty ( "File_Path", out var Fp ) ? Fp.GetString ( ) ?? "" : "",
                        Line_Number = Entry.TryGetProperty ( "Line_Number", out var Ln ) ? Ln.GetInt32 ( ) : 0
                    };
                    if ( Entry.TryGetProperty ( "Kind", out var K ) && Enum.TryParse<Entry_Kind> ( K.GetString ( ), out var Kind ) )
                        Removed_Entry.Kind = Kind;
                    Result.Removed.Add ( Removed_Entry );
                }
            }

            return Result;
        }

        private void Show_Comparison_Results ( Comparison_Result result )
        {
            var Sb = new StringBuilder ( );
            Sb.AppendLine ( "=".PadRight ( 70, '=' ) );
            Sb.AppendLine ( " SCAN COMPARISON RESULTS" );
            Sb.AppendLine ( "=".PadRight ( 70, '=' ) );
            Sb.AppendLine ( );
            Sb.AppendLine ( $" Baseline: {result.Baseline_Directory}" );
            Sb.AppendLine ( $" Baseline Time: {result.Baseline_Time:yyyy-MM-dd HH:mm:ss}" );
            Sb.AppendLine ( $" Current: {_Dictionary.Root_Directory}" );
            Sb.AppendLine ( $" Current Time: {_Dictionary.Scan_Time:yyyy-MM-dd HH:mm:ss}" );
            Sb.AppendLine ( );
            Sb.AppendLine ( "-".PadRight ( 70, '-' ) );
            Sb.AppendLine ( $" SUMMARY: {result.Added.Count} Added, {result.Removed.Count} Removed" );
            Sb.AppendLine ( "-".PadRight ( 70, '-' ) );

            if ( result.Added.Count > 0 )
            {
                Sb.AppendLine ( );
                Sb.AppendLine ( " ADDED ENTRIES:" );
                Sb.AppendLine ( );
                foreach ( var Entry in result.Added.OrderBy ( E => E.Kind ).ThenBy ( E => E.Name ) )
                {
                    Sb.AppendLine ( $"   + [{Entry.Kind}] {Entry.Fully_Qualified_Name}" );
                    Sb.AppendLine ( $"     File: {Get_Relative_Path ( _Dictionary.Root_Directory, Entry.File_Path )}:{Entry.Line_Number}" );
                }
            }

            if ( result.Removed.Count > 0 )
            {
                Sb.AppendLine ( );
                Sb.AppendLine ( " REMOVED ENTRIES:" );
                Sb.AppendLine ( );
                foreach ( var Entry in result.Removed.OrderBy ( E => E.Kind ).ThenBy ( E => E.Name ) )
                {
                    Sb.AppendLine ( $"   - [{Entry.Kind}] {Entry.Fully_Qualified_Name}" );
                    Sb.AppendLine ( $"     Was in: {Path.GetFileName ( Entry.File_Path )}:{Entry.Line_Number}" );
                }
            }

            if ( result.Added.Count == 0 && result.Removed.Count == 0 )
            {
                Sb.AppendLine ( );
                Sb.AppendLine ( " No differences found between scans." );
            }

            Sb.AppendLine ( );
            Sb.AppendLine ( "=".PadRight ( 70, '=' ) );

            // Show in a new form
            var Result_Form = new Form
            {
                Text = "Scan Comparison Results",
                Size = new System.Drawing.Size ( 800, 600 ),
                StartPosition = FormStartPosition.CenterParent
            };

            var Text_Box = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font ( "Consolas", 10F ),
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Text = Sb.ToString ( )
            };

            Result_Form.Controls.Add ( Text_Box );
            Result_Form.ShowDialog ( this );
        }

        // =====================================================================
        // Tree View Icon Methods
        // =====================================================================

        private void Initialize_Tree_View_Icons ( )
        {
            treeViewImageList.Images.Clear ( );

            // Create icons for special types (File, Namespace) plus all Entry_Kind values
            var Icon_Keys = new List<string> { "File", "Namespace" };
            foreach ( Entry_Kind Kind in Enum.GetValues ( typeof ( Entry_Kind ) ) )
            {
                Icon_Keys.Add ( Kind.ToString ( ) );
            }

            foreach ( var Key in Icon_Keys )
            {
                var Icon_Color = Get_Color_For_Entry_Kind ( Key );
                var Bmp = new Bitmap ( 16, 16 );
                using ( var G = Graphics.FromImage ( Bmp ) )
                {
                    G.Clear ( Color.Transparent );
                    using ( var Brush = new SolidBrush ( Icon_Color ) )
                    {
                        G.FillRectangle ( Brush, 2, 2, 12, 12 );
                    }
                    using ( var Pen = new Pen ( Color.FromArgb ( 100, 0, 0, 0 ) ) )
                    {
                        G.DrawRectangle ( Pen, 2, 2, 11, 11 );
                    }
                }
                treeViewImageList.Images.Add ( Key, Bmp );
            }
        }

        private int Get_Image_Index_For_Entry ( Data_Dictionary_Entry entry )
        {
            return treeViewImageList.Images.IndexOfKey ( entry.Kind.ToString ( ) );
        }

        private int Get_Image_Index_For_Key ( string key )
        {
            var Index = treeViewImageList.Images.IndexOfKey ( key );
            return Index >= 0 ? Index : 0;
        }

    private Color Get_Complexity_Color ( int Score )
    {
      return Score switch
      {
        0 => Color.Empty,          // not a method / not calculated
        <= 5 => Color.FromArgb ( 198, 239, 206 ),  // green
        <= 10 => Color.FromArgb ( 255, 235, 156 ),  // yellow
        <= 20 => Color.FromArgb ( 255, 199, 132 ),  // orange
        _ => Color.FromArgb ( 255, 153, 153 )   // red
      };
    }
  }

    /// <summary>
    /// Serializable display settings for persistence.
    /// </summary>
    public class Display_Settings_Class
    {
        public string Tree_View_Font_Family { get; set; } = "Consolas";
        public float Tree_View_Font_Size { get; set; } = 9F;
        public bool Tree_View_Font_Bold { get; set; } = false;
        public bool Tree_View_Font_Italic { get; set; } = false;
        public int Tree_View_Fore_Color { get; set; } = SystemColors.WindowText.ToArgb ( );
        public int Tree_View_Back_Color { get; set; } = SystemColors.Window.ToArgb ( );
        public string Grid_View_Font_Family { get; set; } = "Microsoft Sans Serif";
        public float Grid_View_Font_Size { get; set; } = 8.25F;
        public bool Grid_View_Font_Bold { get; set; } = false;
        public bool Grid_View_Font_Italic { get; set; } = false;
        public int Grid_View_Fore_Color { get; set; } = SystemColors.ControlText.ToArgb ( );
        public int Grid_View_Back_Color { get; set; } = SystemColors.Window.ToArgb ( );

        public string Summary_Font_Family { get; set; } = "Consolas";
        public float Summary_Font_Size { get; set; } = 10F;
        public bool Summary_Font_Bold { get; set; } = false;
        public bool Summary_Font_Italic { get; set; } = false;
        public int Summary_Fore_Color { get; set; } = SystemColors.WindowText.ToArgb ( );
        public int Summary_Back_Color { get; set; } = SystemColors.Window.ToArgb ( );

        public string Last_Directory { get; set; } = "";
        public bool Auto_Save_On_Exit { get; set; } = true;
    }
}

