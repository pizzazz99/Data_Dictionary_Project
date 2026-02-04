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
            this.components = new System.ComponentModel.Container ( );

            // Main Menu
            this.menuStrip1 = new System.Windows.Forms.MenuStrip ( );
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.openDirectoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator ( );
            this.exportJsonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.exportSummaryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator ( );
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.expandAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.collapseAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );

            // Options Menu
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.treeViewFontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.treeViewForeColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.treeViewBackColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator ( );
            this.gridViewFontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.gridViewForeColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.gridViewBackColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator ( );
            this.summaryFontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.summaryForeColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.summaryBackColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator ( );
            this.resetToDefaultsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator ( );
            this.saveSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.autoSaveOnExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );

            // Dialogs
            this.fontDialog1 = new System.Windows.Forms.FontDialog ( );
            this.colorDialog1 = new System.Windows.Forms.ColorDialog ( );

            // Status Strip
            this.statusStrip1 = new System.Windows.Forms.StatusStrip ( );
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel ( );
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar ( );
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel ( );

            // Split Container
            this.splitContainer1 = new System.Windows.Forms.SplitContainer ( );

            // Left Panel - Directory and Filters
            this.panelLeft = new System.Windows.Forms.Panel ( );
            this.groupBoxDirectory = new System.Windows.Forms.GroupBox ( );
            this.Button_Browse = new System.Windows.Forms.Button ( );
            this.txtRootDirectory = new System.Windows.Forms.TextBox ( );
            this.lblRootDirectory = new System.Windows.Forms.Label ( );
            this.Button_Scan = new System.Windows.Forms.Button ( );

            this.groupBoxFilters = new System.Windows.Forms.GroupBox ( );
            this.lblIncludePatterns = new System.Windows.Forms.Label ( );
            this.txtIncludePatterns = new System.Windows.Forms.TextBox ( );
            this.lblExcludePatterns = new System.Windows.Forms.Label ( );
            this.txtExcludePatterns = new System.Windows.Forms.TextBox ( );
            this.Check_CSharp = new System.Windows.Forms.CheckBox ( );
            this.Check_Cpp = new System.Windows.Forms.CheckBox ( );
            this.Check_Headers = new System.Windows.Forms.CheckBox ( );

            this.groupBoxKindFilter = new System.Windows.Forms.GroupBox ( );
            this.clbKindFilter = new System.Windows.Forms.CheckedListBox ( );
            this.Button_SelectAllKinds = new System.Windows.Forms.Button ( );
            this.Button_ClearAllKinds = new System.Windows.Forms.Button ( );

            this.groupBoxSearch = new System.Windows.Forms.GroupBox ( );
            this.txtSearch = new System.Windows.Forms.TextBox ( );
            this.lblSearch = new System.Windows.Forms.Label ( );
            this.Check_CaseSensitive = new System.Windows.Forms.CheckBox ( );
            this.Button_Search = new System.Windows.Forms.Button ( );
            this.Button_ClearSearch = new System.Windows.Forms.Button ( );

            // Right Panel - Results
            this.panelRight = new System.Windows.Forms.Panel ( );
            this.tabControl1 = new System.Windows.Forms.TabControl ( );
            this.tabPageTree = new System.Windows.Forms.TabPage ( );
            this.treeViewResults = new System.Windows.Forms.TreeView ( );
            this.tabPageGrid = new System.Windows.Forms.TabPage ( );
            this.dataGridViewResults = new System.Windows.Forms.DataGridView ( );
            this.tabPageSummary = new System.Windows.Forms.TabPage ( );
            this.txtSummary = new System.Windows.Forms.TextBox ( );

            // Context Menu for TreeView
            this.contextMenuTree = new System.Windows.Forms.ContextMenuStrip ( this.components );
            this.copyNameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.copyFullPathToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );
            this.openFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem ( );

            // Folder Browser Dialog
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog ( );
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog ( );

            // Suspend layout during initialization
            this.menuStrip1.SuspendLayout ( );
            this.statusStrip1.SuspendLayout ( );
            ( ( System.ComponentModel.ISupportInitialize ) ( this.splitContainer1 ) ).BeginInit ( );
            this.splitContainer1.Panel1.SuspendLayout ( );
            this.splitContainer1.Panel2.SuspendLayout ( );
            this.splitContainer1.SuspendLayout ( );
            this.panelLeft.SuspendLayout ( );
            this.groupBoxDirectory.SuspendLayout ( );
            this.groupBoxFilters.SuspendLayout ( );
            this.groupBoxKindFilter.SuspendLayout ( );
            this.groupBoxSearch.SuspendLayout ( );
            this.panelRight.SuspendLayout ( );
            this.tabControl1.SuspendLayout ( );
            this.tabPageTree.SuspendLayout ( );
            this.tabPageGrid.SuspendLayout ( );
            ( ( System.ComponentModel.ISupportInitialize ) ( this.dataGridViewResults ) ).BeginInit ( );
            this.tabPageSummary.SuspendLayout ( );
            this.contextMenuTree.SuspendLayout ( );
            this.SuspendLayout ( );

            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange ( new System.Windows.Forms.ToolStripItem [ ] {
                this.fileToolStripMenuItem,
                this.viewToolStripMenuItem,
                this.optionsToolStripMenuItem,
                this.helpToolStripMenuItem } );
            this.menuStrip1.Location = new System.Drawing.Point ( 0, 0 );
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size ( 1200, 24 );
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";

            //
            // fileToolStripMenuItem
            //
            this.fileToolStripMenuItem.DropDownItems.AddRange ( new System.Windows.Forms.ToolStripItem [ ] {
                this.openDirectoryToolStripMenuItem,
                this.toolStripSeparator1,
                this.exportJsonToolStripMenuItem,
                this.exportSummaryToolStripMenuItem,
                this.toolStripSeparator2,
                this.exitToolStripMenuItem } );
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size ( 37, 20 );
            this.fileToolStripMenuItem.Text = "&File";

            //
            // openDirectoryToolStripMenuItem
            //
            this.openDirectoryToolStripMenuItem.Name = "openDirectoryToolStripMenuItem";
            this.openDirectoryToolStripMenuItem.ShortcutKeys = ( ( System.Windows.Forms.Keys ) ( ( System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O ) ) );
            this.openDirectoryToolStripMenuItem.Size = new System.Drawing.Size ( 200, 22 );
            this.openDirectoryToolStripMenuItem.Text = "&Open Directory...";
            this.openDirectoryToolStripMenuItem.Click += new System.EventHandler ( this.Open_Directory_Tool_Strip_Menu_Item_Click );

            //
            // exportJsonToolStripMenuItem
            //
            this.exportJsonToolStripMenuItem.Name = "exportJsonToolStripMenuItem";
            this.exportJsonToolStripMenuItem.ShortcutKeys = ( ( System.Windows.Forms.Keys ) ( ( System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S ) ) );
            this.exportJsonToolStripMenuItem.Size = new System.Drawing.Size ( 200, 22 );
            this.exportJsonToolStripMenuItem.Text = "Export to &JSON...";
            this.exportJsonToolStripMenuItem.Click += new System.EventHandler ( this.Export_Json_Tool_Strip_Menu_Itm_Click );

            //
            // exportSummaryToolStripMenuItem
            //
            this.exportSummaryToolStripMenuItem.Name = "exportSummaryToolStripMenuItem";
            this.exportSummaryToolStripMenuItem.Size = new System.Drawing.Size ( 200, 22 );
            this.exportSummaryToolStripMenuItem.Text = "Export &Summary...";
            this.exportSummaryToolStripMenuItem.Click += new System.EventHandler ( this.Export_Summary_Tool_Strip_Menu_Item_Click );

            //
            // exitToolStripMenuItem
            //
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ( ( System.Windows.Forms.Keys ) ( ( System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4 ) ) );
            this.exitToolStripMenuItem.Size = new System.Drawing.Size ( 200, 22 );
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler ( this.Exit_Tool_Strip_menu_Item_Claick );

            //
            // viewToolStripMenuItem
            //
            this.viewToolStripMenuItem.DropDownItems.AddRange ( new System.Windows.Forms.ToolStripItem [ ] {
                this.expandAllToolStripMenuItem,
                this.collapseAllToolStripMenuItem } );
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size ( 44, 20 );
            this.viewToolStripMenuItem.Text = "&View";

            //
            // expandAllToolStripMenuItem
            //
            this.expandAllToolStripMenuItem.Name = "expandAllToolStripMenuItem";
            this.expandAllToolStripMenuItem.Size = new System.Drawing.Size ( 136, 22 );
            this.expandAllToolStripMenuItem.Text = "&Expand All";
            this.expandAllToolStripMenuItem.Click += new System.EventHandler ( this.Expand_All_Tool_Strip_Menu_Item_Click );

            //
            // collapseAllToolStripMenuItem
            //
            this.collapseAllToolStripMenuItem.Name = "collapseAllToolStripMenuItem";
            this.collapseAllToolStripMenuItem.Size = new System.Drawing.Size ( 136, 22 );
            this.collapseAllToolStripMenuItem.Text = "&Collapse All";
            this.collapseAllToolStripMenuItem.Click += new System.EventHandler ( this.Collapse_All_Tool_Strip_Menu_Item_Click );

            //
            // helpToolStripMenuItem
            //
            this.helpToolStripMenuItem.DropDownItems.AddRange ( new System.Windows.Forms.ToolStripItem [ ] {
                this.aboutToolStripMenuItem } );
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size ( 44, 20 );
            this.helpToolStripMenuItem.Text = "&Help";

            //
            // aboutToolStripMenuItem
            //
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size ( 107, 22 );
            this.aboutToolStripMenuItem.Text = "&About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler ( this.About_Tool_Strip_Menu_Item_Click );

            //
            // optionsToolStripMenuItem
            //
            this.optionsToolStripMenuItem.DropDownItems.AddRange ( new System.Windows.Forms.ToolStripItem [ ] {
                this.treeViewFontToolStripMenuItem,
                this.treeViewForeColorToolStripMenuItem,
                this.treeViewBackColorToolStripMenuItem,
                this.toolStripSeparator3,
                this.gridViewFontToolStripMenuItem,
                this.gridViewForeColorToolStripMenuItem,
                this.gridViewBackColorToolStripMenuItem,
                this.toolStripSeparator4,
                this.summaryFontToolStripMenuItem,
                this.summaryForeColorToolStripMenuItem,
                this.summaryBackColorToolStripMenuItem,
                this.toolStripSeparator5,
                this.resetToDefaultsToolStripMenuItem,
                this.toolStripSeparator6,
                this.saveSettingsToolStripMenuItem,
                this.autoSaveOnExitToolStripMenuItem } );
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size ( 61, 20 );
            this.optionsToolStripMenuItem.Text = "&Options";

            //
            // treeViewFontToolStripMenuItem
            //
            this.treeViewFontToolStripMenuItem.Name = "treeViewFontToolStripMenuItem";
            this.treeViewFontToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.treeViewFontToolStripMenuItem.Text = "Tree View &Font...";
            this.treeViewFontToolStripMenuItem.Click += new System.EventHandler ( this.TreeViewFontToolStripMenuItem_Click );

            //
            // treeViewForeColorToolStripMenuItem
            //
            this.treeViewForeColorToolStripMenuItem.Name = "treeViewForeColorToolStripMenuItem";
            this.treeViewForeColorToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.treeViewForeColorToolStripMenuItem.Text = "Tree View &Text Color...";
            this.treeViewForeColorToolStripMenuItem.Click += new System.EventHandler ( this.TreeViewForeColorToolStripMenuItem_Click );

            //
            // treeViewBackColorToolStripMenuItem
            //
            this.treeViewBackColorToolStripMenuItem.Name = "treeViewBackColorToolStripMenuItem";
            this.treeViewBackColorToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.treeViewBackColorToolStripMenuItem.Text = "Tree View &Background Color...";
            this.treeViewBackColorToolStripMenuItem.Click += new System.EventHandler ( this.TreeViewBackColorToolStripMenuItem_Click );

            //
            // gridViewFontToolStripMenuItem
            //
            this.gridViewFontToolStripMenuItem.Name = "gridViewFontToolStripMenuItem";
            this.gridViewFontToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.gridViewFontToolStripMenuItem.Text = "Grid View F&ont...";
            this.gridViewFontToolStripMenuItem.Click += new System.EventHandler ( this.GridViewFontToolStripMenuItem_Click );

            //
            // gridViewForeColorToolStripMenuItem
            //
            this.gridViewForeColorToolStripMenuItem.Name = "gridViewForeColorToolStripMenuItem";
            this.gridViewForeColorToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.gridViewForeColorToolStripMenuItem.Text = "Grid View Te&xt Color...";
            this.gridViewForeColorToolStripMenuItem.Click += new System.EventHandler ( this.GridViewForeColorToolStripMenuItem_Click );

            //
            // gridViewBackColorToolStripMenuItem
            //
            this.gridViewBackColorToolStripMenuItem.Name = "gridViewBackColorToolStripMenuItem";
            this.gridViewBackColorToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.gridViewBackColorToolStripMenuItem.Text = "Grid View Back&ground Color...";
            this.gridViewBackColorToolStripMenuItem.Click += new System.EventHandler ( this.GridViewBackColorToolStripMenuItem_Click );

            //
            // summaryFontToolStripMenuItem
            //
            this.summaryFontToolStripMenuItem.Name = "summaryFontToolStripMenuItem";
            this.summaryFontToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.summaryFontToolStripMenuItem.Text = "Summary Fo&nt...";
            this.summaryFontToolStripMenuItem.Click += new System.EventHandler ( this.SummaryFontToolStripMenuItem_Click );

            //
            // summaryForeColorToolStripMenuItem
            //
            this.summaryForeColorToolStripMenuItem.Name = "summaryForeColorToolStripMenuItem";
            this.summaryForeColorToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.summaryForeColorToolStripMenuItem.Text = "Summary Text Co&lor...";
            this.summaryForeColorToolStripMenuItem.Click += new System.EventHandler ( this.SummaryForeColorToolStripMenuItem_Click );

            //
            // summaryBackColorToolStripMenuItem
            //
            this.summaryBackColorToolStripMenuItem.Name = "summaryBackColorToolStripMenuItem";
            this.summaryBackColorToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.summaryBackColorToolStripMenuItem.Text = "Summary Bac&kground Color...";
            this.summaryBackColorToolStripMenuItem.Click += new System.EventHandler ( this.SummaryBackColorToolStripMenuItem_Click );

            //
            // resetToDefaultsToolStripMenuItem
            //
            this.resetToDefaultsToolStripMenuItem.Name = "resetToDefaultsToolStripMenuItem";
            this.resetToDefaultsToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.resetToDefaultsToolStripMenuItem.Text = "&Reset to Defaults";
            this.resetToDefaultsToolStripMenuItem.Click += new System.EventHandler ( this.ResetToDefaultsToolStripMenuItem_Click );

            //
            // saveSettingsToolStripMenuItem
            //
            this.saveSettingsToolStripMenuItem.Name = "saveSettingsToolStripMenuItem";
            this.saveSettingsToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.saveSettingsToolStripMenuItem.Text = "&Save Settings Now";
            this.saveSettingsToolStripMenuItem.Click += new System.EventHandler ( this.SaveSettingsToolStripMenuItem_Click );

            //
            // autoSaveOnExitToolStripMenuItem
            //
            this.autoSaveOnExitToolStripMenuItem.Name = "autoSaveOnExitToolStripMenuItem";
            this.autoSaveOnExitToolStripMenuItem.Size = new System.Drawing.Size ( 220, 22 );
            this.autoSaveOnExitToolStripMenuItem.Text = "&Auto-Save on Exit";
            this.autoSaveOnExitToolStripMenuItem.CheckOnClick = true;
            this.autoSaveOnExitToolStripMenuItem.Checked = true;
            this.autoSaveOnExitToolStripMenuItem.Click += new System.EventHandler ( this.AutoSaveOnExitToolStripMenuItem_Click );

            //
            // fontDialog1
            //
            this.fontDialog1.ShowColor = false;

            //
            // colorDialog1
            //
            this.colorDialog1.AnyColor = true;
            this.colorDialog1.FullOpen = true;

            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange ( new System.Windows.Forms.ToolStripItem [ ] {
                this.toolStripStatusLabel1,
                this.toolStripProgressBar1,
                this.toolStripStatusLabel2 } );
            this.statusStrip1.Location = new System.Drawing.Point ( 0, 664 );
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding ( 1, 0, 16, 0 );
            this.statusStrip1.Size = new System.Drawing.Size ( 1200, 36 );
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";

            //
            // toolStripStatusLabel1
            //
            this.toolStripStatusLabel1.Font = new System.Drawing.Font ( "Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ( ( byte ) ( 0 ) ) );
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size ( 52, 31 );
            this.toolStripStatusLabel1.Text = "Ready";

            //
            // toolStripProgressBar1
            //
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size ( 200, 30 );
            this.toolStripProgressBar1.Visible = false;

            //
            // toolStripStatusLabel2
            //
            this.toolStripStatusLabel2.Font = new System.Drawing.Font ( "Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ( ( byte ) ( 0 ) ) );
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size ( 0, 31 );
            this.toolStripStatusLabel2.Spring = true;
            this.toolStripStatusLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            //
            // splitContainer1
            //
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point ( 0, 24 );
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Panel1.Controls.Add ( this.panelLeft );
            this.splitContainer1.Panel2.Controls.Add ( this.panelRight );
            this.splitContainer1.Size = new System.Drawing.Size ( 1200, 654 );
            this.splitContainer1.SplitterDistance = 320;
            this.splitContainer1.TabIndex = 2;

            //
            // panelLeft
            //
            this.panelLeft.AutoScroll = true;
            this.panelLeft.Controls.Add ( this.groupBoxSearch );
            this.panelLeft.Controls.Add ( this.groupBoxKindFilter );
            this.panelLeft.Controls.Add ( this.groupBoxFilters );
            this.panelLeft.Controls.Add ( this.groupBoxDirectory );
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Padding = new System.Windows.Forms.Padding ( 5 );

            //
            // groupBoxDirectory
            //
            this.groupBoxDirectory.Controls.Add ( this.Button_Scan );
            this.groupBoxDirectory.Controls.Add ( this.Button_Browse );
            this.groupBoxDirectory.Controls.Add ( this.txtRootDirectory );
            this.groupBoxDirectory.Controls.Add ( this.lblRootDirectory );
            this.groupBoxDirectory.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxDirectory.Location = new System.Drawing.Point ( 5, 5 );
            this.groupBoxDirectory.Name = "groupBoxDirectory";
            this.groupBoxDirectory.Padding = new System.Windows.Forms.Padding ( 8 );
            this.groupBoxDirectory.Size = new System.Drawing.Size ( 310, 110 );
            this.groupBoxDirectory.TabIndex = 0;
            this.groupBoxDirectory.TabStop = false;
            this.groupBoxDirectory.Text = "Source Directory";

            //
            // lblRootDirectory
            //
            this.lblRootDirectory.AutoSize = true;
            this.lblRootDirectory.Location = new System.Drawing.Point ( 11, 24 );
            this.lblRootDirectory.Name = "lblRootDirectory";
            this.lblRootDirectory.Size = new System.Drawing.Size ( 79, 13 );
            this.lblRootDirectory.TabIndex = 0;
            this.lblRootDirectory.Text = "Root Directory:";

            //
            // txtRootDirectory
            //
            this.txtRootDirectory.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left ) | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.txtRootDirectory.Location = new System.Drawing.Point ( 11, 40 );
            this.txtRootDirectory.Name = "txtRootDirectory";
            this.txtRootDirectory.Size = new System.Drawing.Size ( 250, 20 );
            this.txtRootDirectory.TabIndex = 1;

            //
            // Button_Browse
            //
            this.Button_Browse.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.Button_Browse.Location = new System.Drawing.Point ( 267, 38 );
            this.Button_Browse.Name = "Button_Browse";
            this.Button_Browse.Size = new System.Drawing.Size ( 32, 23 );
            this.Button_Browse.TabIndex = 2;
            this.Button_Browse.Text = "...";
            this.Button_Browse.UseVisualStyleBackColor = true;
            this.Button_Browse.Click += new System.EventHandler ( this.Button_Browse_Click );

            //
            // Button_Scan
            //
            this.Button_Scan.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left ) | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.Button_Scan.Font = new System.Drawing.Font ( "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ( ( byte ) ( 0 ) ) );
            this.Button_Scan.Location = new System.Drawing.Point ( 11, 70 );
            this.Button_Scan.Name = "Button_Scan";
            this.Button_Scan.Size = new System.Drawing.Size ( 288, 30 );
            this.Button_Scan.TabIndex = 3;
            this.Button_Scan.Text = "Scan Directory";
            this.Button_Scan.UseVisualStyleBackColor = true;
            this.Button_Scan.Click += new System.EventHandler ( this.Button_Scan_Click );

            //
            // groupBoxFilters
            //
            this.groupBoxFilters.Controls.Add ( this.Check_Headers );
            this.groupBoxFilters.Controls.Add ( this.Check_Cpp );
            this.groupBoxFilters.Controls.Add ( this.Check_CSharp );
            this.groupBoxFilters.Controls.Add ( this.txtExcludePatterns );
            this.groupBoxFilters.Controls.Add ( this.lblExcludePatterns );
            this.groupBoxFilters.Controls.Add ( this.txtIncludePatterns );
            this.groupBoxFilters.Controls.Add ( this.lblIncludePatterns );
            this.groupBoxFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxFilters.Location = new System.Drawing.Point ( 5, 115 );
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Padding = new System.Windows.Forms.Padding ( 8 );
            this.groupBoxFilters.Size = new System.Drawing.Size ( 310, 155 );
            this.groupBoxFilters.TabIndex = 1;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "File Filters";

            //
            // lblIncludePatterns
            //
            this.lblIncludePatterns.AutoSize = true;
            this.lblIncludePatterns.Location = new System.Drawing.Point ( 11, 20 );
            this.lblIncludePatterns.Name = "lblIncludePatterns";
            this.lblIncludePatterns.Size = new System.Drawing.Size ( 129, 13 );
            this.lblIncludePatterns.TabIndex = 0;
            this.lblIncludePatterns.Text = "Include Patterns (comma):";

            //
            // txtIncludePatterns
            //
            this.txtIncludePatterns.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left ) | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.txtIncludePatterns.Location = new System.Drawing.Point ( 11, 36 );
            this.txtIncludePatterns.Name = "txtIncludePatterns";
            this.txtIncludePatterns.Size = new System.Drawing.Size ( 288, 20 );
            this.txtIncludePatterns.TabIndex = 1;
            this.txtIncludePatterns.Text = "*.cs, *.c, *.cpp, *.h, *.hpp";

            //
            // lblExcludePatterns
            //
            this.lblExcludePatterns.AutoSize = true;
            this.lblExcludePatterns.Location = new System.Drawing.Point ( 11, 62 );
            this.lblExcludePatterns.Name = "lblExcludePatterns";
            this.lblExcludePatterns.Size = new System.Drawing.Size ( 134, 13 );
            this.lblExcludePatterns.TabIndex = 2;
            this.lblExcludePatterns.Text = "Exclude Dirs (comma sep):";

            //
            // txtExcludePatterns
            //
            this.txtExcludePatterns.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left ) | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.txtExcludePatterns.Location = new System.Drawing.Point ( 11, 78 );
            this.txtExcludePatterns.Name = "txtExcludePatterns";
            this.txtExcludePatterns.Size = new System.Drawing.Size ( 288, 20 );
            this.txtExcludePatterns.TabIndex = 3;
            this.txtExcludePatterns.Text = "bin, obj, .git, .vs, node_modules";

            //
            // Check_CSharp
            //
            this.Check_CSharp.AutoSize = true;
            this.Check_CSharp.Checked = true;
            this.Check_CSharp.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Check_CSharp.Location = new System.Drawing.Point ( 14, 110 );
            this.Check_CSharp.Name = "Check_CSharp";
            this.Check_CSharp.Size = new System.Drawing.Size ( 66, 17 );
            this.Check_CSharp.TabIndex = 4;
            this.Check_CSharp.Text = "C# (.cs)";
            this.Check_CSharp.UseVisualStyleBackColor = true;
            this.Check_CSharp.CheckedChanged += new System.EventHandler ( this.Check_File_Type_Checked_Changed );

            //
            // Check_Cpp
            //
            this.Check_Cpp.AutoSize = true;
            this.Check_Cpp.Checked = true;
            this.Check_Cpp.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Check_Cpp.Location = new System.Drawing.Point ( 90, 110 );
            this.Check_Cpp.Name = "Check_Cpp";
            this.Check_Cpp.Size = new System.Drawing.Size ( 89, 17 );
            this.Check_Cpp.TabIndex = 5;
            this.Check_Cpp.Text = "C/C++ (.c/.cpp)";
            this.Check_Cpp.UseVisualStyleBackColor = true;
            this.Check_Cpp.CheckedChanged += new System.EventHandler ( this.Check_File_Type_Checked_Changed );

            //
            // Check_Headers
            //
            this.Check_Headers.AutoSize = true;
            this.Check_Headers.Checked = true;
            this.Check_Headers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Check_Headers.Location = new System.Drawing.Point ( 14, 130 );
            this.Check_Headers.Name = "Check_Headers";
            this.Check_Headers.Size = new System.Drawing.Size ( 103, 17 );
            this.Check_Headers.TabIndex = 6;
            this.Check_Headers.Text = "Headers (.h/.hpp)";
            this.Check_Headers.UseVisualStyleBackColor = true;
            this.Check_Headers.CheckedChanged += new System.EventHandler ( this.Check_File_Type_Checked_Changed );

            //
            // groupBoxKindFilter
            //
            this.groupBoxKindFilter.Controls.Add ( this.Button_ClearAllKinds );
            this.groupBoxKindFilter.Controls.Add ( this.Button_SelectAllKinds );
            this.groupBoxKindFilter.Controls.Add ( this.clbKindFilter );
            this.groupBoxKindFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxKindFilter.Location = new System.Drawing.Point ( 5, 270 );
            this.groupBoxKindFilter.Name = "groupBoxKindFilter";
            this.groupBoxKindFilter.Padding = new System.Windows.Forms.Padding ( 8 );
            this.groupBoxKindFilter.Size = new System.Drawing.Size ( 310, 200 );
            this.groupBoxKindFilter.TabIndex = 2;
            this.groupBoxKindFilter.TabStop = false;
            this.groupBoxKindFilter.Text = "Show Entry Types";

            //
            // clbKindFilter
            //
            this.clbKindFilter.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom ) | System.Windows.Forms.AnchorStyles.Left ) | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.clbKindFilter.CheckOnClick = true;
            this.clbKindFilter.FormattingEnabled = true;
            this.clbKindFilter.Location = new System.Drawing.Point ( 11, 20 );
            this.clbKindFilter.Name = "clbKindFilter";
            this.clbKindFilter.Size = new System.Drawing.Size ( 288, 139 );
            this.clbKindFilter.TabIndex = 0;
            this.clbKindFilter.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler ( this.Clb_Kind_FilterItem_Check );

            //
            // Button_SelectAllKinds
            //
            this.Button_SelectAllKinds.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left ) ) );
            this.Button_SelectAllKinds.Location = new System.Drawing.Point ( 11, 168 );
            this.Button_SelectAllKinds.Name = "Button_SelectAllKinds";
            this.Button_SelectAllKinds.Size = new System.Drawing.Size ( 75, 23 );
            this.Button_SelectAllKinds.TabIndex = 1;
            this.Button_SelectAllKinds.Text = "Select All";
            this.Button_SelectAllKinds.UseVisualStyleBackColor = true;
            this.Button_SelectAllKinds.Click += new System.EventHandler ( this.Button_Select_All_Kinds_Click );

            //
            // Button_ClearAllKinds
            //
            this.Button_ClearAllKinds.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left ) ) );
            this.Button_ClearAllKinds.Location = new System.Drawing.Point ( 92, 168 );
            this.Button_ClearAllKinds.Name = "Button_ClearAllKinds";
            this.Button_ClearAllKinds.Size = new System.Drawing.Size ( 75, 23 );
            this.Button_ClearAllKinds.TabIndex = 2;
            this.Button_ClearAllKinds.Text = "Clear All";
            this.Button_ClearAllKinds.UseVisualStyleBackColor = true;
            this.Button_ClearAllKinds.Click += new System.EventHandler ( this.Button_Clear_All_Kinds_Click );

            //
            // groupBoxSearch
            //
            this.groupBoxSearch.Controls.Add ( this.Button_ClearSearch );
            this.groupBoxSearch.Controls.Add ( this.Button_Search );
            this.groupBoxSearch.Controls.Add ( this.Check_CaseSensitive );
            this.groupBoxSearch.Controls.Add ( this.txtSearch );
            this.groupBoxSearch.Controls.Add ( this.lblSearch );
            this.groupBoxSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxSearch.Location = new System.Drawing.Point ( 5, 470 );
            this.groupBoxSearch.Name = "groupBoxSearch";
            this.groupBoxSearch.Padding = new System.Windows.Forms.Padding ( 8 );
            this.groupBoxSearch.Size = new System.Drawing.Size ( 310, 105 );
            this.groupBoxSearch.TabIndex = 3;
            this.groupBoxSearch.TabStop = false;
            this.groupBoxSearch.Text = "Search";

            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point ( 11, 20 );
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size ( 122, 13 );
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search by Name (regex):";

            //
            // txtSearch
            //
            this.txtSearch.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left ) | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.txtSearch.Location = new System.Drawing.Point ( 11, 36 );
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size ( 288, 20 );
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler ( this.Text_Search_Key_Down );

            //
            // Check_CaseSensitive
            //
            this.Check_CaseSensitive.AutoSize = true;
            this.Check_CaseSensitive.Location = new System.Drawing.Point ( 14, 62 );
            this.Check_CaseSensitive.Name = "Check_CaseSensitive";
            this.Check_CaseSensitive.Size = new System.Drawing.Size ( 94, 17 );
            this.Check_CaseSensitive.TabIndex = 2;
            this.Check_CaseSensitive.Text = "Case Sensitive";
            this.Check_CaseSensitive.UseVisualStyleBackColor = true;

            //
            // Button_Search
            //
            this.Button_Search.Location = new System.Drawing.Point ( 140, 58 );
            this.Button_Search.Name = "Button_Search";
            this.Button_Search.Size = new System.Drawing.Size ( 75, 23 );
            this.Button_Search.TabIndex = 3;
            this.Button_Search.Text = "Search";
            this.Button_Search.UseVisualStyleBackColor = true;
            this.Button_Search.Click += new System.EventHandler ( this.Button_Search_Click );

            //
            // Button_ClearSearch
            //
            this.Button_ClearSearch.Location = new System.Drawing.Point ( 224, 58 );
            this.Button_ClearSearch.Name = "Button_ClearSearch";
            this.Button_ClearSearch.Size = new System.Drawing.Size ( 75, 23 );
            this.Button_ClearSearch.TabIndex = 4;
            this.Button_ClearSearch.Text = "Clear";
            this.Button_ClearSearch.UseVisualStyleBackColor = true;
            this.Button_ClearSearch.Click += new System.EventHandler ( this.Button_Clear_Search_Click );

            //
            // panelRight
            //
            this.panelRight.Controls.Add ( this.tabControl1 );
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding ( 5 );

            //
            // tabControl1
            //
            this.tabControl1.Controls.Add ( this.tabPageTree );
            this.tabControl1.Controls.Add ( this.tabPageGrid );
            this.tabControl1.Controls.Add ( this.tabPageSummary );
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point ( 5, 5 );
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size ( 866, 644 );
            this.tabControl1.TabIndex = 0;

            //
            // tabPageTree
            //
            this.tabPageTree.Controls.Add ( this.treeViewResults );
            this.tabPageTree.Location = new System.Drawing.Point ( 4, 22 );
            this.tabPageTree.Name = "tabPageTree";
            this.tabPageTree.Padding = new System.Windows.Forms.Padding ( 3 );
            this.tabPageTree.Size = new System.Drawing.Size ( 858, 618 );
            this.tabPageTree.TabIndex = 0;
            this.tabPageTree.Text = "Tree View";
            this.tabPageTree.UseVisualStyleBackColor = true;

            //
            // treeViewResults
            //
            this.treeViewResults.ContextMenuStrip = this.contextMenuTree;
            this.treeViewResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewResults.Font = new System.Drawing.Font ( "Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ( ( byte ) ( 0 ) ) );
            this.treeViewResults.Location = new System.Drawing.Point ( 3, 3 );
            this.treeViewResults.Name = "treeViewResults";
            this.treeViewResults.Size = new System.Drawing.Size ( 852, 612 );
            this.treeViewResults.TabIndex = 0;
            this.treeViewResults.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler ( this.Tree_View_Results_Node_Mouse_Double_Click );

            //
            // tabPageGrid
            //
            this.tabPageGrid.Controls.Add ( this.dataGridViewResults );
            this.tabPageGrid.Location = new System.Drawing.Point ( 4, 22 );
            this.tabPageGrid.Name = "tabPageGrid";
            this.tabPageGrid.Padding = new System.Windows.Forms.Padding ( 3 );
            this.tabPageGrid.Size = new System.Drawing.Size ( 858, 618 );
            this.tabPageGrid.TabIndex = 1;
            this.tabPageGrid.Text = "Grid View";
            this.tabPageGrid.UseVisualStyleBackColor = true;

            //
            // dataGridViewResults
            //
            this.dataGridViewResults.AllowUserToAddRows = false;
            this.dataGridViewResults.AllowUserToDeleteRows = false;
            this.dataGridViewResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResults.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding ( 0 );
            this.dataGridViewResults.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dataGridViewResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewResults.Location = new System.Drawing.Point ( 3, 3 );
            this.dataGridViewResults.Name = "dataGridViewResults";
            this.dataGridViewResults.ReadOnly = true;
            this.dataGridViewResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewResults.Size = new System.Drawing.Size ( 852, 612 );
            this.dataGridViewResults.TabIndex = 0;
            this.dataGridViewResults.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler ( this.Dat_Grid_View_Results_Cell_Double_Click );

            //
            // tabPageSummary
            //
            this.tabPageSummary.Controls.Add ( this.txtSummary );
            this.tabPageSummary.Location = new System.Drawing.Point ( 4, 22 );
            this.tabPageSummary.Name = "tabPageSummary";
            this.tabPageSummary.Padding = new System.Windows.Forms.Padding ( 3 );
            this.tabPageSummary.Size = new System.Drawing.Size ( 858, 618 );
            this.tabPageSummary.TabIndex = 2;
            this.tabPageSummary.Text = "Summary";
            this.tabPageSummary.UseVisualStyleBackColor = true;

            //
            // txtSummary
            //
            this.txtSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSummary.Font = new System.Drawing.Font ( "Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ( ( byte ) ( 0 ) ) );
            this.txtSummary.Location = new System.Drawing.Point ( 3, 3 );
            this.txtSummary.Multiline = true;
            this.txtSummary.Name = "txtSummary";
            this.txtSummary.ReadOnly = true;
            this.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSummary.Size = new System.Drawing.Size ( 852, 612 );
            this.txtSummary.TabIndex = 0;
            this.txtSummary.WordWrap = false;

            //
            // contextMenuTree
            //
            this.contextMenuTree.Items.AddRange ( new System.Windows.Forms.ToolStripItem [ ] {
                this.copyNameToolStripMenuItem,
                this.copyFullPathToolStripMenuItem,
                this.openFileToolStripMenuItem } );
            this.contextMenuTree.Name = "contextMenuTree";
            this.contextMenuTree.Size = new System.Drawing.Size ( 153, 70 );

            //
            // copyNameToolStripMenuItem
            //
            this.copyNameToolStripMenuItem.Name = "copyNameToolStripMenuItem";
            this.copyNameToolStripMenuItem.Size = new System.Drawing.Size ( 152, 22 );
            this.copyNameToolStripMenuItem.Text = "Copy Name";
            this.copyNameToolStripMenuItem.Click += new System.EventHandler ( this.Copy_Name_Tool_Strip_Menu_Item_Click );

            //
            // copyFullPathToolStripMenuItem
            //
            this.copyFullPathToolStripMenuItem.Name = "copyFullPathToolStripMenuItem";
            this.copyFullPathToolStripMenuItem.Size = new System.Drawing.Size ( 152, 22 );
            this.copyFullPathToolStripMenuItem.Text = "Copy File Path";
            this.copyFullPathToolStripMenuItem.Click += new System.EventHandler ( this.Copy_Full_Path_Tool_Strip_Menu_Item_Click );

            //
            // openFileToolStripMenuItem
            //
            this.openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
            this.openFileToolStripMenuItem.Size = new System.Drawing.Size ( 152, 22 );
            this.openFileToolStripMenuItem.Text = "Open in Editor";
            this.openFileToolStripMenuItem.Click += new System.EventHandler ( this.Open_File_Tool_Strip_Menu_Item_Click );

            //
            // folderBrowserDialog1
            //
            this.folderBrowserDialog1.Description = "Select the root directory to scan for source files";
            this.folderBrowserDialog1.ShowNewFolderButton = false;

            //
            // saveFileDialog1
            //
            this.saveFileDialog1.DefaultExt = "json";
            this.saveFileDialog1.Filter = "JSON files (*.json)|*.json|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.saveFileDialog1.Title = "Export Data Dictionary";

            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF ( 6F, 13F );
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size ( 1200, 700 );
            this.Controls.Add ( this.splitContainer1 );
            this.Controls.Add ( this.statusStrip1 );
            this.Controls.Add ( this.menuStrip1 );
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size ( 800, 600 );
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Data Dictionary Generator";
            this.Load += new System.EventHandler ( this.MainForm_Load );
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler ( this.MainForm_FormClosing );

            // Resume layout after initialization
            this.menuStrip1.ResumeLayout ( false );
            this.menuStrip1.PerformLayout ( );
            this.statusStrip1.ResumeLayout ( false );
            this.statusStrip1.PerformLayout ( );
            this.groupBoxDirectory.ResumeLayout ( false );
            this.groupBoxDirectory.PerformLayout ( );
            this.groupBoxFilters.ResumeLayout ( false );
            this.groupBoxFilters.PerformLayout ( );
            this.groupBoxKindFilter.ResumeLayout ( false );
            this.groupBoxSearch.ResumeLayout ( false );
            this.groupBoxSearch.PerformLayout ( );
            this.panelLeft.ResumeLayout ( false );
            ( ( System.ComponentModel.ISupportInitialize ) ( this.dataGridViewResults ) ).EndInit ( );
            this.tabPageTree.ResumeLayout ( false );
            this.tabPageGrid.ResumeLayout ( false );
            this.tabPageSummary.ResumeLayout ( false );
            this.tabPageSummary.PerformLayout ( );
            this.tabControl1.ResumeLayout ( false );
            this.panelRight.ResumeLayout ( false );
            this.splitContainer1.Panel1.ResumeLayout ( false );
            this.splitContainer1.Panel2.ResumeLayout ( false );
            ( ( System.ComponentModel.ISupportInitialize ) ( this.splitContainer1 ) ).EndInit ( );
            this.splitContainer1.ResumeLayout ( false );
            this.contextMenuTree.ResumeLayout ( false );
            this.ResumeLayout ( false );
            this.PerformLayout ( );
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
        private System.Windows.Forms.DataGridView dataGridViewResults;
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
    }
}
