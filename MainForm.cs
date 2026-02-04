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
    public class DisplaySettings
    {
        public string TreeViewFontFamily { get; set; } = "Consolas";
        public float TreeViewFontSize { get; set; } = 9F;
        public bool TreeViewFontBold { get; set; } = false;
        public bool TreeViewFontItalic { get; set; } = false;
        public int TreeViewForeColor { get; set; } = SystemColors.WindowText.ToArgb();
        public int TreeViewBackColor { get; set; } = SystemColors.Window.ToArgb();

        public string GridViewFontFamily { get; set; } = "Microsoft Sans Serif";
        public float GridViewFontSize { get; set; } = 8.25F;
        public bool GridViewFontBold { get; set; } = false;
        public bool GridViewFontItalic { get; set; } = false;
        public int GridViewForeColor { get; set; } = SystemColors.ControlText.ToArgb();
        public int GridViewBackColor { get; set; } = SystemColors.Window.ToArgb();

        public string SummaryFontFamily { get; set; } = "Consolas";
        public float SummaryFontSize { get; set; } = 10F;
        public bool SummaryFontBold { get; set; } = false;
        public bool SummaryFontItalic { get; set; } = false;
        public int SummaryForeColor { get; set; } = SystemColors.WindowText.ToArgb();
        public int SummaryBackColor { get; set; } = SystemColors.Window.ToArgb();

        public string LastDirectory { get; set; } = "";
        public bool AutoSaveOnExit { get; set; } = true;
    }

    public partial class MainForm : Form
    {
        private Data_Dictionary _dictionary = new Data_Dictionary();
        private List<Data_Dictionary_Entry> _filtered_entries = new List<Data_Dictionary_Entry>();
        private string _current_search_pattern = string.Empty;
        private bool _is_updating_kind_filter = false;
        private DisplaySettings _settings = new DisplaySettings();
        private static readonly string SettingsFilePath = Path.Combine(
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
            _is_updating_kind_filter = true;
            clbKindFilter.Items.Clear();
            foreach (Entry_Kind kind in Enum.GetValues(typeof(Entry_Kind)))
            {
                clbKindFilter.Items.Add(kind, true);
            }
            _is_updating_kind_filter = false;

            // Load saved settings
            LoadSettings();

            // Update auto-save checkbox from loaded settings
            autoSaveOnExitToolStripMenuItem.Checked = _settings.AutoSaveOnExit;

            // Set directory from settings or current working directory
            if (!string.IsNullOrEmpty(_settings.LastDirectory) && Directory.Exists(_settings.LastDirectory))
                txtRootDirectory.Text = _settings.LastDirectory;
            else
                txtRootDirectory.Text = Environment.CurrentDirectory;

            Update_Status("Ready. Select a directory to scan.");
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Save settings on exit if auto-save is enabled
            if (_settings.AutoSaveOnExit)
            {
                _settings.LastDirectory = txtRootDirectory.Text;
                SaveSettings();
            }
        }

        // =====================================================================
        // Settings Save/Load
        // =====================================================================

        private void SaveSettings()
        {
            try
            {
                // Capture current settings from controls
                _settings.TreeViewFontFamily = treeViewResults.Font.FontFamily.Name;
                _settings.TreeViewFontSize = treeViewResults.Font.Size;
                _settings.TreeViewFontBold = treeViewResults.Font.Bold;
                _settings.TreeViewFontItalic = treeViewResults.Font.Italic;
                _settings.TreeViewForeColor = treeViewResults.ForeColor.ToArgb();
                _settings.TreeViewBackColor = treeViewResults.BackColor.ToArgb();

                var gridFont = dataGridViewResults.DefaultCellStyle.Font ?? dataGridViewResults.Font;
                _settings.GridViewFontFamily = gridFont.FontFamily.Name;
                _settings.GridViewFontSize = gridFont.Size;
                _settings.GridViewFontBold = gridFont.Bold;
                _settings.GridViewFontItalic = gridFont.Italic;
                _settings.GridViewForeColor = dataGridViewResults.DefaultCellStyle.ForeColor.ToArgb();
                _settings.GridViewBackColor = dataGridViewResults.DefaultCellStyle.BackColor.ToArgb();

                _settings.SummaryFontFamily = txtSummary.Font.FontFamily.Name;
                _settings.SummaryFontSize = txtSummary.Font.Size;
                _settings.SummaryFontBold = txtSummary.Font.Bold;
                _settings.SummaryFontItalic = txtSummary.Font.Italic;
                _settings.SummaryForeColor = txtSummary.ForeColor.ToArgb();
                _settings.SummaryBackColor = txtSummary.BackColor.ToArgb();

                _settings.LastDirectory = txtRootDirectory.Text;

                // Ensure directory exists
                var dir = Path.GetDirectoryName(SettingsFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                // Serialize and save
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_settings, options);
                File.WriteAllText(SettingsFilePath, json);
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
                if (!File.Exists(SettingsFilePath))
                    return;

                var json = File.ReadAllText(SettingsFilePath);
                var loaded = JsonSerializer.Deserialize<DisplaySettings>(json);
                if (loaded == null)
                    return;

                _settings = loaded;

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
                if (_settings.TreeViewFontBold) treeStyle |= FontStyle.Bold;
                if (_settings.TreeViewFontItalic) treeStyle |= FontStyle.Italic;
                treeViewResults.Font = new Font(_settings.TreeViewFontFamily, _settings.TreeViewFontSize, treeStyle);
                treeViewResults.ForeColor = Color.FromArgb(_settings.TreeViewForeColor);
                treeViewResults.BackColor = Color.FromArgb(_settings.TreeViewBackColor);

                // Grid View
                var gridStyle = FontStyle.Regular;
                if (_settings.GridViewFontBold) gridStyle |= FontStyle.Bold;
                if (_settings.GridViewFontItalic) gridStyle |= FontStyle.Italic;
                var gridFont = new Font(_settings.GridViewFontFamily, _settings.GridViewFontSize, gridStyle);
                dataGridViewResults.DefaultCellStyle.Font = gridFont;
                dataGridViewResults.ColumnHeadersDefaultCellStyle.Font = gridFont;
                dataGridViewResults.DefaultCellStyle.ForeColor = Color.FromArgb(_settings.GridViewForeColor);
                dataGridViewResults.DefaultCellStyle.BackColor = Color.FromArgb(_settings.GridViewBackColor);
                dataGridViewResults.BackgroundColor = Color.FromArgb(_settings.GridViewBackColor);

                // Summary
                var summaryStyle = FontStyle.Regular;
                if (_settings.SummaryFontBold) summaryStyle |= FontStyle.Bold;
                if (_settings.SummaryFontItalic) summaryStyle |= FontStyle.Italic;
                txtSummary.Font = new Font(_settings.SummaryFontFamily, _settings.SummaryFontSize, summaryStyle);
                txtSummary.ForeColor = Color.FromArgb(_settings.SummaryForeColor);
                txtSummary.BackColor = Color.FromArgb(_settings.SummaryBackColor);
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
            if (_dictionary.Entries.Count == 0)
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
                    _dictionary.Save_To_Json(saveFileDialog1.FileName);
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
            if (_dictionary.Entries.Count == 0)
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
                    File.WriteAllText(saveFileDialog1.FileName, _dictionary.Generate_Summary());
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

        private void TreeViewFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = treeViewResults.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                treeViewResults.Font = fontDialog1.Font;
                Update_Status($"Tree View font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt");
            }
        }

        private void TreeViewForeColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = treeViewResults.ForeColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                treeViewResults.ForeColor = colorDialog1.Color;
                Update_Status("Tree View text color changed");
            }
        }

        private void TreeViewBackColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = treeViewResults.BackColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                treeViewResults.BackColor = colorDialog1.Color;
                Update_Status("Tree View background color changed");
            }
        }

        private void GridViewFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = dataGridViewResults.DefaultCellStyle.Font ?? dataGridViewResults.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                dataGridViewResults.DefaultCellStyle.Font = fontDialog1.Font;
                dataGridViewResults.ColumnHeadersDefaultCellStyle.Font = fontDialog1.Font;
                Update_Status($"Grid View font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt");
            }
        }

        private void GridViewForeColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = dataGridViewResults.DefaultCellStyle.ForeColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                dataGridViewResults.DefaultCellStyle.ForeColor = colorDialog1.Color;
                Update_Status("Grid View text color changed");
            }
        }

        private void GridViewBackColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = dataGridViewResults.DefaultCellStyle.BackColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                dataGridViewResults.DefaultCellStyle.BackColor = colorDialog1.Color;
                dataGridViewResults.BackgroundColor = colorDialog1.Color;
                Update_Status("Grid View background color changed");
            }
        }

        private void SummaryFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = txtSummary.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSummary.Font = fontDialog1.Font;
                Update_Status($"Summary font changed to {fontDialog1.Font.Name} {fontDialog1.Font.Size}pt");
            }
        }

        private void SummaryForeColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = txtSummary.ForeColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSummary.ForeColor = colorDialog1.Color;
                Update_Status("Summary text color changed");
            }
        }

        private void SummaryBackColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = txtSummary.BackColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSummary.BackColor = colorDialog1.Color;
                Update_Status("Summary background color changed");
            }
        }

        private void ResetToDefaultsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Reset Tree View
            treeViewResults.Font = new Font("Consolas", 9F, FontStyle.Regular);
            treeViewResults.ForeColor = SystemColors.WindowText;
            treeViewResults.BackColor = SystemColors.Window;

            // Reset Grid View
            dataGridViewResults.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewResults.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewResults.DefaultCellStyle.ForeColor = SystemColors.ControlText;
            dataGridViewResults.DefaultCellStyle.BackColor = SystemColors.Window;
            dataGridViewResults.BackgroundColor = SystemColors.Window;

            // Reset Summary
            txtSummary.Font = new Font("Consolas", 10F, FontStyle.Regular);
            txtSummary.ForeColor = SystemColors.WindowText;
            txtSummary.BackColor = SystemColors.Window;

            // Reset settings object to defaults
            _settings = new DisplaySettings();

            Update_Status("All display settings reset to defaults");
        }

        private void SaveSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _settings.LastDirectory = txtRootDirectory.Text;
            SaveSettings();
            Update_Status($"Settings saved to {SettingsFilePath}");
        }

        private void AutoSaveOnExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _settings.AutoSaveOnExit = autoSaveOnExitToolStripMenuItem.Checked;
            Update_Status(_settings.AutoSaveOnExit ? "Auto-save on exit enabled" : "Auto-save on exit disabled");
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
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee;
            Update_Status("Scanning...");
            Application.DoEvents();

            try
            {
                _dictionary.Scan_Directory(root_dir, include_patterns, exclude_patterns);
                _current_search_pattern = string.Empty;
                txtSearch.Text = string.Empty;

                Apply_Filters();
                Update_All_Views();

                Update_Status($"Scan complete. Found {_dictionary.Entries.Count} entries in {_dictionary.Total_Files_Scanned} files.");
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
            _current_search_pattern = txtSearch.Text.Trim();
            Apply_Filters();
            Update_All_Views();

            if (!string.IsNullOrEmpty(_current_search_pattern))
            {
                Update_Status($"Search results: {_filtered_entries.Count} matches for '{_current_search_pattern}'");
            }
        }

        private void Button_Clear_Search_Click(object? Sender, EventArgs Args)
        {
            txtSearch.Text = string.Empty;
            _current_search_pattern = string.Empty;
            Apply_Filters();
            Update_All_Views();
            Update_Status($"Search cleared. Showing {_filtered_entries.Count} entries.");
        }

        private void Button_Select_All_Kinds_Click(object? Sender, EventArgs Args)
        {
            _is_updating_kind_filter = true;
            for (int i = 0; i < clbKindFilter.Items.Count; i++)
            {
                clbKindFilter.SetItemChecked(i, true);
            }
            _is_updating_kind_filter = false;

            Apply_Filters();
            Update_All_Views();
        }

        private void Button_Clear_All_Kinds_Click(object? Sender, EventArgs Args)
        {
            _is_updating_kind_filter = true;
            for (int i = 0; i < clbKindFilter.Items.Count; i++)
            {
                clbKindFilter.SetItemChecked(i, false);
            }
            _is_updating_kind_filter = false;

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
            if (_is_updating_kind_filter)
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
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewResults.Rows.Count)
            {
                var row = dataGridViewResults.Rows[e.RowIndex];
                var file_cell = row.Cells["File"].Value?.ToString();
                var line_cell = row.Cells["Line"].Value;

                if (!string.IsNullOrEmpty(file_cell) && line_cell is int line_number)
                {
                    // Resolve relative path back to absolute
                    var file_path = Path.IsPathRooted(file_cell)
                        ? file_cell
                        : Path.Combine(_dictionary.Root_Directory, file_cell);
                    Open_File_At_Line(file_path, line_number);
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

            _filtered_entries = _dictionary.Entries
                .Where(e => selected_kinds.Contains(e.Kind))
                .ToList();

            // Apply search filter if there's a search pattern
            if (!string.IsNullOrEmpty(_current_search_pattern))
            {
                try
                {
                    var options = Check_CaseSensitive.Checked
                        ? RegexOptions.None
                        : RegexOptions.IgnoreCase;
                    var regex = new Regex(_current_search_pattern, options);
                    _filtered_entries = _filtered_entries
                        .Where(e => regex.IsMatch(e.Name) || regex.IsMatch(e.Fully_Qualified_Name))
                        .ToList();
                }
                catch (ArgumentException)
                {
                    // Invalid regex pattern - fall back to simple contains
                    var comparison = Check_CaseSensitive.Checked
                        ? StringComparison.Ordinal
                        : StringComparison.OrdinalIgnoreCase;
                    _filtered_entries = _filtered_entries
                        .Where(e => e.Name.Contains(_current_search_pattern, comparison) ||
                                    e.Fully_Qualified_Name.Contains(_current_search_pattern, comparison))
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
            var entries_by_file = _filtered_entries
                .Where(e => !string.IsNullOrEmpty(e.File_Path))
                .GroupBy(e => e.File_Path)
                .OrderBy(g => g.Key);

            foreach (var file_group in entries_by_file)
            {
                var relative_path = GetRelativePath(_dictionary.Root_Directory, file_group.Key);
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
            dataGridViewResults.DataSource = null;

            var table = new DataTable();
            table.Columns.Add("Kind", typeof(string));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Type", typeof(string));
            table.Columns.Add("Value", typeof(string));
            table.Columns.Add("Access", typeof(string));
            table.Columns.Add("Namespace", typeof(string));
            table.Columns.Add("File", typeof(string));
            table.Columns.Add("Line", typeof(int));

            foreach (var entry in _filtered_entries.Where(e => e != null).OrderBy(e => e.Kind).ThenBy(e => e.Name ?? ""))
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
                    GetRelativePath(_dictionary.Root_Directory, entry.File_Path) ?? "",
                    entry.Line_Number
                );
            }

            dataGridViewResults.DataSource = table;

            // Set column fill weights for proportional sizing (AutoSizeColumnsMode.Fill is set in designer)
            try
            {
                if (dataGridViewResults.Columns.Count > 0)
                {
                    dataGridViewResults.Columns["Kind"].FillWeight = 60;
                    dataGridViewResults.Columns["Name"].FillWeight = 150;
                    dataGridViewResults.Columns["Type"].FillWeight = 80;
                    dataGridViewResults.Columns["Value"].FillWeight = 60;
                    dataGridViewResults.Columns["Access"].FillWeight = 50;
                    dataGridViewResults.Columns["Namespace"].FillWeight = 100;
                    dataGridViewResults.Columns["File"].FillWeight = 120;
                    dataGridViewResults.Columns["Line"].FillWeight = 40;
                }
            }
            catch
            {
                // Ignore column sizing errors - AutoSizeColumnsMode.Fill will handle it
            }
        }

        private void Update_Summary()
        {
            if (_dictionary.Entries.Count == 0)
            {
                txtSummary.Text = "No data. Scan a directory to generate a data dictionary.";
                return;
            }

            txtSummary.Text = _dictionary.Generate_Summary();
        }

        private void Update_Status(string message)
        {
            toolStripStatusLabel1.Text = message;
            toolStripStatusLabel2.Text = _dictionary.Entries.Count > 0
                ? $"Total: {_dictionary.Entries.Count} | Showing: {_filtered_entries.Count}"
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

        private string GetRelativePath(string root, string path)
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

