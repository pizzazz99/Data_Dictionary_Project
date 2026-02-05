/*
 * =============================================================================
 * DATA DICTIONARY GENERATOR - MainForm.cs
 * =============================================================================
 *
 * DESCRIPTION:
 * ------------
 * This is the main Windows Forms user interface for the Data Dictionary
 * Generator application. It provides a comprehensive GUI for scanning source
 * code directories and generating detailed data dictionaries that catalog
 * all code elements including classes, structs, enums, constants, methods,
 * properties, fields, events, delegates, and more.
 *
 * The application supports multiple programming languages:
 *   - C# (.cs files)
 *   - C (.c, .h files)
 *   - C++ (.cpp, .hpp files)
 *
 * =============================================================================
 * USER INTERFACE COMPONENTS:
 * =============================================================================
 *
 * MAIN MENU:
 *   File Menu:
 *     - Open Directory: Browse and select a root directory to scan
 *     - Export to JSON: Save the data dictionary as a JSON file
 *     - Export Summary: Save a text summary report
 *     - Exit: Close the application
 *
 *   View Menu:
 *     - Expand All: Expand all nodes in the tree view
 *     - Collapse All: Collapse all nodes in the tree view
 *
 *   Options Menu:
 *     - Tree View Font/Colors: Customize tree view appearance
 *     - Grid View Font/Colors: Customize data grid appearance
 *     - Summary Font/Colors: Customize summary text appearance
 *     - Reset to Defaults: Restore all display settings
 *     - Save Settings Now: Manually save current settings
 *     - Auto-Save on Exit: Toggle automatic settings persistence
 *
 *   Help Menu:
 *     - About: Display application information
 *
 * SCAN CONFIGURATION PANEL:
 *   - Root Directory: Text field with Browse button to select scan location
 *   - File Type Checkboxes: Filter which file types to include
 *       * C# Files (*.cs)
 *       * C/C++ Files (*.c, *.cpp)
 *       * Header Files (*.h, *.hpp)
 *   - Include Patterns: Additional glob patterns to include
 *   - Exclude Patterns: Directory/file patterns to skip (e.g., bin, obj, .git)
 *   - Scan Directory Button: Initiates the scanning process
 *
 * FILTER PANEL:
 *   - Kind Filter: Checkbox list to show/hide specific entry types
 *       * Classes, Structs, Interfaces, Enums, Enum Members
 *       * Constants, Fields, Properties, Methods, Constructors
 *       * Events, Delegates, Typedefs, Defines
 *   - Select All / Clear All: Quick filter selection buttons
 *   - Search Box: Regex-enabled search by name with case-sensitive option
 *
 * RESULTS DISPLAY (Tabbed Interface):
 *   Tree View Tab:
 *     - Hierarchical display of entries organized by:
 *         File -> Namespace -> Entry Kind -> Individual Entries
 *     - Shows entry details: [Kind] access modifiers name : type = value
 *     - Enum/struct members shown as child nodes
 *     - Double-click opens source file at the entry's line number
 *     - Right-click context menu: Copy Name, Copy Path, Open File
 *
 *   Grid View Tab:
 *     - Sortable table with columns:
 *         Kind | Name | Type | Value | Access | Namespace | File | Line
 *     - Double-click opens source file at line number
 *     - Supports column sorting by clicking headers
 *
 *   Summary Tab:
 *     - Text report showing:
 *         * Scan metadata (directory, time, file count)
 *         * Entry counts by category
 *         * Namespace breakdown with entry counts
 *
 * STATUS BAR:
 *   - Left: Current operation status or scan results
 *   - Center: Progress bar (shows real progress during scan)
 *   - Right: Total entries / Filtered entries count
 *
 * =============================================================================
 * KEY FEATURES:
 * =============================================================================
 *
 * 1. MULTI-LANGUAGE SUPPORT
 *    Parses C#, C, and C++ source files using regex-based parsing to extract
 *    code elements without requiring compilation or external dependencies.
 *
 * 2. REAL-TIME PROGRESS REPORTING
 *    Progress bar shows actual scan progress (files processed / total files)
 *    with status updates during the scanning operation.
 *
 * 3. FLEXIBLE FILTERING
 *    - Filter by entry kind using checkboxes
 *    - Regex search with case-sensitivity option
 *    - Include/exclude patterns for file selection
 *
 * 4. INTEGRATED SOURCE NAVIGATION
 *    Double-click any entry to open the source file at the exact line number.
 *    Attempts VS Code first (with --goto flag), falls back to default editor.
 *
 * 5. EXPORT OPTIONS
 *    - JSON export with full entry details and summary statistics
 *    - Text summary report for documentation
 *
 * 6. PERSISTENT SETTINGS
 *    User preferences (fonts, colors, last directory) are automatically
 *    saved to %APPDATA%\DataDictionaryGenerator\settings.json
 *
 * 7. CUSTOMIZABLE APPEARANCE
 *    Full control over fonts and colors for tree view, grid view, and
 *    summary panel through the Options menu.
 *
 * =============================================================================
 * ARCHITECTURE:
 * =============================================================================
 *
 * MainForm.cs (this file):
 *   - Windows Forms UI implementation
 *   - Event handlers for all user interactions
 *   - View updates (tree, grid, summary)
 *   - Settings persistence (save/load)
 *
 * MainForm.Designer.cs:
 *   - Auto-generated control definitions and layout
 *   - Event wire-up code
 *
 * Data_Dictionary.cs:
 *   - Core scanning engine
 *   - Source code parsing (regex-based)
 *   - Data model (Entry_Kind, Data_Dictionary_Entry, Parameter_Info)
 *   - Query methods (by kind, namespace, file, name)
 *   - Export functionality (JSON, summary text)
 *
 * =============================================================================
 * USAGE WORKFLOW:
 * =============================================================================
 *
 * 1. Launch the application
 * 2. Browse to or enter the root directory of your source code
 * 3. Select which file types to scan (C#, C/C++, headers)
 * 4. Optionally configure exclude patterns (default: bin, obj, .git, etc.)
 * 5. Click "Scan Directory" and watch the progress bar
 * 6. Browse results in Tree View or Grid View
 * 7. Use filters and search to find specific entries
 * 8. Double-click entries to jump to source code
 * 9. Export results as JSON or text summary as needed
 *
 * =============================================================================
 * DEPENDENCIES:
 * =============================================================================
 *
 * - .NET 9.0 (Windows)
 * - System.Windows.Forms
 * - System.Text.Json
 * - System.Text.RegularExpressions
 *
 * =============================================================================
 * AUTHOR:      Data Dictionary Generator Team
 * VERSION:     1.0.0
 * LICENSE:     MIT
 * =============================================================================
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Data_Dictionary_Generator
{
    /// <summary>
    /// Serializable display settings for persistence.
    /// </summary>
    public class Display_Settings_Class
    {
        public string Tree_View_Font_Family { get; set; } = "Consolas";
        public float Tree_View_Font_Size { get; set; } = 9F;
        public bool Tree_View_Font_Bold { get; set; } = false;
        public bool Tree_View_Font_Italic { get; set; } = false;
        public int Tree_View_Fore_Color { get; set; } = SystemColors.WindowText.ToArgb();
        public int Tree_View_Back_Color { get; set; } = SystemColors.Window.ToArgb();
        public string Grid_View_Font_Family { get; set; } = "Microsoft Sans Serif";
        public float Grid_View_Font_Size { get; set; } = 8.25F;
        public bool Grid_View_Font_Bold { get; set; } = false;
        public bool Grid_View_Font_Italic { get; set; } = false;
        public int Grid_View_Fore_Color { get; set; } = SystemColors.ControlText.ToArgb();
        public int Grid_View_Back_Color { get; set; } = SystemColors.Window.ToArgb();

        public string Summary_Font_Family { get; set; } = "Consolas";
        public float Summary_Font_Size { get; set; } = 10F;
        public bool Summary_Font_Bold { get; set; } = false;
        public bool Summary_Font_Italic { get; set; } = false;
        public int Summary_Fore_Color { get; set; } = SystemColors.WindowText.ToArgb();
        public int Summary_Back_Color { get; set; } = SystemColors.Window.ToArgb();

        public string Last_Directory { get; set; } = "";
        public bool Auto_Save_On_Exit { get; set; } = true;
    }

    public partial class MainForm : Form
    {
        private Data_Dictionary _Dictionary = new Data_Dictionary();
        private List<Data_Dictionary_Entry> _Filtered_Entries = new List<Data_Dictionary_Entry>();
        private string _Current_Search_Pattern = string.Empty;
        private bool _Is_Updating_Kind_Filter = false;
        private Display_Settings_Class _Settings = new Display_Settings_Class();
        private static readonly string Settings_File_Path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DataDictionaryGenerator",
            "settings.json");

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object? Sender, EventArgs Args)
        {
            this.Text = "Data Dictionary Generator";

            // Initialize kind filter checkboxes with all Entry_Kind values
            _Is_Updating_Kind_Filter = true;

            clbKindFilter.Items.Clear();

            foreach (Entry_Kind kind in Enum.GetValues(typeof(Entry_Kind)))
            {
                clbKindFilter.Items.Add(kind, true);
            }
            _Is_Updating_Kind_Filter = false;

            // Load saved settings
            LoadSettings();

            // Update auto-save checkbox from loaded settings
            autoSaveOnExitToolStripMenuItem.Checked = _Settings.Auto_Save_On_Exit;

            // Set directory from settings or current working directory
            if (!string.IsNullOrEmpty(_Settings.Last_Directory) && Directory.Exists(_Settings.Last_Directory))
                txtRootDirectory.Text = _Settings.Last_Directory;
            else
                txtRootDirectory.Text = Environment.CurrentDirectory;

            Update_Status("Ready. Select a directory to scan.");
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Save settings on exit if auto-save is enabled
            if (_Settings.Auto_Save_On_Exit)
            {
                _Settings.Last_Directory = txtRootDirectory.Text;
                Save_Settings();
            }
        }

        // =====================================================================
        // Settings Save/Load
        // =====================================================================

        private void Save_Settings()
        {
            try
            {
                // Capture current settings from controls
                _Settings.Tree_View_Font_Family = treeViewResults.Font.FontFamily.Name;
                _Settings.Tree_View_Font_Size = treeViewResults.Font.Size;
                _Settings.Tree_View_Font_Bold = treeViewResults.Font.Bold;
                _Settings.Tree_View_Font_Italic = treeViewResults.Font.Italic;
                _Settings.Tree_View_Fore_Color = treeViewResults.ForeColor.ToArgb();
                _Settings.Tree_View_Back_Color = treeViewResults.BackColor.ToArgb();

                var gridFont = Data_Grid_View_Results.DefaultCellStyle.Font ?? Data_Grid_View_Results.Font;
                _Settings.Grid_View_Font_Family = gridFont.FontFamily.Name;
                _Settings.Grid_View_Font_Size = gridFont.Size;
                _Settings.Grid_View_Font_Bold = gridFont.Bold;
                _Settings.Grid_View_Font_Italic = gridFont.Italic;
                _Settings.Grid_View_Fore_Color = Data_Grid_View_Results.DefaultCellStyle.ForeColor.ToArgb();
                _Settings.Grid_View_Back_Color = Data_Grid_View_Results.DefaultCellStyle.BackColor.ToArgb();

                _Settings.Summary_Font_Family = txtSummary.Font.FontFamily.Name;
                _Settings.Summary_Font_Size = txtSummary.Font.Size;
                _Settings.Summary_Font_Bold = txtSummary.Font.Bold;
                _Settings.Summary_Font_Italic = txtSummary.Font.Italic;
                _Settings.Summary_Fore_Color = txtSummary.ForeColor.ToArgb();
                _Settings.Summary_Back_Color = txtSummary.BackColor.ToArgb();

                _Settings.Last_Directory = txtRootDirectory.Text;

                // Ensure directory exists
                var dir = Path.GetDirectoryName(Settings_File_Path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                // Serialize and save
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_Settings, options);
                File.WriteAllText(Settings_File_Path, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        private void LoadSettings()
        {
            try
            {
                if (!File.Exists(Settings_File_Path))
                    return;

                var json = File.ReadAllText(Settings_File_Path);
                var loaded = JsonSerializer.Deserialize<Display_Settings_Class>(json);
                if (loaded == null)
                    return;

                _Settings = loaded;

                // Apply settings to controls
                ApplySettings();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
            }
        }

        private void ApplySettings()
        {
            try
            {
                // Tree View
                var treeStyle = FontStyle.Regular;
                if (_Settings.Tree_View_Font_Bold) treeStyle |= FontStyle.Bold;
                if (_Settings.Tree_View_Font_Italic) treeStyle |= FontStyle.Italic;
                treeViewResults.Font = new Font(_Settings.Tree_View_Font_Family, _Settings.Tree_View_Font_Size, treeStyle);
                treeViewResults.ForeColor = Color.FromArgb(_Settings.Tree_View_Fore_Color);
                treeViewResults.BackColor = Color.FromArgb(_Settings.Tree_View_Back_Color);
                // Grid View
                var gridStyle = FontStyle.Regular;
                if (_Settings.Grid_View_Font_Bold) gridStyle |= FontStyle.Bold;
                if (_Settings.Grid_View_Font_Italic) gridStyle |= FontStyle.Italic;
                var gridFont = new Font(_Settings.Grid_View_Font_Family, _Settings.Grid_View_Font_Size, gridStyle);
                Data_Grid_View_Results.DefaultCellStyle.Font = gridFont;
                Data_Grid_View_Results.ColumnHeadersDefaultCellStyle.Font = gridFont;
                Data_Grid_View_Results.DefaultCellStyle.ForeColor = Color.FromArgb(_Settings.Grid_View_Fore_Color);
                Data_Grid_View_Results.DefaultCellStyle.BackColor = Color.FromArgb(_Settings.Grid_View_Back_Color);
                Data_Grid_View_Results.BackgroundColor = Color.FromArgb(_Settings.Grid_View_Back_Color);
                // Summary
                var summaryStyle = FontStyle.Regular;
                if (_Settings.Summary_Font_Bold) summaryStyle |= FontStyle.Bold;
                if (_Settings.Summary_Font_Italic) summaryStyle |= FontStyle.Italic;
                txtSummary.Font = new Font(_Settings.Summary_Font_Family, _Settings.Summary_Font_Size, summaryStyle);
                txtSummary.ForeColor = Color.FromArgb(_Settings.Summary_Fore_Color);
                txtSummary.BackColor = Color.FromArgb(_Settings.Summary_Back_Color);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error applying settings: {ex.Message}");
            }
        }

        // =====================================================================
        // Menu Item Handlers
        // =====================================================================

        private void Open_Directory_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            Button_Browse_Click(sender, e);
        }

        private void Export_Json_Tool_Strip_Menu_Itm_Click(object sender, EventArgs e)
        {
            if (_Dictionary.Entries.Count == 0)
            {
                MessageBox.Show("No data to export. Please scan a directory first.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog1.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            saveFileDialog1.DefaultExt = "json";
            saveFileDialog1.FileName = "data_dictionary.json";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _Dictionary.Save_To_Json(saveFileDialog1.FileName);
                    Update_Status($"Exported to {saveFileDialog1.FileName}");
                    MessageBox.Show($"Data dictionary exported successfully to:\n{saveFileDialog1.FileName}",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting file:\n{ex.Message}",
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Export_Summary_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            if (_Dictionary.Entries.Count == 0)
            {
                MessageBox.Show("No data to export. Please scan a directory first.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.FileName = "data_dictionary_summary.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(saveFileDialog1.FileName, _Dictionary.Generate_Summary());
                    Update_Status($"Summary exported to {saveFileDialog1.FileName}");
                    MessageBox.Show($"Summary exported successfully to:\n{saveFileDialog1.FileName}",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting file:\n{ex.Message}",
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Exit_Tool_Strip_menu_Item_Claick(object sender, EventArgs e)
        {
            Close();
        }

        private void Expand_All_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            treeViewResults.BeginUpdate();
            treeViewResults.ExpandAll();
            treeViewResults.EndUpdate();

            if (treeViewResults.Nodes.Count > 0)
            {
                treeViewResults.Nodes[0].EnsureVisible();
            }
        }

        private void Collapse_All_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            treeViewResults.BeginUpdate();
            treeViewResults.CollapseAll();
            treeViewResults.EndUpdate();
        }

        private void About_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            var about_text = new StringBuilder();
            about_text.AppendLine("DATA DICTIONARY GENERATOR");
            about_text.AppendLine("Version 1.0.0");
            about_text.AppendLine();
            about_text.AppendLine("A source code analysis tool that scans C#, C, and C++");
            about_text.AppendLine("projects to generate comprehensive data dictionaries.");
            about_text.AppendLine();
            about_text.AppendLine("SUPPORTED ELEMENTS:");
            about_text.AppendLine("  C#:     Classes, Structs, Interfaces, Enums, Constants,");
            about_text.AppendLine("          Fields, Properties, Methods, Constructors,");
            about_text.AppendLine("          Events, Delegates");
            about_text.AppendLine("  C/C++:  Structs, Enums, Typedefs, #define macros,");
            about_text.AppendLine("          Constants, Functions");
            about_text.AppendLine();
            about_text.AppendLine("FEATURES:");
            about_text.AppendLine("  - Tree view grouped by file/namespace/kind");
            about_text.AppendLine("  - Sortable grid view with all entry details");
            about_text.AppendLine("  - Filter by entry type (class, method, etc.)");
            about_text.AppendLine("  - Regex search by name");
            about_text.AppendLine("  - Export to JSON or text summary");
            about_text.AppendLine("  - Double-click to open source file at line");
            about_text.AppendLine();
            about_text.AppendLine("USAGE:");
            about_text.AppendLine("  1. Select a root directory containing source files");
            about_text.AppendLine("  2. Choose file types to scan (C#, C/C++, headers)");
            about_text.AppendLine("  3. Click 'Scan Directory' to analyze the codebase");
            about_text.AppendLine("  4. Use filters and search to find specific elements");
            about_text.AppendLine("  5. Export results as JSON or summary text");

            MessageBox.Show(
                about_text.ToString(),
                "About Data Dictionary Generator",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =====================================================================
        // Options Menu Handlers
        // =====================================================================

        private void Tree_View_Font_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = treeViewResults.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                treeViewResults.Font = fontDialog1.Font;
                Update_Status($"Tree View font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt");
            }
        }

        private void Tree_View_Fore_Color_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = treeViewResults.ForeColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                treeViewResults.ForeColor = colorDialog1.Color;
                Update_Status("Tree View text color changed");
            }
        }

        private void Tree_View_Back_Color_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = treeViewResults.BackColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                treeViewResults.BackColor = colorDialog1.Color;
                Update_Status("Tree View background color changed");
            }
        }

        private void Grid_View_Font_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = Data_Grid_View_Results.DefaultCellStyle.Font ?? Data_Grid_View_Results.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                Data_Grid_View_Results.DefaultCellStyle.Font = fontDialog1.Font;
                Data_Grid_View_Results.ColumnHeadersDefaultCellStyle.Font = fontDialog1.Font;
                Update_Status($"Grid View font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt");
            }
        }

        private void Grid_View_Fore_Color_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = Data_Grid_View_Results.DefaultCellStyle.ForeColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Data_Grid_View_Results.DefaultCellStyle.ForeColor = colorDialog1.Color;
                Update_Status("Grid View text color changed");
            }
        }

        private void Grid_View_Back_Color_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = Data_Grid_View_Results.DefaultCellStyle.BackColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Data_Grid_View_Results.DefaultCellStyle.BackColor = colorDialog1.Color;
                Data_Grid_View_Results.BackgroundColor = colorDialog1.Color;
                Update_Status("Grid View background color changed");
            }
        }

        private void Summary_Font_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = txtSummary.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSummary.Font = fontDialog1.Font;
                Update_Status($"Summary font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt");
            }
        }

        private void Summary_ForeColor_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = txtSummary.ForeColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSummary.ForeColor = colorDialog1.Color;
                Update_Status("Summary text color changed");
            }
        }

        private void Summary_Back_Color_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = txtSummary.BackColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSummary.BackColor = colorDialog1.Color;
                Update_Status("Summary background color changed");
            }
        }

        private void Reset_To_Defaults_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            // Reset Tree View
            treeViewResults.Font = new Font("Consolas", 9F, FontStyle.Regular);
            treeViewResults.ForeColor = SystemColors.WindowText;
            treeViewResults.BackColor = SystemColors.Window;

            // Reset Grid View
            Data_Grid_View_Results.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F);
            Data_Grid_View_Results.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F);
            Data_Grid_View_Results.DefaultCellStyle.ForeColor = SystemColors.ControlText;
            Data_Grid_View_Results.DefaultCellStyle.BackColor = SystemColors.Window;
            Data_Grid_View_Results.BackgroundColor = SystemColors.Window;
            // Reset Summary
            txtSummary.Font = new Font("Consolas", 10F, FontStyle.Regular);
            txtSummary.ForeColor = SystemColors.WindowText;
            txtSummary.BackColor = SystemColors.Window;

            // Reset settings object to defaults
            _Settings = new Display_Settings_Class();

            Update_Status("All display settings reset to defaults");
        }

        private void Save_Settings_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            _Settings.Last_Directory = txtRootDirectory.Text;
            Save_Settings();
            Update_Status($"Settings saved to {Settings_File_Path}");
        }

        private void Auto_Save_On_Exit_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            _Settings.Auto_Save_On_Exit = autoSaveOnExitToolStripMenuItem.Checked;
            Update_Status(_Settings.Auto_Save_On_Exit ? "Auto-save on exit enabled" : "Auto-save on exit disabled");
        }

        // =====================================================================
        // Button Handlers
        // =====================================================================

        public void Button_Browse_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtRootDirectory.Text) && Directory.Exists(txtRootDirectory.Text))
            {
                folderBrowserDialog1.InitialDirectory = txtRootDirectory.Text;
            }

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtRootDirectory.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void Button_Scan_Click(object? Sender, EventArgs Args)
        {
            var root_dir = txtRootDirectory.Text.Trim();

            if (string.IsNullOrEmpty(root_dir))
            {
                MessageBox.Show("Please select a root directory to scan.",
                    "Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Directory.Exists(root_dir))
            {
                MessageBox.Show($"Directory does not exist:\n{root_dir}",
                    "Scan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Build include patterns from checkboxes
            var include_patterns = Build_Include_Patterns();
            if (include_patterns.Length == 0)
            {
                MessageBox.Show("Please select at least one file type to scan.",
                    "Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get exclude patterns from text box
            var exclude_patterns = txtExcludePatterns.Text
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p))
                .ToArray();

            // Update UI for scanning
            Button_Scan.Enabled = false;
            toolStripProgressBar1.Visible = true;
            toolStripProgressBar1.Style = ProgressBarStyle.Continuous;
            toolStripProgressBar1.Minimum = 0;
            toolStripProgressBar1.Maximum = 100;
            toolStripProgressBar1.Value = 0;
            Update_Status("Scanning...");
            Application.DoEvents();

            try
            {
                _Dictionary.Scan_Directory(root_dir, include_patterns, exclude_patterns, (current, total) =>
                {
                    if (total > 0)
                    {
                        int percent = (int)((current * 100) / total);
                        toolStripProgressBar1.Value = Math.Min(percent, 100);
                        Update_Status($"Scanning... ({current}/{total} files)");
                        Application.DoEvents();
                    }
                });
                _Current_Search_Pattern = string.Empty;
                txtSearch.Text = string.Empty;

                Apply_Filters();
                Update_All_Views();

                Update_Status($"Scan complete. Found {_Dictionary.Entries.Count} entries in {_Dictionary.Total_Files_Scanned} files.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error scanning directory:\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Scan Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Update_Status("Scan failed.");
            }
            finally
            {
                Button_Scan.Enabled = true;
                toolStripProgressBar1.Visible = false;
            }
        }

        private void Button_Search_Click(object? Sender, EventArgs Args)
        {
            _Current_Search_Pattern = txtSearch.Text.Trim();
            Apply_Filters();
            Update_All_Views();

            if (!string.IsNullOrEmpty(_Current_Search_Pattern))
            {
                Update_Status($"Search results: {_Filtered_Entries.Count} matches for '{_Current_Search_Pattern}'");
            }
        }

        private void Button_Clear_Search_Click(object? Sender, EventArgs Args)
        {
            txtSearch.Text = string.Empty;
            _Current_Search_Pattern = string.Empty;
            Apply_Filters();
            Update_All_Views();
            Update_Status($"Search cleared. Showing {_Filtered_Entries.Count} entries.");
        }

        private void Button_Select_All_Kinds_Click(object? Sender, EventArgs Args)
        {
            _Is_Updating_Kind_Filter = true;
            for (int Count = 0; Count < clbKindFilter.Items.Count; Count++)
            {
                clbKindFilter.SetItemChecked(Count, true);
            }
            _Is_Updating_Kind_Filter = false;

            Apply_Filters();
            Update_All_Views();
        }

        private void Button_Clear_All_Kinds_Click(object? Sender, EventArgs Args)
        {
            _Is_Updating_Kind_Filter = true;
            for (int Count = 0; Count < clbKindFilter.Items.Count; Count++)
            {
                clbKindFilter.SetItemChecked(Count, false);
            }
            _Is_Updating_Kind_Filter = false;

            Apply_Filters();
            Update_All_Views();
        }

        // =====================================================================
        // Filter Event Handlers
        // =====================================================================

        private void Check_File_Type_Checked_Changed(object? Sender, EventArgs Args)
        {
            // Update the include patterns text based on checkboxes
            Update_Include_Patterns_Text();
        }

        private void Clb_Kind_FilterItem_Check(object? Sender, ItemCheckEventArgs Args)
        {
            if (_Is_Updating_Kind_Filter)
                return;

            // Use BeginInvoke to handle the filter after the check state has changed
            this.BeginInvoke(new Action(() =>
            {
                Apply_Filters();
                Update_All_Views();
            }));
        }

        // =====================================================================
        // Tree View Event Handlers
        // =====================================================================

        private void Tree_View_Results_Node_Mouse_Double_Click(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is Data_Dictionary_Entry entry)
            {
                Open_File_At_Line(entry.File_Path, entry.Line_Number);
            }
        }

        // =====================================================================
        // Grid View Event Handlers
        // =====================================================================

        private void Dat_Grid_View_Results_Cell_Double_Click(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < Data_Grid_View_Results.Rows.Count)
            {
                var Row = Data_Grid_View_Results.Rows[e.RowIndex];
                var File_Cell = Row.Cells["File"].Value?.ToString();
                var Line_Cell = Row.Cells["Line"].Value;

                if (!string.IsNullOrEmpty(File_Cell) && Line_Cell is int Line_Number)
                {
                    // Resolve relative path back to absolute
                    var file_path = Path.IsPathRooted(File_Cell)
                        ? File_Cell
                        : Path.Combine(_Dictionary.Root_Directory, File_Cell);
                    Open_File_At_Line(file_path, Line_Number);
                }
            }
        }

        // =====================================================================
        // Context Menu Handlers
        // =====================================================================

        private void Copy_Name_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            var node = treeViewResults.SelectedNode;
            if (node != null)
            {
                if (node.Tag is Data_Dictionary_Entry entry)
                {
                    Clipboard.SetText(entry.Name);
                    Update_Status($"Copied name: {entry.Name}");
                }
                else
                {
                    Clipboard.SetText(node.Text);
                    Update_Status($"Copied: {node.Text}");
                }
            }
        }

        private void Copy_Full_Path_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            var node = treeViewResults.SelectedNode;
            if (node?.Tag is Data_Dictionary_Entry entry)
            {
                var path_with_line = $"{entry.File_Path}:{entry.Line_Number}";
                Clipboard.SetText(path_with_line);
                Update_Status($"Copied path: {path_with_line}");
            }
        }

        private void Open_File_Tool_Strip_Menu_Item_Click(object sender, EventArgs e)
        {
            var node = treeViewResults.SelectedNode;
            if (node?.Tag is Data_Dictionary_Entry entry)
            {
                Open_File_At_Line(entry.File_Path, entry.Line_Number);
            }
        }

        // =====================================================================
        // Key Event Handlers
        // =====================================================================

        private void Text_Search_Key_Down(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Button_Search_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // =====================================================================
        // Helper Methods
        // =====================================================================

        private string[] Build_Include_Patterns()
        {
            var patterns = new List<string>();

            if (Check_CSharp.Checked)
                patterns.Add("*.cs");
            if (Check_Cpp.Checked)
            {
                patterns.Add("*.c");
                patterns.Add("*.cpp");
            }
            if (Check_Headers.Checked)
            {
                patterns.Add("*.h");
                patterns.Add("*.hpp");
            }

            // Also add any custom patterns from text box
            var custom_patterns = txtIncludePatterns.Text
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p) && !patterns.Contains(p));

            patterns.AddRange(custom_patterns);

            return patterns.ToArray();
        }

        private void Update_Include_Patterns_Text()
        {
            var patterns = new List<string>();

            if (Check_CSharp.Checked)
                patterns.Add("*.cs");
            if (Check_Cpp.Checked)
            {
                patterns.Add("*.c");
                patterns.Add("*.cpp");
            }
            if (Check_Headers.Checked)
            {
                patterns.Add("*.h");
                patterns.Add("*.hpp");
            }

            txtIncludePatterns.Text = string.Join(", ", patterns);
        }

        private HashSet<Entry_Kind> Get_Selected_Kinds()
        {
            var kinds = new HashSet<Entry_Kind>();
            foreach (var item in clbKindFilter.CheckedItems)
            {
                if (item is Entry_Kind kind)
                {
                    kinds.Add(kind);
                }
            }
            return kinds;
        }

        private void Apply_Filters()
        {
            var selected_kinds = Get_Selected_Kinds();

            _Filtered_Entries = _Dictionary.Entries
                .Where(e => selected_kinds.Contains(e.Kind))
                .ToList();

            // Apply search filter if there's a search pattern
            if (!string.IsNullOrEmpty(_Current_Search_Pattern))
            {
                try
                {
                    var options = Check_CaseSensitive.Checked
                        ? RegexOptions.None
                        : RegexOptions.IgnoreCase;
                    var regex = new Regex(_Current_Search_Pattern, options);
                    _Filtered_Entries = _Filtered_Entries
                        .Where(e => regex.IsMatch(e.Name) || regex.IsMatch(e.Fully_Qualified_Name))
                        .ToList();
                }
                catch (ArgumentException)
                {
                    // Invalid regex pattern - fall back to simple contains
                    var comparison = Check_CaseSensitive.Checked
                        ? StringComparison.Ordinal
                        : StringComparison.OrdinalIgnoreCase;
                    _Filtered_Entries = _Filtered_Entries
                        .Where(e => e.Name.Contains(_Current_Search_Pattern, comparison) ||
                                    e.Fully_Qualified_Name.Contains(_Current_Search_Pattern, comparison))
                        .ToList();
                }
            }
        }

        private void Update_All_Views()
        {
            Update_Tree_View();
            Update_Grid_View();
            Update_Summary();
        }

        private void Update_Tree_View()
        {
            treeViewResults.BeginUpdate();
            treeViewResults.Nodes.Clear();

            // Group entries by file (filter out any with null/empty file paths)
            var entries_by_file = _Filtered_Entries
                .Where(e => !string.IsNullOrEmpty(e.File_Path))
                .GroupBy(e => e.File_Path)
                .OrderBy(g => g.Key);

            foreach (var file_group in entries_by_file)
            {
                var relative_path = Get_Relative_Path(_Dictionary.Root_Directory, file_group.Key);
                var file_node = new TreeNode(relative_path ?? file_group.Key)
                {
                    Tag = file_group.Key
                };

                // Group by namespace within file
                var entries_by_namespace = file_group
                    .GroupBy(e => string.IsNullOrEmpty(e.Namespace) ? "(global)" : e.Namespace)
                    .OrderBy(g => g.Key);

                foreach (var ns_group in entries_by_namespace)
                {
                    TreeNode parent_node;
                    if (ns_group.Key != "(global)")
                    {
                        parent_node = new TreeNode($"namespace {ns_group.Key}");
                        file_node.Nodes.Add(parent_node);
                    }
                    else
                    {
                        parent_node = file_node;
                    }

                    // Group by kind within namespace
                    var entries_by_kind = ns_group
                        .GroupBy(e => e.Kind)
                        .OrderBy(g => g.Key);

                    foreach (var kind_group in entries_by_kind)
                    {
                        foreach (var entry in kind_group.OrderBy(e => e.Name))
                        {
                            var display_text = Format_Entry_For_Tree(entry);
                            var entry_node = new TreeNode(display_text)
                            {
                                Tag = entry,
                                ToolTipText = $"{entry.File_Path}:{entry.Line_Number}"
                            };

                            // Add members as child nodes (for enums, structs with members)
                            if (entry.Members.Count > 0)
                            {
                                foreach (var member in entry.Members)
                                {
                                    var member_text = Format_Entry_For_Tree(member);
                                    var member_node = new TreeNode(member_text)
                                    {
                                        Tag = member
                                    };
                                    entry_node.Nodes.Add(member_node);
                                }
                            }

                            parent_node.Nodes.Add(entry_node);
                        }
                    }
                }

                treeViewResults.Nodes.Add(file_node);
            }

            treeViewResults.EndUpdate();
        }

        private string Format_Entry_For_Tree(Data_Dictionary_Entry entry)
        {
            if (entry == null)
                return "(null entry)";

            var sb = new StringBuilder();
            sb.Append($"[{entry.Kind}] ");

            if (!string.IsNullOrEmpty(entry.Access_Modifier))
                sb.Append($"{entry.Access_Modifier} ");

            if (!string.IsNullOrEmpty(entry.Modifiers))
                sb.Append($"{entry.Modifiers} ");

            if (entry.Kind == Entry_Kind.Method || entry.Kind == Entry_Kind.Constructor || entry.Kind == Entry_Kind.Delegate)
            {
                sb.Append(entry.Signature ?? entry.Name ?? "(unnamed)");
                if (!string.IsNullOrEmpty(entry.Data_Type) && entry.Kind != Entry_Kind.Constructor)
                    sb.Append($" : {entry.Data_Type}");
            }
            else
            {
                sb.Append(entry.Name ?? "(unnamed)");
                if (!string.IsNullOrEmpty(entry.Data_Type) && entry.Data_Type != entry.Name)
                    sb.Append($" : {entry.Data_Type}");
                if (!string.IsNullOrEmpty(entry.Value))
                    sb.Append($" = {entry.Value}");
            }

            return sb.ToString();
        }

        private void Update_Grid_View()
        {
            Data_Grid_View_Results.DataSource = null;

            var table = new DataTable();
            table.Columns.Add("Kind", typeof(string));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Type", typeof(string));
            table.Columns.Add("Value", typeof(string));
            table.Columns.Add("Access", typeof(string));
            table.Columns.Add("Namespace", typeof(string));
            table.Columns.Add("File", typeof(string));
            table.Columns.Add("Line", typeof(int));

            foreach (var entry in _Filtered_Entries.Where(e => e != null).OrderBy(e => e.Kind).ThenBy(e => e.Name ?? ""))
            {
                table.Rows.Add(
                    entry.Kind.ToString(),
                    entry.Kind == Entry_Kind.Method || entry.Kind == Entry_Kind.Constructor
                        ? (entry.Signature ?? entry.Name ?? "")
                        : (entry.Name ?? ""),
                    entry.Data_Type ?? "",
                    entry.Value ?? "",
                    entry.Access_Modifier ?? "",
                    entry.Namespace ?? "",
                    Get_Relative_Path(_Dictionary.Root_Directory, entry.File_Path) ?? "",
                    entry.Line_Number
                );
            }

            Data_Grid_View_Results.DataSource = table;

            // Set column fill weights for proportional sizing (AutoSizeColumnsMode.Fill is set in designer)
            try
            {
                if (Data_Grid_View_Results.Columns.Count > 0)
                {
                    Data_Grid_View_Results.Columns["Kind"].FillWeight = 60;
                    Data_Grid_View_Results.Columns["Name"].FillWeight = 150;
                    Data_Grid_View_Results.Columns["Type"].FillWeight = 80;
                    Data_Grid_View_Results.Columns["Value"].FillWeight = 60;
                    Data_Grid_View_Results.Columns["Access"].FillWeight = 50;
                    Data_Grid_View_Results.Columns["Namespace"].FillWeight = 100;
                    Data_Grid_View_Results.Columns["File"].FillWeight = 120;
                    Data_Grid_View_Results.Columns["Line"].FillWeight = 40;
                }
            }
            catch
            {
                // Ignore column sizing errors - AutoSizeColumnsMode.Fill will handle it
            }
        }

        private void Update_Summary()
        {
            if (_Dictionary.Entries.Count == 0)
            {
                txtSummary.Text = "No data. Scan a directory to generate a data dictionary.";
                return;
            }

            txtSummary.Text = _Dictionary.Generate_Summary();
        }

        private void Update_Status(string message)
        {
            toolStripStatusLabel1.Text = message;
            toolStripStatusLabel2.Text = _Dictionary.Entries.Count > 0
                ? $"Total: {_Dictionary.Entries.Count} | Showing: {_Filtered_Entries.Count}"
                : "";
        }

        private void Open_File_At_Line(string file_path, int line_number)
        {
            if (string.IsNullOrEmpty(file_path) || !File.Exists(file_path))
            {
                MessageBox.Show($"File not found:\n{file_path}",
                    "Open File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    Process.Start(process_info);
                    return;
                }
                catch
                {
                    // VS Code not available, try default editor
                }

                // Fall back to default application
                Process.Start(new ProcessStartInfo
                {
                    FileName = file_path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file:\n{ex.Message}",
                    "Open File", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string Get_Relative_Path(string root, string path)
        {
            if (string.IsNullOrEmpty(root) || string.IsNullOrEmpty(path))
                return path;

            try
            {
                return Path.GetRelativePath(root, path);
            }
            catch
            {
                return path;
            }
        }
    }
}

