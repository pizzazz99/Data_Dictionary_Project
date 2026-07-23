namespace Data_Dictionary_Generator
{
  partial class MainForm
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose ( bool disposing )
    {
      if ( disposing && ( components != null ) )
      {
        components.Dispose ( );
      }
      base.Dispose ( disposing );
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent ( )
    {
      components = new System.ComponentModel.Container ( );
      Check_Complexity_Filter = new CheckBox ( );
      Numeric_Min_Complexity = new NumericUpDown ( );
      menuStrip1 = new MenuStrip ( );
      fileToolStripMenuItem = new ToolStripMenuItem ( );
      openDirectoryToolStripMenuItem = new ToolStripMenuItem ( );
      toolStripSeparator1 = new ToolStripSeparator ( );
      exportJsonToolStripMenuItem = new ToolStripMenuItem ( );
      exportCsvToolStripMenuItem = new ToolStripMenuItem ( );
      exportHtmlToolStripMenuItem = new ToolStripMenuItem ( );
      exportSummaryToolStripMenuItem = new ToolStripMenuItem ( );
      toolStripSeparator7 = new ToolStripSeparator ( );
      saveScanToolStripMenuItem = new ToolStripMenuItem ( );
      loadAndCompareToolStripMenuItem = new ToolStripMenuItem ( );
      toolStripSeparator2 = new ToolStripSeparator ( );
      exitToolStripMenuItem = new ToolStripMenuItem ( );
      viewToolStripMenuItem = new ToolStripMenuItem ( );
      expandAllToolStripMenuItem = new ToolStripMenuItem ( );
      collapseAllToolStripMenuItem = new ToolStripMenuItem ( );
      optionsToolStripMenuItem = new ToolStripMenuItem ( );
      treeViewFontToolStripMenuItem = new ToolStripMenuItem ( );
      treeViewForeColorToolStripMenuItem = new ToolStripMenuItem ( );
      treeViewBackColorToolStripMenuItem = new ToolStripMenuItem ( );
      toolStripSeparator3 = new ToolStripSeparator ( );
      gridViewFontToolStripMenuItem = new ToolStripMenuItem ( );
      gridViewForeColorToolStripMenuItem = new ToolStripMenuItem ( );
      gridViewBackColorToolStripMenuItem = new ToolStripMenuItem ( );
      toolStripSeparator4 = new ToolStripSeparator ( );
      summaryFontToolStripMenuItem = new ToolStripMenuItem ( );
      summaryForeColorToolStripMenuItem = new ToolStripMenuItem ( );
      summaryBackColorToolStripMenuItem = new ToolStripMenuItem ( );
      toolStripSeparator5 = new ToolStripSeparator ( );
      resetToDefaultsToolStripMenuItem = new ToolStripMenuItem ( );
      toolStripSeparator6 = new ToolStripSeparator ( );
      saveSettingsToolStripMenuItem = new ToolStripMenuItem ( );
      autoSaveOnExitToolStripMenuItem = new ToolStripMenuItem ( );
      helpToolStripMenuItem = new ToolStripMenuItem ( );
      aboutToolStripMenuItem = new ToolStripMenuItem ( );
      emailToolStripMenuItem = new ToolStripMenuItem ( );
      openFileDialog1 = new OpenFileDialog ( );
      fontDialog1 = new FontDialog ( );
      colorDialog1 = new ColorDialog ( );
      statusStrip1 = new StatusStrip ( );
      toolStripStatusLabel1 = new ToolStripStatusLabel ( );
      toolStripProgressBar1 = new ToolStripProgressBar ( );
      toolStripStatusLabel2 = new ToolStripStatusLabel ( );
      splitContainer1 = new SplitContainer ( );
      panelLeft = new Panel ( );
      groupBoxSearch = new GroupBox ( );
      Button_ClearSearch = new Button ( );
      Button_Search = new Button ( );
      Check_CaseSensitive = new CheckBox ( );
      txtSearch = new TextBox ( );
      lblSearch = new Label ( );
      groupBoxKindFilter = new GroupBox ( );
      Button_ClearAllKinds = new Button ( );
      Button_SelectAllKinds = new Button ( );
      panelColorLegend = new Panel ( );
      clbKindFilter = new CheckedListBox ( );
      groupBoxFilters = new GroupBox ( );
      Check_Headers = new CheckBox ( );
      Check_Cpp = new CheckBox ( );
      Check_CSharp = new CheckBox ( );
      txtExcludePatterns = new TextBox ( );
      lblExcludePatterns = new Label ( );
      txtIncludePatterns = new TextBox ( );
      lblIncludePatterns = new Label ( );
      groupBoxDirectory = new GroupBox ( );
      Button_Scan = new Button ( );
      Button_Browse = new Button ( );
      txtRootDirectory = new TextBox ( );
      lblRootDirectory = new Label ( );
      panelRight = new Panel ( );
      tabControl1 = new TabControl ( );
      tabPageTree = new TabPage ( );
      treeViewResults = new TreeView ( );
      contextMenuTree = new ContextMenuStrip ( components );
      copyNameToolStripMenuItem = new ToolStripMenuItem ( );
      copyFullPathToolStripMenuItem = new ToolStripMenuItem ( );
      openFileToolStripMenuItem = new ToolStripMenuItem ( );
      treeViewImageList = new ImageList ( components );
      tabPageGrid = new TabPage ( );
      Data_Grid_View_Results = new DataGridView ( );
      tabPageSummary = new TabPage ( );
      txtSummary = new TextBox ( );
      tabPageAnalysisCharts = new TabPage ( );
      tabCallHierarchy = new TabPage ( );
      folderBrowserDialog1 = new FolderBrowserDialog ( );
      saveFileDialog1 = new SaveFileDialog ( );
      ( (System.ComponentModel.ISupportInitialize) Numeric_Min_Complexity ).BeginInit ( );
      menuStrip1.SuspendLayout ( );
      statusStrip1.SuspendLayout ( );
      ( (System.ComponentModel.ISupportInitialize) splitContainer1 ).BeginInit ( );
      splitContainer1.Panel1.SuspendLayout ( );
      splitContainer1.Panel2.SuspendLayout ( );
      splitContainer1.SuspendLayout ( );
      panelLeft.SuspendLayout ( );
      groupBoxSearch.SuspendLayout ( );
      groupBoxKindFilter.SuspendLayout ( );
      groupBoxFilters.SuspendLayout ( );
      groupBoxDirectory.SuspendLayout ( );
      panelRight.SuspendLayout ( );
      tabControl1.SuspendLayout ( );
      tabPageTree.SuspendLayout ( );
      contextMenuTree.SuspendLayout ( );
      tabPageGrid.SuspendLayout ( );
      ( (System.ComponentModel.ISupportInitialize) Data_Grid_View_Results ).BeginInit ( );
      tabPageSummary.SuspendLayout ( );
      SuspendLayout ( );
      // 
      // Check_Complexity_Filter
      // 
      Check_Complexity_Filter.AutoSize = true;
      Check_Complexity_Filter.Location = new Point ( 15, 133 );
      Check_Complexity_Filter.Name = "Check_Complexity_Filter";
      Check_Complexity_Filter.Size = new Size ( 113, 19 );
      Check_Complexity_Filter.TabIndex = 5;
      Check_Complexity_Filter.Text = "Min Complexity:";
      Check_Complexity_Filter.UseVisualStyleBackColor = true;
      Check_Complexity_Filter.CheckedChanged +=  Check_Complexity_Filter_Changed ;
      // 
      // Numeric_Min_Complexity
      // 
      Numeric_Min_Complexity.Location = new Point ( 155, 131 );
      Numeric_Min_Complexity.Minimum = new decimal ( new int [ ] { 1, 0, 0, 0 } );
      Numeric_Min_Complexity.Name = "Numeric_Min_Complexity";
      Numeric_Min_Complexity.Size = new Size ( 60, 23 );
      Numeric_Min_Complexity.TabIndex = 6;
      Numeric_Min_Complexity.Value = new decimal ( new int [ ] { 10, 0, 0, 0 } );
      Numeric_Min_Complexity.ValueChanged +=  Numeric_Min_Complexity_Changed ;
      // 
      // menuStrip1
      // 
      menuStrip1.Items.AddRange ( new ToolStripItem [ ] { fileToolStripMenuItem, viewToolStripMenuItem, optionsToolStripMenuItem, helpToolStripMenuItem, emailToolStripMenuItem } );
      menuStrip1.Location = new Point ( 0, 0 );
      menuStrip1.Name = "menuStrip1";
      menuStrip1.Padding = new Padding ( 7, 2, 0, 2 );
      menuStrip1.Size = new Size ( 1400, 24 );
      menuStrip1.TabIndex = 0;
      menuStrip1.Text = "menuStrip1";
      // 
      // fileToolStripMenuItem
      // 
      fileToolStripMenuItem.DropDownItems.AddRange ( new ToolStripItem [ ] { openDirectoryToolStripMenuItem, toolStripSeparator1, exportJsonToolStripMenuItem, exportCsvToolStripMenuItem, exportHtmlToolStripMenuItem, exportSummaryToolStripMenuItem, toolStripSeparator7, saveScanToolStripMenuItem, loadAndCompareToolStripMenuItem, toolStripSeparator2, exitToolStripMenuItem } );
      fileToolStripMenuItem.Name = "fileToolStripMenuItem";
      fileToolStripMenuItem.Size = new Size ( 37, 20 );
      fileToolStripMenuItem.Text = "&File";
      // 
      // openDirectoryToolStripMenuItem
      // 
      openDirectoryToolStripMenuItem.Name = "openDirectoryToolStripMenuItem";
      openDirectoryToolStripMenuItem.ShortcutKeys =   Keys.Control  |  Keys.O ;
      openDirectoryToolStripMenuItem.Size = new Size ( 206, 22 );
      openDirectoryToolStripMenuItem.Text = "&Open Directory...";
      openDirectoryToolStripMenuItem.Click +=  Open_Directory_Tool_Strip_Menu_Item_Click ;
      // 
      // toolStripSeparator1
      // 
      toolStripSeparator1.Name = "toolStripSeparator1";
      toolStripSeparator1.Size = new Size ( 203, 6 );
      // 
      // exportJsonToolStripMenuItem
      // 
      exportJsonToolStripMenuItem.Name = "exportJsonToolStripMenuItem";
      exportJsonToolStripMenuItem.ShortcutKeys =   Keys.Control  |  Keys.S ;
      exportJsonToolStripMenuItem.Size = new Size ( 206, 22 );
      exportJsonToolStripMenuItem.Text = "Export to &JSON...";
      exportJsonToolStripMenuItem.Click +=  Export_Json_Tool_Strip_Menu_Itm_Click ;
      // 
      // exportCsvToolStripMenuItem
      // 
      exportCsvToolStripMenuItem.Name = "exportCsvToolStripMenuItem";
      exportCsvToolStripMenuItem.Size = new Size ( 206, 22 );
      exportCsvToolStripMenuItem.Text = "Export to &CSV...";
      exportCsvToolStripMenuItem.Click +=  Export_Csv_Tool_Strip_Menu_Item_Click ;
      // 
      // exportHtmlToolStripMenuItem
      // 
      exportHtmlToolStripMenuItem.Name = "exportHtmlToolStripMenuItem";
      exportHtmlToolStripMenuItem.Size = new Size ( 206, 22 );
      exportHtmlToolStripMenuItem.Text = "Export to &HTML...";
      exportHtmlToolStripMenuItem.Click +=  Export_Html_Tool_Strip_Menu_Item_Click ;
      // 
      // exportSummaryToolStripMenuItem
      // 
      exportSummaryToolStripMenuItem.Name = "exportSummaryToolStripMenuItem";
      exportSummaryToolStripMenuItem.Size = new Size ( 206, 22 );
      exportSummaryToolStripMenuItem.Text = "Export &Summary...";
      exportSummaryToolStripMenuItem.Click +=  Export_Summary_Tool_Strip_Menu_Item_Click ;
      // 
      // toolStripSeparator7
      // 
      toolStripSeparator7.Name = "toolStripSeparator7";
      toolStripSeparator7.Size = new Size ( 203, 6 );
      // 
      // saveScanToolStripMenuItem
      // 
      saveScanToolStripMenuItem.Name = "saveScanToolStripMenuItem";
      saveScanToolStripMenuItem.Size = new Size ( 206, 22 );
      saveScanToolStripMenuItem.Text = "Save Scan for &Compare...";
      saveScanToolStripMenuItem.Click +=  Save_Scan_Tool_Strip_Menu_Item_Click ;
      // 
      // loadAndCompareToolStripMenuItem
      // 
      loadAndCompareToolStripMenuItem.Name = "loadAndCompareToolStripMenuItem";
      loadAndCompareToolStripMenuItem.Size = new Size ( 206, 22 );
      loadAndCompareToolStripMenuItem.Text = "&Load and Compare...";
      loadAndCompareToolStripMenuItem.Click +=  Load_And_Compare_Tool_Strip_Menu_Item_Click ;
      // 
      // toolStripSeparator2
      // 
      toolStripSeparator2.Name = "toolStripSeparator2";
      toolStripSeparator2.Size = new Size ( 203, 6 );
      // 
      // exitToolStripMenuItem
      // 
      exitToolStripMenuItem.Name = "exitToolStripMenuItem";
      exitToolStripMenuItem.ShortcutKeys =   Keys.Alt  |  Keys.F4 ;
      exitToolStripMenuItem.Size = new Size ( 206, 22 );
      exitToolStripMenuItem.Text = "E&xit";
      exitToolStripMenuItem.Click +=  Exit_Tool_Strip_Menu_Item_Click ;
      // 
      // viewToolStripMenuItem
      // 
      viewToolStripMenuItem.DropDownItems.AddRange ( new ToolStripItem [ ] { expandAllToolStripMenuItem, collapseAllToolStripMenuItem } );
      viewToolStripMenuItem.Name = "viewToolStripMenuItem";
      viewToolStripMenuItem.Size = new Size ( 44, 20 );
      viewToolStripMenuItem.Text = "&View";
      // 
      // expandAllToolStripMenuItem
      // 
      expandAllToolStripMenuItem.Name = "expandAllToolStripMenuItem";
      expandAllToolStripMenuItem.Size = new Size ( 136, 22 );
      expandAllToolStripMenuItem.Text = "&Expand All";
      expandAllToolStripMenuItem.Click +=  Expand_All_Tool_Strip_Menu_Item_Click ;
      // 
      // collapseAllToolStripMenuItem
      // 
      collapseAllToolStripMenuItem.Name = "collapseAllToolStripMenuItem";
      collapseAllToolStripMenuItem.Size = new Size ( 136, 22 );
      collapseAllToolStripMenuItem.Text = "&Collapse All";
      collapseAllToolStripMenuItem.Click +=  Collapse_All_Tool_Strip_Menu_Item_Click ;
      // 
      // optionsToolStripMenuItem
      // 
      optionsToolStripMenuItem.DropDownItems.AddRange ( new ToolStripItem [ ] { treeViewFontToolStripMenuItem, treeViewForeColorToolStripMenuItem, treeViewBackColorToolStripMenuItem, toolStripSeparator3, gridViewFontToolStripMenuItem, gridViewForeColorToolStripMenuItem, gridViewBackColorToolStripMenuItem, toolStripSeparator4, summaryFontToolStripMenuItem, summaryForeColorToolStripMenuItem, summaryBackColorToolStripMenuItem, toolStripSeparator5, resetToDefaultsToolStripMenuItem, toolStripSeparator6, saveSettingsToolStripMenuItem, autoSaveOnExitToolStripMenuItem } );
      optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
      optionsToolStripMenuItem.Size = new Size ( 61, 20 );
      optionsToolStripMenuItem.Text = "&Options";
      // 
      // treeViewFontToolStripMenuItem
      // 
      treeViewFontToolStripMenuItem.Name = "treeViewFontToolStripMenuItem";
      treeViewFontToolStripMenuItem.Size = new Size ( 233, 22 );
      treeViewFontToolStripMenuItem.Text = "Tree View &Font...";
      treeViewFontToolStripMenuItem.Click +=  Tree_View_Font_Tool_Strip_Menu_Item_Click ;
      // 
      // treeViewForeColorToolStripMenuItem
      // 
      treeViewForeColorToolStripMenuItem.Name = "treeViewForeColorToolStripMenuItem";
      treeViewForeColorToolStripMenuItem.Size = new Size ( 233, 22 );
      treeViewForeColorToolStripMenuItem.Text = "Tree View &Text Color...";
      treeViewForeColorToolStripMenuItem.Click +=  Tree_View_Fore_Color_Tool_Strip_Menu_Item_Click ;
      // 
      // treeViewBackColorToolStripMenuItem
      // 
      treeViewBackColorToolStripMenuItem.Name = "treeViewBackColorToolStripMenuItem";
      treeViewBackColorToolStripMenuItem.Size = new Size ( 233, 22 );
      treeViewBackColorToolStripMenuItem.Text = "Tree View &Background Color...";
      treeViewBackColorToolStripMenuItem.Click +=  Tree_View_Back_Color_Tool_Strip_Menu_Item_Click ;
      // 
      // toolStripSeparator3
      // 
      toolStripSeparator3.Name = "toolStripSeparator3";
      toolStripSeparator3.Size = new Size ( 230, 6 );
      // 
      // gridViewFontToolStripMenuItem
      // 
      gridViewFontToolStripMenuItem.Name = "gridViewFontToolStripMenuItem";
      gridViewFontToolStripMenuItem.Size = new Size ( 233, 22 );
      gridViewFontToolStripMenuItem.Text = "Grid View F&ont...";
      gridViewFontToolStripMenuItem.Click +=  Grid_View_Font_Tool_Strip_Menu_Item_Click ;
      // 
      // gridViewForeColorToolStripMenuItem
      // 
      gridViewForeColorToolStripMenuItem.Name = "gridViewForeColorToolStripMenuItem";
      gridViewForeColorToolStripMenuItem.Size = new Size ( 233, 22 );
      gridViewForeColorToolStripMenuItem.Text = "Grid View Te&xt Color...";
      gridViewForeColorToolStripMenuItem.Click +=  Grid_View_Fore_Color_Tool_Strip_Menu_Item_Click ;
      // 
      // gridViewBackColorToolStripMenuItem
      // 
      gridViewBackColorToolStripMenuItem.Name = "gridViewBackColorToolStripMenuItem";
      gridViewBackColorToolStripMenuItem.Size = new Size ( 233, 22 );
      gridViewBackColorToolStripMenuItem.Text = "Grid View Back&ground Color...";
      gridViewBackColorToolStripMenuItem.Click +=  Grid_View_Back_Color_Tool_Strip_Menu_Item_Click ;
      // 
      // toolStripSeparator4
      // 
      toolStripSeparator4.Name = "toolStripSeparator4";
      toolStripSeparator4.Size = new Size ( 230, 6 );
      // 
      // summaryFontToolStripMenuItem
      // 
      summaryFontToolStripMenuItem.Name = "summaryFontToolStripMenuItem";
      summaryFontToolStripMenuItem.Size = new Size ( 233, 22 );
      summaryFontToolStripMenuItem.Text = "Summary Fo&nt...";
      summaryFontToolStripMenuItem.Click +=  Summary_Font_Tool_Strip_Menu_Item_Click ;
      // 
      // summaryForeColorToolStripMenuItem
      // 
      summaryForeColorToolStripMenuItem.Name = "summaryForeColorToolStripMenuItem";
      summaryForeColorToolStripMenuItem.Size = new Size ( 233, 22 );
      summaryForeColorToolStripMenuItem.Text = "Summary Text Co&lor...";
      summaryForeColorToolStripMenuItem.Click +=  Summary_ForeColor_Tool_Strip_Menu_Item_Click ;
      // 
      // summaryBackColorToolStripMenuItem
      // 
      summaryBackColorToolStripMenuItem.Name = "summaryBackColorToolStripMenuItem";
      summaryBackColorToolStripMenuItem.Size = new Size ( 233, 22 );
      summaryBackColorToolStripMenuItem.Text = "Summary Bac&kground Color...";
      summaryBackColorToolStripMenuItem.Click +=  Summary_Back_Color_Tool_Strip_Menu_Item_Click ;
      // 
      // toolStripSeparator5
      // 
      toolStripSeparator5.Name = "toolStripSeparator5";
      toolStripSeparator5.Size = new Size ( 230, 6 );
      // 
      // resetToDefaultsToolStripMenuItem
      // 
      resetToDefaultsToolStripMenuItem.Name = "resetToDefaultsToolStripMenuItem";
      resetToDefaultsToolStripMenuItem.Size = new Size ( 233, 22 );
      resetToDefaultsToolStripMenuItem.Text = "&Reset to Defaults";
      resetToDefaultsToolStripMenuItem.Click +=  Reset_To_Defaults_Tool_Strip_Menu_Item_Click ;
      // 
      // toolStripSeparator6
      // 
      toolStripSeparator6.Name = "toolStripSeparator6";
      toolStripSeparator6.Size = new Size ( 230, 6 );
      // 
      // saveSettingsToolStripMenuItem
      // 
      saveSettingsToolStripMenuItem.Name = "saveSettingsToolStripMenuItem";
      saveSettingsToolStripMenuItem.Size = new Size ( 233, 22 );
      saveSettingsToolStripMenuItem.Text = "&Save Settings Now";
      saveSettingsToolStripMenuItem.Click +=  Save_Settings_Tool_Strip_Menu_Item_Click ;
      // 
      // autoSaveOnExitToolStripMenuItem
      // 
      autoSaveOnExitToolStripMenuItem.Checked = true;
      autoSaveOnExitToolStripMenuItem.CheckOnClick = true;
      autoSaveOnExitToolStripMenuItem.CheckState = CheckState.Checked;
      autoSaveOnExitToolStripMenuItem.Name = "autoSaveOnExitToolStripMenuItem";
      autoSaveOnExitToolStripMenuItem.Size = new Size ( 233, 22 );
      autoSaveOnExitToolStripMenuItem.Text = "&Auto-Save on Exit";
      autoSaveOnExitToolStripMenuItem.Click +=  Auto_Save_On_Exit_Tool_Strip_Menu_Item_Click ;
      // 
      // helpToolStripMenuItem
      // 
      helpToolStripMenuItem.DropDownItems.AddRange ( new ToolStripItem [ ] { aboutToolStripMenuItem } );
      helpToolStripMenuItem.Name = "helpToolStripMenuItem";
      helpToolStripMenuItem.Size = new Size ( 44, 20 );
      helpToolStripMenuItem.Text = "&Help";
     
      // 
      // aboutToolStripMenuItem
      // 
      aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
      aboutToolStripMenuItem.Size = new Size ( 180, 22 );
      aboutToolStripMenuItem.Text = "&About";
      aboutToolStripMenuItem.Click +=  About_Tool_Strip_Menu_Item_Click ;
      // 
      // emailToolStripMenuItem
      // 
      emailToolStripMenuItem.Name = "emailToolStripMenuItem";
      emailToolStripMenuItem.Size = new Size ( 48, 20 );
      emailToolStripMenuItem.Text = "Email";
      emailToolStripMenuItem.Click +=  emailToolStripMenuItem_Click ;
      // 
      // openFileDialog1
      // 
      openFileDialog1.DefaultExt = "json";
      openFileDialog1.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
      openFileDialog1.Title = "Load Saved Scan";
      // 
      // colorDialog1
      // 
      colorDialog1.AnyColor = true;
      colorDialog1.FullOpen = true;
      // 
      // statusStrip1
      // 
      statusStrip1.Items.AddRange ( new ToolStripItem [ ] { toolStripStatusLabel1, toolStripProgressBar1, toolStripStatusLabel2 } );
      statusStrip1.Location = new Point ( 0, 783 );
      statusStrip1.Name = "statusStrip1";
      statusStrip1.Padding = new Padding ( 1, 0, 19, 0 );
      statusStrip1.Size = new Size ( 1400, 25 );
      statusStrip1.TabIndex = 1;
      statusStrip1.Text = "statusStrip1";
      // 
      // toolStripStatusLabel1
      // 
      toolStripStatusLabel1.Font = new Font ( "Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point,  0 );
      toolStripStatusLabel1.Name = "toolStripStatusLabel1";
      toolStripStatusLabel1.Size = new Size ( 50, 20 );
      toolStripStatusLabel1.Text = "Ready";
      // 
      // toolStripProgressBar1
      // 
      toolStripProgressBar1.Name = "toolStripProgressBar1";
      toolStripProgressBar1.Size = new Size ( 233, 35 );
      toolStripProgressBar1.Visible = false;
      // 
      // toolStripStatusLabel2
      // 
      toolStripStatusLabel2.Font = new Font ( "Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point,  0 );
      toolStripStatusLabel2.Name = "toolStripStatusLabel2";
      toolStripStatusLabel2.Size = new Size ( 1330, 20 );
      toolStripStatusLabel2.Spring = true;
      toolStripStatusLabel2.TextAlign = ContentAlignment.MiddleRight;
      // 
      // splitContainer1
      // 
      splitContainer1.Dock = DockStyle.Fill;
      splitContainer1.Location = new Point ( 0, 24 );
      splitContainer1.Margin = new Padding ( 4, 3, 4, 3 );
      splitContainer1.Name = "splitContainer1";
      // 
      // splitContainer1.Panel1
      // 
      splitContainer1.Panel1.Controls.Add ( panelLeft );
      // 
      // splitContainer1.Panel2
      // 
      splitContainer1.Panel2.Controls.Add ( panelRight );
      splitContainer1.Size = new Size ( 1400, 759 );
      splitContainer1.SplitterDistance = 373;
      splitContainer1.SplitterWidth = 5;
      splitContainer1.TabIndex = 2;
      // 
      // panelLeft
      // 
      panelLeft.AutoScroll = true;
      panelLeft.Controls.Add ( groupBoxSearch );
      panelLeft.Controls.Add ( groupBoxKindFilter );
      panelLeft.Controls.Add ( groupBoxFilters );
      panelLeft.Controls.Add ( groupBoxDirectory );
      panelLeft.Dock = DockStyle.Fill;
      panelLeft.Location = new Point ( 0, 0 );
      panelLeft.Margin = new Padding ( 4, 3, 4, 3 );
      panelLeft.Name = "panelLeft";
      panelLeft.Padding = new Padding ( 6 );
      panelLeft.Size = new Size ( 373, 759 );
      panelLeft.TabIndex = 0;
      // 
      // groupBoxSearch
      // 
      groupBoxSearch.Controls.Add ( Button_ClearSearch );
      groupBoxSearch.Controls.Add ( Button_Search );
      groupBoxSearch.Controls.Add ( Check_CaseSensitive );
      groupBoxSearch.Controls.Add ( txtSearch );
      groupBoxSearch.Controls.Add ( lblSearch );
      groupBoxSearch.Controls.Add ( Check_Complexity_Filter );
      groupBoxSearch.Controls.Add ( Numeric_Min_Complexity );
      groupBoxSearch.Dock = DockStyle.Top;
      groupBoxSearch.Location = new Point ( 6, 612 );
      groupBoxSearch.Margin = new Padding ( 4, 3, 4, 3 );
      groupBoxSearch.Name = "groupBoxSearch";
      groupBoxSearch.Padding = new Padding ( 9 );
      groupBoxSearch.Size = new Size ( 344, 168 );
      groupBoxSearch.TabIndex = 3;
      groupBoxSearch.TabStop = false;
      groupBoxSearch.Text = "Search";
      // 
      // Button_ClearSearch
      // 
      Button_ClearSearch.Location = new Point ( 263, 98 );
      Button_ClearSearch.Margin = new Padding ( 4, 3, 4, 3 );
      Button_ClearSearch.Name = "Button_ClearSearch";
      Button_ClearSearch.Size = new Size ( 88, 27 );
      Button_ClearSearch.TabIndex = 4;
      Button_ClearSearch.Text = "Clear";
      Button_ClearSearch.UseVisualStyleBackColor = true;
      Button_ClearSearch.Click +=  Button_Clear_Search_Click ;
      // 
      // Button_Search
      // 
      Button_Search.Location = new Point ( 165, 98 );
      Button_Search.Margin = new Padding ( 4, 3, 4, 3 );
      Button_Search.Name = "Button_Search";
      Button_Search.Size = new Size ( 88, 27 );
      Button_Search.TabIndex = 3;
      Button_Search.Text = "Search";
      Button_Search.UseVisualStyleBackColor = true;
      Button_Search.Click +=  Button_Search_Click ;
      // 
      // Check_CaseSensitive
      // 
      Check_CaseSensitive.AutoSize = true;
      Check_CaseSensitive.Location = new Point ( 18, 103 );
      Check_CaseSensitive.Margin = new Padding ( 4, 3, 4, 3 );
      Check_CaseSensitive.Name = "Check_CaseSensitive";
      Check_CaseSensitive.Size = new Size ( 100, 19 );
      Check_CaseSensitive.TabIndex = 2;
      Check_CaseSensitive.Text = "Case Sensitive";
      Check_CaseSensitive.UseVisualStyleBackColor = true;
      // 
      // txtSearch
      // 
      txtSearch.Anchor =    AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
      txtSearch.Location = new Point ( 15, 73 );
      txtSearch.Margin = new Padding ( 4, 3, 4, 3 );
      txtSearch.Name = "txtSearch";
      txtSearch.Size = new Size ( 318, 23 );
      txtSearch.TabIndex = 1;
      txtSearch.KeyDown +=  Text_Search_Key_Down ;
      // 
      // lblSearch
      // 
      lblSearch.AutoSize = true;
      lblSearch.Location = new Point ( 15, 54 );
      lblSearch.Margin = new Padding ( 4, 0, 4, 0 );
      lblSearch.Name = "lblSearch";
      lblSearch.Size = new Size ( 135, 15 );
      lblSearch.TabIndex = 0;
      lblSearch.Text = "Search by Name (regex):";
      // 
      // groupBoxKindFilter
      // 
      groupBoxKindFilter.Controls.Add ( Button_ClearAllKinds );
      groupBoxKindFilter.Controls.Add ( Button_SelectAllKinds );
      groupBoxKindFilter.Controls.Add ( panelColorLegend );
      groupBoxKindFilter.Controls.Add ( clbKindFilter );
      groupBoxKindFilter.Dock = DockStyle.Top;
      groupBoxKindFilter.Location = new Point ( 6, 312 );
      groupBoxKindFilter.Margin = new Padding ( 4, 3, 4, 3 );
      groupBoxKindFilter.Name = "groupBoxKindFilter";
      groupBoxKindFilter.Padding = new Padding ( 9 );
      groupBoxKindFilter.Size = new Size ( 344, 300 );
      groupBoxKindFilter.TabIndex = 2;
      groupBoxKindFilter.TabStop = false;
      groupBoxKindFilter.Text = "Show Entry Types";
      // 
      // Button_ClearAllKinds
      // 
      Button_ClearAllKinds.Anchor =   AnchorStyles.Bottom  |  AnchorStyles.Left ;
      Button_ClearAllKinds.Location = new Point ( 107, 263 );
      Button_ClearAllKinds.Margin = new Padding ( 4, 3, 4, 3 );
      Button_ClearAllKinds.Name = "Button_ClearAllKinds";
      Button_ClearAllKinds.Size = new Size ( 88, 27 );
      Button_ClearAllKinds.TabIndex = 2;
      Button_ClearAllKinds.Text = "Clear All";
      Button_ClearAllKinds.UseVisualStyleBackColor = true;
      Button_ClearAllKinds.Click +=  Button_Clear_All_Kinds_Click ;
      // 
      // Button_SelectAllKinds
      // 
      Button_SelectAllKinds.Anchor =   AnchorStyles.Bottom  |  AnchorStyles.Left ;
      Button_SelectAllKinds.Location = new Point ( 13, 263 );
      Button_SelectAllKinds.Margin = new Padding ( 4, 3, 4, 3 );
      Button_SelectAllKinds.Name = "Button_SelectAllKinds";
      Button_SelectAllKinds.Size = new Size ( 88, 27 );
      Button_SelectAllKinds.TabIndex = 1;
      Button_SelectAllKinds.Text = "Select All";
      Button_SelectAllKinds.UseVisualStyleBackColor = true;
      Button_SelectAllKinds.Click +=  Button_Select_All_Kinds_Click ;
      // 
      // panelColorLegend
      // 
      panelColorLegend.Anchor =     AnchorStyles.Top  |  AnchorStyles.Bottom   |  AnchorStyles.Left   |  AnchorStyles.Right ;
      panelColorLegend.BorderStyle = BorderStyle.FixedSingle;
      panelColorLegend.Location = new Point ( 212, 23 );
      panelColorLegend.Margin = new Padding ( 4, 3, 4, 3 );
      panelColorLegend.Name = "panelColorLegend";
      panelColorLegend.Size = new Size ( 132, 238 );
      panelColorLegend.TabIndex = 3;
      // 
      // clbKindFilter
      // 
      clbKindFilter.Anchor =    AnchorStyles.Top  |  AnchorStyles.Bottom   |  AnchorStyles.Left ;
      clbKindFilter.CheckOnClick = true;
      clbKindFilter.FormattingEnabled = true;
      clbKindFilter.Location = new Point ( 13, 23 );
      clbKindFilter.Margin = new Padding ( 4, 3, 4, 3 );
      clbKindFilter.Name = "clbKindFilter";
      clbKindFilter.Size = new Size ( 192, 238 );
      clbKindFilter.TabIndex = 0;
      clbKindFilter.ItemCheck +=  Clb_Kind_FilterItem_Check ;
      // 
      // groupBoxFilters
      // 
      groupBoxFilters.Controls.Add ( Check_Headers );
      groupBoxFilters.Controls.Add ( Check_Cpp );
      groupBoxFilters.Controls.Add ( Check_CSharp );
      groupBoxFilters.Controls.Add ( txtExcludePatterns );
      groupBoxFilters.Controls.Add ( lblExcludePatterns );
      groupBoxFilters.Controls.Add ( txtIncludePatterns );
      groupBoxFilters.Controls.Add ( lblIncludePatterns );
      groupBoxFilters.Dock = DockStyle.Top;
      groupBoxFilters.Location = new Point ( 6, 133 );
      groupBoxFilters.Margin = new Padding ( 4, 3, 4, 3 );
      groupBoxFilters.Name = "groupBoxFilters";
      groupBoxFilters.Padding = new Padding ( 9 );
      groupBoxFilters.Size = new Size ( 344, 179 );
      groupBoxFilters.TabIndex = 1;
      groupBoxFilters.TabStop = false;
      groupBoxFilters.Text = "File Filters";
      // 
      // Check_Headers
      // 
      Check_Headers.AutoSize = true;
      Check_Headers.Checked = true;
      Check_Headers.CheckState = CheckState.Checked;
      Check_Headers.Location = new Point ( 134, 127 );
      Check_Headers.Margin = new Padding ( 4, 3, 4, 3 );
      Check_Headers.Name = "Check_Headers";
      Check_Headers.Size = new Size ( 119, 19 );
      Check_Headers.TabIndex = 6;
      Check_Headers.Text = "Headers (.h/.hpp)";
      Check_Headers.UseVisualStyleBackColor = true;
      Check_Headers.CheckedChanged +=  Check_File_Type_Checked_Changed ;
      // 
      // Check_Cpp
      // 
      Check_Cpp.AutoSize = true;
      Check_Cpp.Checked = true;
      Check_Cpp.CheckState = CheckState.Checked;
      Check_Cpp.Location = new Point ( 15, 148 );
      Check_Cpp.Margin = new Padding ( 4, 3, 4, 3 );
      Check_Cpp.Name = "Check_Cpp";
      Check_Cpp.Size = new Size ( 111, 19 );
      Check_Cpp.TabIndex = 5;
      Check_Cpp.Text = "C/C++ (.c/.cpp)";
      Check_Cpp.UseVisualStyleBackColor = true;
      Check_Cpp.CheckedChanged +=  Check_File_Type_Checked_Changed ;
      // 
      // Check_CSharp
      // 
      Check_CSharp.AutoSize = true;
      Check_CSharp.Checked = true;
      Check_CSharp.CheckState = CheckState.Checked;
      Check_CSharp.Location = new Point ( 16, 127 );
      Check_CSharp.Margin = new Padding ( 4, 3, 4, 3 );
      Check_CSharp.Name = "Check_CSharp";
      Check_CSharp.Size = new Size ( 66, 19 );
      Check_CSharp.TabIndex = 4;
      Check_CSharp.Text = "C# (.cs)";
      Check_CSharp.UseVisualStyleBackColor = true;
      Check_CSharp.CheckedChanged +=  Check_File_Type_Checked_Changed ;
      // 
      // txtExcludePatterns
      // 
      txtExcludePatterns.Anchor =    AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
      txtExcludePatterns.Location = new Point ( 13, 90 );
      txtExcludePatterns.Margin = new Padding ( 4, 3, 4, 3 );
      txtExcludePatterns.Name = "txtExcludePatterns";
      txtExcludePatterns.Size = new Size ( 318, 23 );
      txtExcludePatterns.TabIndex = 3;
      txtExcludePatterns.Text = "bin, obj, .git, .vs, node_modules, .history";
      // 
      // lblExcludePatterns
      // 
      lblExcludePatterns.AutoSize = true;
      lblExcludePatterns.Location = new Point ( 13, 72 );
      lblExcludePatterns.Margin = new Padding ( 4, 0, 4, 0 );
      lblExcludePatterns.Name = "lblExcludePatterns";
      lblExcludePatterns.Size = new Size ( 146, 15 );
      lblExcludePatterns.TabIndex = 2;
      lblExcludePatterns.Text = "Exclude Dirs (comma sep):";
      // 
      // txtIncludePatterns
      // 
      txtIncludePatterns.Anchor =    AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
      txtIncludePatterns.Location = new Point ( 13, 42 );
      txtIncludePatterns.Margin = new Padding ( 4, 3, 4, 3 );
      txtIncludePatterns.Name = "txtIncludePatterns";
      txtIncludePatterns.Size = new Size ( 318, 23 );
      txtIncludePatterns.TabIndex = 1;
      txtIncludePatterns.Text = "*.cs, *.c, *.cpp, *.h, *.hpp";
      // 
      // lblIncludePatterns
      // 
      lblIncludePatterns.AutoSize = true;
      lblIncludePatterns.Location = new Point ( 13, 23 );
      lblIncludePatterns.Margin = new Padding ( 4, 0, 4, 0 );
      lblIncludePatterns.Name = "lblIncludePatterns";
      lblIncludePatterns.Size = new Size ( 147, 15 );
      lblIncludePatterns.TabIndex = 0;
      lblIncludePatterns.Text = "Include Patterns (comma):";
      // 
      // groupBoxDirectory
      // 
      groupBoxDirectory.Controls.Add ( Button_Scan );
      groupBoxDirectory.Controls.Add ( Button_Browse );
      groupBoxDirectory.Controls.Add ( txtRootDirectory );
      groupBoxDirectory.Controls.Add ( lblRootDirectory );
      groupBoxDirectory.Dock = DockStyle.Top;
      groupBoxDirectory.Location = new Point ( 6, 6 );
      groupBoxDirectory.Margin = new Padding ( 4, 3, 4, 3 );
      groupBoxDirectory.Name = "groupBoxDirectory";
      groupBoxDirectory.Padding = new Padding ( 9 );
      groupBoxDirectory.Size = new Size ( 344, 127 );
      groupBoxDirectory.TabIndex = 0;
      groupBoxDirectory.TabStop = false;
      groupBoxDirectory.Text = "Source Directory";
      // 
      // Button_Scan
      // 
      Button_Scan.Anchor =    AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
      Button_Scan.Font = new Font ( "Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point,  0 );
      Button_Scan.Location = new Point ( 13, 81 );
      Button_Scan.Margin = new Padding ( 4, 3, 4, 3 );
      Button_Scan.Name = "Button_Scan";
      Button_Scan.Size = new Size ( 318, 35 );
      Button_Scan.TabIndex = 3;
      Button_Scan.Text = "Scan Directory";
      Button_Scan.UseVisualStyleBackColor = true;
      Button_Scan.Click +=  Button_Scan_Click ;
      // 
      // Button_Browse
      // 
      Button_Browse.Anchor =   AnchorStyles.Top  |  AnchorStyles.Right ;
      Button_Browse.Location = new Point ( 294, 44 );
      Button_Browse.Margin = new Padding ( 4, 3, 4, 3 );
      Button_Browse.Name = "Button_Browse";
      Button_Browse.Size = new Size ( 37, 27 );
      Button_Browse.TabIndex = 2;
      Button_Browse.Text = "...";
      Button_Browse.UseVisualStyleBackColor = true;
      Button_Browse.Click +=  Button_Browse_Click ;
      // 
      // txtRootDirectory
      // 
      txtRootDirectory.Anchor =    AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
      txtRootDirectory.Location = new Point ( 13, 46 );
      txtRootDirectory.Margin = new Padding ( 4, 3, 4, 3 );
      txtRootDirectory.Name = "txtRootDirectory";
      txtRootDirectory.Size = new Size ( 273, 23 );
      txtRootDirectory.TabIndex = 1;
      // 
      // lblRootDirectory
      // 
      lblRootDirectory.AutoSize = true;
      lblRootDirectory.Location = new Point ( 13, 28 );
      lblRootDirectory.Margin = new Padding ( 4, 0, 4, 0 );
      lblRootDirectory.Name = "lblRootDirectory";
      lblRootDirectory.Size = new Size ( 86, 15 );
      lblRootDirectory.TabIndex = 0;
      lblRootDirectory.Text = "Root Directory:";
      // 
      // panelRight
      // 
      panelRight.Controls.Add ( tabControl1 );
      panelRight.Dock = DockStyle.Fill;
      panelRight.Location = new Point ( 0, 0 );
      panelRight.Margin = new Padding ( 4, 3, 4, 3 );
      panelRight.Name = "panelRight";
      panelRight.Padding = new Padding ( 6 );
      panelRight.Size = new Size ( 1022, 759 );
      panelRight.TabIndex = 0;
      // 
      // tabControl1
      // 
      tabControl1.Controls.Add ( tabPageTree );
      tabControl1.Controls.Add ( tabPageGrid );
      tabControl1.Controls.Add ( tabPageSummary );
      tabControl1.Controls.Add ( tabPageAnalysisCharts );
      tabControl1.Controls.Add ( tabCallHierarchy );
      tabControl1.Dock = DockStyle.Fill;
      tabControl1.Location = new Point ( 6, 6 );
      tabControl1.Margin = new Padding ( 4, 3, 4, 3 );
      tabControl1.Name = "tabControl1";
      tabControl1.SelectedIndex = 0;
      tabControl1.Size = new Size ( 1010, 747 );
      tabControl1.TabIndex = 0;
      // 
      // tabPageTree
      // 
      tabPageTree.Controls.Add ( treeViewResults );
      tabPageTree.Location = new Point ( 4, 24 );
      tabPageTree.Margin = new Padding ( 4, 3, 4, 3 );
      tabPageTree.Name = "tabPageTree";
      tabPageTree.Padding = new Padding ( 4, 3, 4, 3 );
      tabPageTree.Size = new Size ( 1002, 719 );
      tabPageTree.TabIndex = 0;
      tabPageTree.Text = "Tree View";
      tabPageTree.UseVisualStyleBackColor = true;
      // 
      // treeViewResults
      // 
      treeViewResults.ContextMenuStrip = contextMenuTree;
      treeViewResults.Dock = DockStyle.Fill;
      treeViewResults.Font = new Font ( "Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point,  0 );
      treeViewResults.ImageIndex = 0;
      treeViewResults.ImageList = treeViewImageList;
      treeViewResults.Location = new Point ( 4, 3 );
      treeViewResults.Margin = new Padding ( 4, 3, 4, 3 );
      treeViewResults.Name = "treeViewResults";
      treeViewResults.SelectedImageIndex = 0;
      treeViewResults.Size = new Size ( 994, 713 );
      treeViewResults.TabIndex = 0;
      treeViewResults.NodeMouseDoubleClick +=  Tree_View_Results_Node_Mouse_Double_Click ;
      // 
      // contextMenuTree
      // 
      contextMenuTree.Items.AddRange ( new ToolStripItem [ ] { copyNameToolStripMenuItem, copyFullPathToolStripMenuItem, openFileToolStripMenuItem } );
      contextMenuTree.Name = "contextMenuTree";
      contextMenuTree.Size = new Size ( 151, 70 );
      // 
      // copyNameToolStripMenuItem
      // 
      copyNameToolStripMenuItem.Name = "copyNameToolStripMenuItem";
      copyNameToolStripMenuItem.Size = new Size ( 150, 22 );
      copyNameToolStripMenuItem.Text = "Copy Name";
      copyNameToolStripMenuItem.Click +=  Copy_Name_Tool_Strip_Menu_Item_Click ;
      // 
      // copyFullPathToolStripMenuItem
      // 
      copyFullPathToolStripMenuItem.Name = "copyFullPathToolStripMenuItem";
      copyFullPathToolStripMenuItem.Size = new Size ( 150, 22 );
      copyFullPathToolStripMenuItem.Text = "Copy File Path";
      copyFullPathToolStripMenuItem.Click +=  Copy_Full_Path_Tool_Strip_Menu_Item_Click ;
      // 
      // openFileToolStripMenuItem
      // 
      openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
      openFileToolStripMenuItem.Size = new Size ( 150, 22 );
      openFileToolStripMenuItem.Text = "Open in Editor";
      openFileToolStripMenuItem.Click +=  Open_File_Tool_Strip_Menu_Item_Click ;
      // 
      // treeViewImageList
      // 
      treeViewImageList.ColorDepth = ColorDepth.Depth32Bit;
      treeViewImageList.ImageSize = new Size ( 16, 16 );
      treeViewImageList.TransparentColor = Color.Transparent;
      // 
      // tabPageGrid
      // 
      tabPageGrid.Controls.Add ( Data_Grid_View_Results );
      tabPageGrid.Location = new Point ( 4, 24 );
      tabPageGrid.Margin = new Padding ( 4, 3, 4, 3 );
      tabPageGrid.Name = "tabPageGrid";
      tabPageGrid.Padding = new Padding ( 4, 3, 4, 3 );
      tabPageGrid.Size = new Size ( 1002, 719 );
      tabPageGrid.TabIndex = 1;
      tabPageGrid.Text = "Grid View";
      tabPageGrid.UseVisualStyleBackColor = true;
      // 
      // Data_Grid_View_Results
      // 
      Data_Grid_View_Results.AllowUserToAddRows = false;
      Data_Grid_View_Results.AllowUserToDeleteRows = false;
      Data_Grid_View_Results.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
      Data_Grid_View_Results.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      Data_Grid_View_Results.Dock = DockStyle.Fill;
      Data_Grid_View_Results.Location = new Point ( 4, 3 );
      Data_Grid_View_Results.Margin = new Padding ( 4, 3, 4, 3 );
      Data_Grid_View_Results.Name = "Data_Grid_View_Results";
      Data_Grid_View_Results.ReadOnly = true;
      Data_Grid_View_Results.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
      Data_Grid_View_Results.Size = new Size ( 994, 713 );
      Data_Grid_View_Results.TabIndex = 0;
      Data_Grid_View_Results.CellDoubleClick +=  Dat_Grid_View_Results_Cell_Double_Click ;
      // 
      // tabPageSummary
      // 
      tabPageSummary.Controls.Add ( txtSummary );
      tabPageSummary.Location = new Point ( 4, 24 );
      tabPageSummary.Margin = new Padding ( 4, 3, 4, 3 );
      tabPageSummary.Name = "tabPageSummary";
      tabPageSummary.Padding = new Padding ( 4, 3, 4, 3 );
      tabPageSummary.Size = new Size ( 1002, 719 );
      tabPageSummary.TabIndex = 2;
      tabPageSummary.Text = "Summary";
      tabPageSummary.UseVisualStyleBackColor = true;
      // 
      // txtSummary
      // 
      txtSummary.Dock = DockStyle.Fill;
      txtSummary.Font = new Font ( "Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point,  0 );
      txtSummary.Location = new Point ( 4, 3 );
      txtSummary.Margin = new Padding ( 4, 3, 4, 3 );
      txtSummary.Multiline = true;
      txtSummary.Name = "txtSummary";
      txtSummary.ReadOnly = true;
      txtSummary.ScrollBars = ScrollBars.Both;
      txtSummary.Size = new Size ( 994, 713 );
      txtSummary.TabIndex = 0;
      txtSummary.WordWrap = false;
      // 
      // tabPageAnalysisCharts
      // 
      tabPageAnalysisCharts.Location = new Point ( 4, 24 );
      tabPageAnalysisCharts.Name = "tabPageAnalysisCharts";
      tabPageAnalysisCharts.Size = new Size ( 1002, 719 );
      tabPageAnalysisCharts.TabIndex = 3;
      tabPageAnalysisCharts.Text = "Analysis Charts";
      tabPageAnalysisCharts.UseVisualStyleBackColor = true;
      // 
      // tabCallHierarchy
      // 
      tabCallHierarchy.Location = new Point ( 4, 24 );
      tabCallHierarchy.Name = "tabCallHierarchy";
      tabCallHierarchy.Size = new Size ( 1002, 719 );
      tabCallHierarchy.TabIndex = 4;
      tabCallHierarchy.Text = "Call Hierarchy";
      tabCallHierarchy.UseVisualStyleBackColor = true;
      // 
      // folderBrowserDialog1
      // 
      folderBrowserDialog1.Description = "Select the root directory to scan for source files";
      folderBrowserDialog1.ShowNewFolderButton = false;
      // 
      // saveFileDialog1
      // 
      saveFileDialog1.DefaultExt = "json";
      saveFileDialog1.Filter = "JSON files (*.json)|*.json|Text files (*.txt)|*.txt|All files (*.*)|*.*";
      saveFileDialog1.Title = "Export Data Dictionary";
      // 
      // MainForm
      // 
      AutoScaleDimensions = new SizeF ( 7F, 15F );
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size ( 1400, 808 );
      Controls.Add ( splitContainer1 );
      Controls.Add ( statusStrip1 );
      Controls.Add ( menuStrip1 );
      MainMenuStrip = menuStrip1;
      Margin = new Padding ( 4, 3, 4, 3 );
      MinimumSize = new Size ( 931, 686 );
      Name = "MainForm";
      StartPosition = FormStartPosition.CenterScreen;
      Text = "Data Dictionary Generator";
      FormClosing +=  MainForm_FormClosing ;
      Load +=  MainForm_Load ;
      ( (System.ComponentModel.ISupportInitialize) Numeric_Min_Complexity ).EndInit ( );
      menuStrip1.ResumeLayout ( false );
      menuStrip1.PerformLayout ( );
      statusStrip1.ResumeLayout ( false );
      statusStrip1.PerformLayout ( );
      splitContainer1.Panel1.ResumeLayout ( false );
      splitContainer1.Panel2.ResumeLayout ( false );
      ( (System.ComponentModel.ISupportInitialize) splitContainer1 ).EndInit ( );
      splitContainer1.ResumeLayout ( false );
      panelLeft.ResumeLayout ( false );
      groupBoxSearch.ResumeLayout ( false );
      groupBoxSearch.PerformLayout ( );
      groupBoxKindFilter.ResumeLayout ( false );
      groupBoxFilters.ResumeLayout ( false );
      groupBoxFilters.PerformLayout ( );
      groupBoxDirectory.ResumeLayout ( false );
      groupBoxDirectory.PerformLayout ( );
      panelRight.ResumeLayout ( false );
      tabControl1.ResumeLayout ( false );
      tabPageTree.ResumeLayout ( false );
      contextMenuTree.ResumeLayout ( false );
      tabPageGrid.ResumeLayout ( false );
      ( (System.ComponentModel.ISupportInitialize) Data_Grid_View_Results ).EndInit ( );
      tabPageSummary.ResumeLayout ( false );
      tabPageSummary.PerformLayout ( );
      ResumeLayout ( false );
      PerformLayout ( );
    }

    #endregion

    // Menu
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem openDirectoryToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem exportJsonToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem exportSummaryToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem expandAllToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem collapseAllToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

    // Status Strip
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;

    // Split Container
    private System.Windows.Forms.SplitContainer splitContainer1;

    // Left Panel
    private System.Windows.Forms.Panel panelLeft;
    private System.Windows.Forms.GroupBox groupBoxDirectory;
    private System.Windows.Forms.Button Button_Scan;
    private System.Windows.Forms.Button Button_Browse;
    private System.Windows.Forms.TextBox txtRootDirectory;
    private System.Windows.Forms.Label lblRootDirectory;

    private System.Windows.Forms.GroupBox groupBoxFilters;
    private System.Windows.Forms.Label lblIncludePatterns;
    private System.Windows.Forms.TextBox txtIncludePatterns;
    private System.Windows.Forms.Label lblExcludePatterns;
    private System.Windows.Forms.TextBox txtExcludePatterns;
    private System.Windows.Forms.CheckBox Check_CSharp;
    private System.Windows.Forms.CheckBox Check_Cpp;
    private System.Windows.Forms.CheckBox Check_Headers;

    private System.Windows.Forms.GroupBox groupBoxKindFilter;
    private System.Windows.Forms.CheckedListBox clbKindFilter;
    private System.Windows.Forms.Panel panelColorLegend;
    private System.Windows.Forms.Button Button_SelectAllKinds;
    private System.Windows.Forms.Button Button_ClearAllKinds;

    private System.Windows.Forms.GroupBox groupBoxSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.CheckBox Check_CaseSensitive;
    private System.Windows.Forms.Button Button_Search;
    private System.Windows.Forms.Button Button_ClearSearch;

    // Right Panel
    private System.Windows.Forms.Panel panelRight;
    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage tabPageTree;
    private System.Windows.Forms.TreeView treeViewResults;
    private System.Windows.Forms.TabPage tabPageGrid;
    private System.Windows.Forms.DataGridView Data_Grid_View_Results;
    private System.Windows.Forms.TabPage tabPageSummary;
    private System.Windows.Forms.TextBox txtSummary;

    // Context Menu
    private System.Windows.Forms.ContextMenuStrip contextMenuTree;
    private System.Windows.Forms.ToolStripMenuItem copyNameToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem copyFullPathToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem openFileToolStripMenuItem;

    // Dialogs
    private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    private System.Windows.Forms.FontDialog fontDialog1;
    private System.Windows.Forms.ColorDialog colorDialog1;

    // Options Menu
    private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem treeViewFontToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem treeViewForeColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem treeViewBackColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStripMenuItem gridViewFontToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem gridViewForeColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem gridViewBackColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripMenuItem summaryFontToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem summaryForeColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem summaryBackColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.ToolStripMenuItem resetToDefaultsToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
    private System.Windows.Forms.ToolStripMenuItem saveSettingsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem autoSaveOnExitToolStripMenuItem;

    // Export Menu Items
    private System.Windows.Forms.ToolStripMenuItem exportCsvToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem exportHtmlToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
    private System.Windows.Forms.ToolStripMenuItem saveScanToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem loadAndCompareToolStripMenuItem;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;

    // Tree View ImageList
    private System.Windows.Forms.ImageList treeViewImageList;

    private System.Windows.Forms.NumericUpDown Numeric_Min_Complexity;

    private System.Windows.Forms.CheckBox Check_Complexity_Filter;
    private ToolStripMenuItem emailToolStripMenuItem;
    private TabPage tabPageAnalysisCharts;



    // Analysis Charts
    private Buffered_Panel _Chart_Canvas = new Buffered_Panel ( );
    private FlowLayoutPanel _Chart_Buttons = new FlowLayoutPanel ( );
    private enum Chart_Type
    {
      Cx_Distribution, Top_Called, Cx_Vs_Calls, Call_Depth, Kind_Breakdown
    }
    private Chart_Type _Active_Chart = Chart_Type.Cx_Distribution;
    private TabPage tabCallHierarchy;
  }
}
