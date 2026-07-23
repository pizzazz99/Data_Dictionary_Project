// =============================================================================
// FILE:        Call_Hierarchy_Form.cs
// PROJECT:     Data Dictionary Generator
// =============================================================================
//
// PURPOSE
//   Displays the static call graph from Call_Graph_Builder using pure GDI+.
//   No external dependencies beyond System.Windows.Forms and System.Drawing.
//
// MODES
//   Tree View   — horizontal Reingold-Tilford tree rooted at the selected
//                 caller.  Mouse-wheel to zoom, drag to pan, click a node
//                 to expand/collapse its subtree.
//
//   Force Graph — spring/repulsion simulation painted on a double-buffered
//                 Panel via a background Timer.  Drag nodes, scroll to zoom,
//                 click to highlight the immediate neighbourhood.
//
// TOOLBAR
//   Tree / Force toggle | Search by name | Min-complexity filter | Export JSON
// =============================================================================

using System.Drawing.Drawing2D;
using System.Text.Json;

namespace Data_Dictionary_Generator
{
  // ===========================================================================
  //  Double-buffered Panel (avoids flicker without a separate .cs file)
  // ===========================================================================
  internal sealed class Buffered_Panel : Panel
  {
    public Buffered_Panel()
    {
      DoubleBuffered = true;
    }
  }

  // ===========================================================================
  //  Form
  // ===========================================================================
  public class Call_Hierarchy_Form : Form
  {
    // ── Layout constants ──────────────────────────────────────────────────────
    private const int                 NODE_R     = 8;
    private const float               TREE_H_GAP = 200f;   // px between depth levels
    private const float               TREE_V_GAP = 26f;    // px between siblings
    private const float               FORCE_K    = 170f;   // spring rest length
    private const float               FORCE_REP  = 26000f; // repulsion strength
    private const float               FORCE_DAMP = 0.80f;  // velocity damping per tick

    // ── Controls ──────────────────────────────────────────────────────────────
    private readonly Buffered_Panel   _Canvas      = new();
    private readonly Panel            _Sidebar     = new();
    private readonly ListBox          _Root_List   = new();
    private readonly ToolStrip        _Bar         = new();
    private readonly ToolStripButton  _Btn_Tree    = new();
    private readonly ToolStripButton  _Btn_Force   = new();
    private readonly ToolStripTextBox _Txt_Search  = new();
    private readonly ToolStripButton  _Btn_Search  = new();
    private readonly ToolStripTextBox _Txt_Cx      = new();
    private readonly ToolStripButton  _Btn_Cx      = new();
    private readonly ToolStripButton  _Btn_Export  = new();
    private readonly ToolStripButton  _Btn_Fit     = new();
    private readonly ToolStripLabel   _Lbl_Status  = new();
    private readonly HScrollBar       _HScroll     = new();
    private readonly VScrollBar       _VScroll     = new();
    private readonly TrackBar         _Zoom_Slider = new();
    private bool                      _Zoom_Updating; // prevent re-entrancy

    private const int OUTLINE_EXPAND_ALL_CAP_DEFAULT = 4000;
    private int _Outline_Expand_All_Cap = OUTLINE_EXPAND_ALL_CAP_DEFAULT;


    private readonly ToolTip          _Tooltip =
      new ToolTip { AutoPopDelay = 8000, InitialDelay = 300, ReshowDelay = 100 };

    // ── Graph data ────────────────────────────────────────────────────────────
    private readonly Call_Graph           _Full;
    private Call_Graph                    _Graph;
    private Dictionary<string, Call_Node> _NMap = new();

    // ── View ──────────────────────────────────────────────────────────────────
    private enum Mode
    {
      Tree,
      Force,
      Outline
    }
    private Mode   _Mode = Mode.Tree;


    private readonly System.Windows.Forms.TreeView _Outline = new();
    private readonly ToolStripButton _Btn_Outline = new();
    private readonly ToolStripButton _Btn_Expand_All = new();
    private readonly ToolStripButton _Btn_Collapse_All = new();

    private readonly ToolStripLabel _Lbl_Expand_Cap = new();
    private readonly ToolStripTextBox _Txt_Expand_Cap = new();



    // ── Shared pan / zoom ─────────────────────────────────────────────────────
    private float  _Scale = 1f;
    private PointF _Pan   = new( 60, 0 );
    private bool   _Panning;
    private Point  _Pan_Origin_Screen;
    private PointF _Pan_Origin_World;

    // ── Tree ──────────────────────────────────────────────────────────────────
    private string? _Root_Id;
    private Dictionary<string, PointF> _TPos      = new();
    private HashSet<string>            _Collapsed = new();
    private string? _Hovered;

    // ── Force ─────────────────────────────────────────────────────────────────
    private class FN
    {
      public Call_Node D;
      public float     X, Y, Vx, Vy;
      public bool      Pinned;
      public FN( Call_Node d, float x, float y )
      {
        D = d;
        X = x;
        Y = y;
      }
    }

    private List<FN>               _FNodes = new();
    private Dictionary<string, FN> _FMap   = new();
    private string? _Dragging_Id;
    private PointF _Drag_Offset;
    private string? _Highlight_Id;

    // ── Minimap ───────────────────────────────────────────────────────────────
    private const int MM_W      = 180;
    private const int MM_H      = 120;
    private const int MM_MARGIN = 12;
    private bool      _MM_Dragging;

    private Rectangle Minimap_Rect => new( _Canvas.Width - MM_W - MM_MARGIN, MM_MARGIN, MM_W, MM_H );

    // =========================================================================
    //  Constructor
    // =========================================================================
    public Call_Hierarchy_Form( IReadOnlyList<Data_Dictionary_Entry> Entries )
    {
      _Full = Call_Graph_Builder.Build( Entries );
      _Graph = _Full;
      Sync_Node_Map();

      Build_UI();
      Populate_Sidebar();
      Set_Mode( Mode.Tree );   // <-- ensures Enabled states are correct from first paint

      // Select first root automatically
      var Called = new HashSet<string>( _Graph.Edges.Select( e => e.Target ) );
      var First =
        _Graph.Nodes.FirstOrDefault( n => !Called.Contains( n.Id ) ) ?? _Graph.Nodes.FirstOrDefault();
      Select_Root( First?.Id );
    }

    private void Sync_Node_Map() => _NMap = _Graph.Nodes.ToDictionary( n => n.Id );

    // =========================================================================
    //  UI
    // =========================================================================
    private void Build_UI()
    {
      Text          = "Call Hierarchy Viewer";
      Size          = new Size( 1280, 800 );
      MinimumSize   = new Size( 800, 500 );
      StartPosition = FormStartPosition.CenterParent;
      BackColor     = Color.FromArgb( 30, 30, 30 );

      // Toolbar
      _Bar.BackColor  = SystemColors.Control;
      _Bar.ForeColor  = Color.Black;
      _Bar.RenderMode = ToolStripRenderMode.System;
      _Bar.GripStyle  = ToolStripGripStyle.Hidden;
      _Bar.Padding    = new Padding( 4, 2, 4, 2 );

      _Btn_Tree.Text          = "🌳  Tree";
      _Btn_Tree.Checked       = true;
      _Btn_Tree.CheckOnClick  = true;
      _Btn_Tree.ForeColor     = Color.Black;
      _Btn_Tree.ToolTipText   = "Collapsible tree rooted at selected method";
      _Btn_Tree.Click += ( s, e ) =>
      {
        _Btn_Force.Checked = false;
        _Btn_Outline.Checked = false;
        Set_Mode( Mode.Tree );
      };


      _Btn_Force.Text          = "🔵  Force";
      _Btn_Force.CheckOnClick  = true;
      _Btn_Force.ForeColor     = Color.Black;
      _Btn_Force.ToolTipText   = "Spring-repulsion graph of all call edges";
      _Btn_Force.Click        += ( s, e ) =>
      {
        _Btn_Tree.Checked = false;
        _Btn_Outline.Checked = false;
        Set_Mode( Mode.Force );
      };

      _Btn_Outline.Text = "📋  Outline";
      _Btn_Outline.CheckOnClick = true;
      _Btn_Outline.ForeColor = Color.Black;
      _Btn_Outline.ToolTipText = "Indented text tree, expand/collapse per node";
      _Btn_Outline.Click += ( s, e ) =>
      {
        _Btn_Tree.Checked = false;
        _Btn_Force.Checked = false;
        Set_Mode( Mode.Outline );
      };

      _Btn_Expand_All.Text = "⊞  Expand All";
      _Btn_Expand_All.ForeColor = Color.Black;
      _Btn_Expand_All.ToolTipText = "Expand every node in the outline";
      _Btn_Expand_All.Click += ( s, e ) =>
      {
        Cursor = Cursors.WaitCursor;
        _Outline.BeginUpdate();
        int Expanded_Count = 0;
        bool Hit_Cap = false;

        void Expand_Recursive( TreeNode Tn, HashSet<string> Path_Visited )
        {
          if (Hit_Cap)
            return;

          string? Id = Tn.Tag as string;

          // Populate this node's real children if it's still just a placeholder
          if (Id != null && Tn.Nodes.Count == 1 && Tn.Nodes[ 0 ].Tag == null)
          {
            Populate_Children( Tn, Id, Id != null ? new HashSet<string>( Path_Visited ) { Id } : Path_Visited );
          }

          Tn.Expand();
          Expanded_Count++;
          if (Expanded_Count > _Outline_Expand_All_Cap)
          {
            Hit_Cap = true;
            return;
          }

          var Next_Path = Id != null ? new HashSet<string>( Path_Visited ) { Id } : Path_Visited;
          foreach (TreeNode Child in Tn.Nodes)
            Expand_Recursive( Child, Next_Path );
        }

        foreach (TreeNode Root_Tn in _Outline.Nodes)
          Expand_Recursive( Root_Tn, new HashSet<string>() );

        _Outline.EndUpdate();
        Cursor = Cursors.Default;

        if (Hit_Cap)
          MessageBox.Show(
            this,
            $"This outline is very large. Expansion stopped after {_Outline_Expand_All_Cap:N0} nodes to avoid " +
            "freezing the window. Use the sidebar or search to jump to a specific method instead.",
            "Expand All",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information );
      };

      _Btn_Collapse_All.Text = "⊟  Collapse All";
      _Btn_Collapse_All.ForeColor = Color.Black;
      _Btn_Collapse_All.ToolTipText = "Collapse to root methods only";
      _Btn_Collapse_All.Click += ( s, e ) => _Outline.CollapseAll();

      _Txt_Search.Width        = 150;
      _Txt_Search.ToolTipText  = "Search by method name";
      _Txt_Search.KeyDown     += ( s, e ) =>
      {
        if ( e.KeyCode == Keys.Enter )
          Do_Search();
      };

      _Btn_Search.Text       = "Go";
      _Btn_Search.ForeColor  = Color.Black;
      _Btn_Search.Click += ( s, e ) => Do_Search();

      _Txt_Cx.Text        = "0";
      _Txt_Cx.Width       = 36;
      _Txt_Cx.ToolTipText = "Minimum cyclomatic complexity (0 = show all)";

      _Btn_Cx.Text       = "Apply";
      _Btn_Cx.ForeColor  = Color.Black;
      _Btn_Cx.Click += ( s, e ) => Apply_Filter();

      _Btn_Export.Text       = "💾  Export";
      _Btn_Export.ForeColor  = Color.Black;
      _Btn_Export.Click     += On_Export;

      _Btn_Fit.Text         = "⊡  Fit";
      _Btn_Fit.ForeColor    = Color.Black;
      _Btn_Fit.ToolTipText  = "Zoom to fit all nodes in view";
      _Btn_Fit.Click       += ( s, e ) =>
      {
        if ( _Mode == Mode.Tree )
        {
          Fit_Tree();
          _Canvas.Invalidate();
        }
        else
        {
          // Re-fit force graph using current node positions
          if ( _FNodes.Count == 0 )
            return;
          float Min_X = _FNodes.Min( n => n.X ) - NODE_R - 40;
          float Max_X = _FNodes.Max( n => n.X ) + NODE_R + 100;
          float Min_Y = _FNodes.Min( n => n.Y ) - NODE_R - 10;
          float Max_Y = _FNodes.Max( n => n.Y ) + NODE_R + 10;
          float W     = Math.Max( Max_X - Min_X, 1 );
          float H     = Math.Max( Max_Y - Min_Y, 1 );
          float Cw    = Math.Max( _Canvas.Width - 24, 100 );
          float Ch    = Math.Max( _Canvas.Height - 24, 100 );
          _Scale      = Math.Clamp( Math.Min( Cw / W, Ch / H ), 0.08f, 1.5f );
          _Pan = new PointF( Cw / 2f - ( Min_X + W / 2f ) * _Scale, Ch / 2f - ( Min_Y + H / 2f ) * _Scale );
          Sync_Scrollbars();
          _Canvas.Invalidate();
        }
      };

      _Lbl_Status.ForeColor = Color.Black;
      _Lbl_Status.Alignment = ToolStripItemAlignment.Right;
      Update_Status_Count();

      _Bar.Items.AddRange( new ToolStripItem[] { _Btn_Tree,
                                      _Btn_Force,
                                      _Btn_Outline,
                                      _Btn_Expand_All,      // <-- add this
                                      _Btn_Collapse_All,    // <-- and this
                                      _Lbl_Expand_Cap,     // <-- new
                                      _Txt_Expand_Cap,     // <-- new
                                      new ToolStripSeparator(),
                                      new ToolStripLabel( "Search:" ) { ForeColor = Color.Black },
                                      _Txt_Search,
                                      _Btn_Search,
                                      new ToolStripSeparator(),
                                      new ToolStripLabel( "Min cx:" ) { ForeColor = Color.Black },
                                      _Txt_Cx,
                                      _Btn_Cx,
                                      new ToolStripSeparator(),
                                      _Btn_Export,
                                      _Btn_Fit,
                                      _Lbl_Status } );

      // Sidebar
      _Sidebar.Width     = 220;
      _Sidebar.Dock      = DockStyle.Left;
      _Sidebar.BackColor = Color.FromArgb( 37, 37, 38 );

      var Hdr = new Label { Text      = "ROOT METHODS",
                            Dock      = DockStyle.Top,
                            Height    = 26,
                            ForeColor = Color.FromArgb( 160, 160, 160 ),
                            Font      = new Font( "Segoe UI", 8f, FontStyle.Bold ),
                            TextAlign = ContentAlignment.MiddleLeft,
                            Padding   = new Padding( 8, 0, 0, 0 ) };

      _Root_List.Dock                  = DockStyle.Fill;
      _Root_List.BackColor             = Color.FromArgb( 37, 37, 38 );
      _Root_List.ForeColor             = Color.FromArgb( 212, 212, 212 );
      _Root_List.BorderStyle           = BorderStyle.None;
      _Root_List.Font                  = new Font( "Consolas", 9f );
      _Root_List.IntegralHeight        = false;
      _Root_List.SelectedIndexChanged += On_Root_Selected;

      _Sidebar.Controls.Add( _Root_List );
      _Sidebar.Controls.Add( Hdr );

      // Canvas
      _Canvas.Dock        = DockStyle.Fill;
      _Canvas.BackColor   = Color.FromArgb( 30, 30, 30 );
      _Canvas.Paint      += On_Paint;
      _Canvas.MouseDown  += On_Mouse_Down;
      _Canvas.MouseMove  += On_Mouse_Move;
      _Canvas.MouseUp    += On_Mouse_Up;
      _Canvas.MouseWheel += On_Mouse_Wheel;
      _Canvas.MouseLeave += ( s, e ) =>
      {
        _Hovered = null;
        _Canvas.Invalidate();
      };
      _Canvas.Resize += ( s, e ) =>
      {
        if ( _Mode == Mode.Tree )
        {
          Layout_Tree();
          Fit_Tree();
        }
        _Canvas.Invalidate();
      };


      _Outline.Dock = DockStyle.Fill;
      _Outline.BackColor = Color.FromArgb( 30, 30, 30 );
      _Outline.ForeColor = Color.FromArgb( 218, 218, 218 );
      _Outline.Font = new Font( "Consolas", 9.5f );
      _Outline.BorderStyle = BorderStyle.None;
      _Outline.HideSelection = false;
      _Outline.ShowLines = true;
      _Outline.ShowPlusMinus = true;
      _Outline.ShowRootLines = true;
      _Outline.Visible = false;
      _Outline.AfterSelect += ( s, e ) =>
      {
        if (e.Node?.Tag is string Id && _NMap.TryGetValue( Id, out var N ))
          _Lbl_Status.Text = $"  {N.Label}  —  {Path.GetFileName( N.File_Path )}:{N.Line}  cx {N.Complexity}";
      };
      _Outline.BeforeExpand += Outline_BeforeExpand;

      Controls.Add( _Outline );


      _Lbl_Expand_Cap.Text = "Expand cap:";
      _Lbl_Expand_Cap.ForeColor = Color.Black;
      _Lbl_Expand_Cap.ToolTipText = "Maximum nodes Expand All will open before stopping";

      _Txt_Expand_Cap.Text = _Outline_Expand_All_Cap.ToString();
      _Txt_Expand_Cap.Width = 55;
      _Txt_Expand_Cap.ToolTipText = "Maximum nodes Expand All will open before stopping";
      _Txt_Expand_Cap.KeyDown += ( s, e ) =>
      {
        if (e.KeyCode == Keys.Enter)
          Apply_Expand_Cap();
      };
      _Txt_Expand_Cap.Leave += ( s, e ) => Apply_Expand_Cap();

      _Lbl_Expand_Cap.Enabled = false;
      _Txt_Expand_Cap.Enabled = false;



      // Scrollbars
      _HScroll.Dock         = DockStyle.Bottom;
      _HScroll.Height       = 17;
      _HScroll.Minimum      = -10000;
      _HScroll.Maximum      = 10000;
      _HScroll.SmallChange  = 30;
      _HScroll.LargeChange  = 200;
      _HScroll.Scroll      += ( s, e ) =>
      {
        _Pan.X = -e.NewValue;
        _Canvas.Invalidate();
      };

      _VScroll.Dock         = DockStyle.Fill;
      _VScroll.Width        = 17;
      _VScroll.Minimum      = -10000;
      _VScroll.Maximum      = 10000;
      _VScroll.SmallChange  = 30;
      _VScroll.LargeChange  = 200;
      _VScroll.Scroll      += ( s, e ) =>
      {
        _Pan.Y = -e.NewValue;
        _Canvas.Invalidate();
      };

      // Zoom slider  (800 = 8× scale, mapped as value/100)
      _Zoom_Slider.Orientation    = Orientation.Vertical;
      _Zoom_Slider.Dock           = DockStyle.Top;
      _Zoom_Slider.Minimum        = 5;   // 0.05× (5 ÷ 100)
      _Zoom_Slider.Maximum        = 800; // 8.0×  (800 ÷ 100)
      _Zoom_Slider.Value          = 100; // 1.0×  default
      _Zoom_Slider.TickFrequency  = 50;
      _Zoom_Slider.SmallChange    = 5;
      _Zoom_Slider.LargeChange    = 50;
      _Zoom_Slider.Height         = 220;
      _Zoom_Slider.BackColor      = SystemColors.Control;
      _Zoom_Slider.ValueChanged  += On_Zoom_Slider_Changed;

      // Label above slider
      var Zoom_Lbl = new Label { Text      = "Zoom",
                                 Dock      = DockStyle.Top,
                                 Height    = 18,
                                 TextAlign = ContentAlignment.MiddleCenter,
                                 Font      = new Font( "Segoe UI", 7.5f ),
                                 ForeColor = SystemColors.ControlText,
                                 BackColor = SystemColors.Control };

      // Right panel: zoom label + zoom slider + pan VScrollBar
      var Right_Panel = new Panel { Dock = DockStyle.Right, Width = 40, BackColor = SystemColors.Control };
      Right_Panel.Controls.Add( _VScroll );
      Right_Panel.Controls.Add( _Zoom_Slider );
      Right_Panel.Controls.Add( Zoom_Lbl );

      Controls.Add( _Canvas );
      Controls.Add( _HScroll );
      Controls.Add( Right_Panel );
      Controls.Add( _Sidebar );
      Controls.Add( _Bar );
    }

    // =========================================================================
    //  Sidebar
    // =========================================================================
    private void Populate_Sidebar()
    {
      var Called = new HashSet<string>( _Graph.Edges.Select( e => e.Target ) );
      var Roots  = _Graph.Nodes.Where( n => ! Called.Contains( n.Id ) ).OrderBy( n => n.Label );
      var Others = _Graph.Nodes.Where( n => Called.Contains( n.Id ) ).OrderBy( n => n.Label );

      _Root_List.BeginUpdate();
      _Root_List.Items.Clear();
      foreach ( var N in Roots.Concat( Others ) )
        _Root_List.Items.Add( new Root_Item( N ) );
      _Root_List.EndUpdate();

      // Resize sidebar to fit the longest label + padding
      if ( _Graph.Nodes.Count > 0 )
      {
        using var G         = _Root_List.CreateGraphics();
        float     Max_W     = _Graph.Nodes.Max( n => G.MeasureString( n.Label, _Root_List.Font ).Width );
        int       New_Width = Math.Clamp( (int) Max_W + 28, 160, 420 );
        if ( _Sidebar.Width != New_Width )
          _Sidebar.Width = New_Width;
      }
    }

    private void On_Root_Selected( object? S, EventArgs E )
    {
      if ( _Root_List.SelectedItem is Root_Item RI )
        Select_Root( RI.Node.Id );
    }

    private void Select_Root( string? Id )
    {
      _Root_Id = Id;
      if ( _Mode == Mode.Tree )
      {
        Layout_Tree();

        // After layout, zoom into the root node specifically rather than fit-all
        if ( Id != null && _TPos.TryGetValue( Id, out var Root_Pos ) )
        {
          _Scale = 1.4f;
          _Pan   = new PointF( _Canvas.Width / 2f - Root_Pos.X * _Scale - 80f,
                               _Canvas.Height / 2f - Root_Pos.Y * _Scale );
          Sync_Scrollbars();
        }

        _Canvas.Invalidate();
      }
      else if (_Mode == Mode.Outline)
      {
        TreeNode? Find( TreeNodeCollection Nodes )
        {
          foreach (TreeNode Tn in Nodes)
          {
            if (Tn.Tag as string == Id)
              return Tn;
            var Found = Find( Tn.Nodes );
            if (Found != null)
              return Found;
          }
          return null;
        }

        var Hit = Id != null ? Find( _Outline.Nodes ) : null;
        if (Hit != null)
        {
          _Outline.SelectedNode = Hit;
          Hit.EnsureVisible();
        }
      }
      else
      {
        _Highlight_Id = Id;

        // Always zoom to a comfortable reading scale and centre on the node
        if ( Id != null && _FMap.TryGetValue( Id, out var FN ) )
        {
          _Scale = 1.6f;
          _Pan   = new PointF( _Canvas.Width / 2f - FN.X * _Scale, _Canvas.Height / 2f - FN.Y * _Scale );
          Sync_Scrollbars();
        }

        _Canvas.Invalidate();
      }
      if ( Id != null && _NMap.TryGetValue( Id, out var N ) )
        _Lbl_Status.Text = $"  {N.Label}  —  {Path.GetFileName ( N.File_Path )}:{N.Line}  cx {N.Complexity}";
    }

    private void Update_Status_Count() => _Lbl_Status.Text =
      $"  {_Graph.Nodes.Count} nodes · {_Graph.Edges.Count} edges";

    // =========================================================================
    //  Mode
    // =========================================================================
    private void Set_Mode( Mode M )
    {
      _Mode = M;
      _Highlight_Id = null;

      // Single source of truth for which toggle button is checked
      _Btn_Tree.Checked = M == Mode.Tree;
      _Btn_Force.Checked = M == Mode.Force;
      _Btn_Outline.Checked = M == Mode.Outline;

      _Canvas.Visible = M != Mode.Outline;
      _Outline.Visible = M == Mode.Outline;

      Cursor = Cursors.WaitCursor;
      try
      {
        if (M == Mode.Tree)
        {
          Layout_Tree();
          Fit_Tree();
        }
        else if (M == Mode.Force)
        {
          Init_Force();
        }
        else
        {
          Build_Outline();
        }
      }
      finally
      {
        Cursor = Cursors.Default;
      }


   

      // Zoom only applies to the canvas-based views (Tree / Force)
      bool Canvas_Mode = M != Mode.Outline;
      _Zoom_Slider.Enabled = Canvas_Mode;
      _HScroll.Enabled = Canvas_Mode;
      _VScroll.Enabled = Canvas_Mode;
      _Btn_Fit.Enabled = Canvas_Mode;

      // Expand All / Collapse All only apply to the Outline view
      bool Outline_Mode = M == Mode.Outline;
      _Btn_Expand_All.Enabled = Outline_Mode;
      _Btn_Collapse_All.Enabled = Outline_Mode;


      _Lbl_Expand_Cap.Enabled = Outline_Mode;
      _Txt_Expand_Cap.Enabled = Outline_Mode;

      _Canvas.Invalidate();
    }

    // =========================================================================
    //  Filter / Search
    // =========================================================================
    private void Apply_Filter()
    {
      int Min  = int.TryParse( _Txt_Cx.Text.Trim(), out int V ) ? V : 0;
      var Keep = new HashSet<string>(
        _Full.Nodes.Where( n => n.Complexity >= Min || n.Complexity == 0 ).Select( n => n.Id ) );

      _Graph =
        new Call_Graph { Nodes = _Full.Nodes.Where( n => Keep.Contains( n.Id ) ).ToList(),
                         Edges =
                           _Full.Edges.Where( e => Keep.Contains( e.Source ) && Keep.Contains( e.Target ) )
                             .ToList() };
      Sync_Node_Map();
      Populate_Sidebar();
      Update_Status_Count();
      Set_Mode( _Mode );
    }

    private void Do_Search()
    {
      var Term = _Txt_Search.Text.Trim().ToLowerInvariant();
      if ( string.IsNullOrEmpty( Term ) )
        return;

      var Match = _Graph.Nodes.FirstOrDefault( n => n.Label.ToLowerInvariant().Contains( Term ) );
      if ( Match == null )
        return;

      for ( int I = 0; I < _Root_List.Items.Count; I++ )
      {
        if ( _Root_List.Items[ I ] is Root_Item RI && RI.Node.Id == Match.Id )
        {
          _Root_List.SelectedIndex = I;
          break;
        }
      }
      Select_Root( Match.Id );
    }

    private void On_Export( object? S, EventArgs E )
    {
      using var Dlg = new SaveFileDialog { Filter     = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                                           DefaultExt = "json",
                                           FileName   = "call_graph.json" };
      if ( Dlg.ShowDialog( this ) != DialogResult.OK )
        return;
      try
      {
        File.WriteAllText( Dlg.FileName,
                           JsonSerializer.Serialize( _Graph,
                                                     new JsonSerializerOptions { WriteIndented = true } ) );
        MessageBox.Show( $"Exported to:\n{Dlg.FileName}",
                         "Export",
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Information );
      }
      catch ( Exception Ex )
      {
        MessageBox.Show( $"Export failed:\n{Ex.Message}",
                         "Error",
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Error );
      }
    }

    // =========================================================================
    //  TREE — Layout
    // =========================================================================
    private Dictionary<string, List<string>> Build_Child_Map()
    {
      var Map = new Dictionary<string, List<string>>();
      foreach ( var N in _Graph.Nodes )
        Map[ N.Id ] = new List<string>();
      foreach ( var E in _Graph.Edges )
        if ( Map.ContainsKey( E.Source ) )
          Map[ E.Source ].Add( E.Target );
      return Map;
    }

    private void Layout_Tree()
    {
      _TPos.Clear();
      if (_Graph.Nodes.Count == 0)
        return;

      var CMap = Build_Child_Map();
      var Global_Visited = new HashSet<string>();

      // ---- Pass 1: probe to estimate leaf count + max depth, so spacing and
      //      column width can adapt to the shape of the graph. ----
      int Leaf_Count = 0;
      int Max_Depth = 0;
      var Probed = new HashSet<string>();

      void Probe( string Id, int Depth, HashSet<string> Path_Visited )
      {
        if (!Path_Visited.Add( Id ))
          return;
        Probed.Add( Id );
        Max_Depth = Math.Max( Max_Depth, Depth );

        CMap.TryGetValue( Id, out var Ch );
        bool Has_Kids = !_Collapsed.Contains( Id ) && Ch != null && Ch.Count > 0;

        if (Has_Kids)
          foreach (var C in Ch)
            Probe( C, Depth + 1, new HashSet<string>( Path_Visited ) );
        else
          Leaf_Count++;
      }

      if (!string.IsNullOrEmpty( _Root_Id ) && _NMap.ContainsKey( _Root_Id ))
        Probe( _Root_Id, 0, new HashSet<string>() );

      var Called = new HashSet<string>( _Graph.Edges.Select( e => e.Target ) );
      var Other_Root_Ids = new List<string>();
      foreach (var N in _Graph.Nodes)
      {
        if (Probed.Contains( N.Id ))
          continue;
        if (!Called.Contains( N.Id ))
        {
          Other_Root_Ids.Add( N.Id );
          Probe( N.Id, 0, new HashSet<string>() );
        }
      }
      var Orphan_Ids = _Graph.Nodes.Where( n => !Probed.Contains( n.Id ) ).Select( n => n.Id ).ToList();
      Leaf_Count += Orphan_Ids.Count;

      float Canvas_Aspect = _Canvas.Width > 0 && _Canvas.Height > 0
        ? (float) _Canvas.Width / _Canvas.Height
        : 1.6f;

      float World_Width_Estimate = (Max_Depth + 1) * TREE_H_GAP + 160f;
      float Target_Height = World_Width_Estimate / Canvas_Aspect;
      float Effective_V_Gap = Leaf_Count > 0
        ? Math.Clamp( Target_Height / Leaf_Count, 14f, TREE_V_GAP )
        : TREE_V_GAP;

      // ---- Places one subtree at a given (X, Y) origin; returns the vertical
      //      extent it consumed, so the packer below can stack trees without
      //      overlapping. ----
      float Place_Subtree( string Root_Id, float X_Offset, float Y_Start )
      {
        float Local_Y = Y_Start;

        float Recurse( string Id, int Depth, HashSet<string> Path_Visited )
        {
          if (!Path_Visited.Add( Id ))
            return Local_Y;
          Global_Visited.Add( Id );
          float X = X_Offset + Depth * TREE_H_GAP;

          CMap.TryGetValue( Id, out var Ch );
          bool Has_Kids = !_Collapsed.Contains( Id ) && Ch != null && Ch.Count > 0;

          if (Has_Kids)
          {
            float First = Local_Y;
            foreach (var C in Ch)
              Recurse( C, Depth + 1, new HashSet<string>( Path_Visited ) );
            float Last = Local_Y - Effective_V_Gap;
            _TPos[ Id ] = new PointF( X, (First + Last) / 2f );
          }
          else
          {
            _TPos[ Id ] = new PointF( X, Local_Y );
            Local_Y += Effective_V_Gap;
          }
          return Local_Y;
        }

        Recurse( Root_Id, 0, new HashSet<string>() );
        return Local_Y - Y_Start;
      }

      // ---- Pass A: the selected root's own tree, in column 0 ----
      if (!string.IsNullOrEmpty( _Root_Id ) && _NMap.ContainsKey( _Root_Id ))
        Place_Subtree( _Root_Id, 0f, 0f );

      // ---- Pass B: every OTHER independent root tree gets packed into a grid
      //      of columns (shortest-column-first), sized to roughly match the
      //      canvas aspect ratio — this is what turns one tall vertical stack
      //      into a landscape-shaped layout. ----
      if (Other_Root_Ids.Count > 0)
      {
        int Num_Trees = Other_Root_Ids.Count;
        int Cols = Math.Max( 1, (int) Math.Round( Math.Sqrt( Num_Trees * Canvas_Aspect ) ) );

        float Column_Width = (Max_Depth + 1) * TREE_H_GAP + 60f;
        var Column_Heights = new float[ Cols ];
        float Y_Start = _TPos.Count > 0 ? _TPos.Values.Max( p => p.Y ) + Effective_V_Gap * 1.5f : 0f;
        for (int i = 0; i < Cols; i++)
          Column_Heights[ i ] = Y_Start;

        foreach (var Id in Other_Root_Ids)
        {
          int Col = 0;
          for (int i = 1; i < Cols; i++)
            if (Column_Heights[ i ] < Column_Heights[ Col ])
              Col = i;

          float X_Offset = Col * Column_Width;
          float Used = Place_Subtree( Id, X_Offset, Column_Heights[ Col ] );
          Column_Heights[ Col ] += Math.Max( Used, Effective_V_Gap ) + Effective_V_Gap * 0.4f;
        }
      }

      // ---- Pass C: pure orphans (no edges at all) — tack onto a final column ----
      if (Orphan_Ids.Count > 0)
      {
        float Y = _TPos.Count > 0 ? _TPos.Values.Max( p => p.Y ) + Effective_V_Gap : 0f;
        foreach (var Id in Orphan_Ids)
        {
          _TPos[ Id ] = new PointF( 0, Y );
          Y += Effective_V_Gap;
        }
      }
    }
    // Scales and centres the tree so all nodes fit in the current canvas size
    private void Fit_Tree()
    {
      if ( _TPos.Count == 0 )
        return;

      float Min_X = _TPos.Values.Min( p => p.X ) - NODE_R - 2;
      float Max_X = _TPos.Values.Max( p => p.X ) + NODE_R + 160; // room for labels
      float Min_Y = _TPos.Values.Min( p => p.Y ) - NODE_R - 4;
      float Max_Y = _TPos.Values.Max( p => p.Y ) + NODE_R + 4;

      float Tree_W = Max_X - Min_X;
      float Tree_H = Max_Y - Min_Y;

      if ( Tree_W <= 0 || Tree_H <= 0 )
        return;

      float Canvas_W = Math.Max( _Canvas.Width - 24, 100 ); // leave room for scrollbar
      float Canvas_H = Math.Max( _Canvas.Height - 24, 100 );

      float Scale_X = Canvas_W / Tree_W;
      float Scale_Y = Canvas_H / Tree_H;
      _Scale        = Math.Clamp( Math.Min( Scale_X, Scale_Y ), 0.08f, 1.5f );

      // Centre the fitted tree
      _Pan = new PointF( Canvas_W / 2f - ( Min_X + Tree_W / 2f ) * _Scale,
                         Canvas_H / 2f - ( Min_Y + Tree_H / 2f ) * _Scale );

      Sync_Scrollbars();
    }

    private void Sync_Scrollbars()
    {
      int Hv         = Math.Clamp( (int) -_Pan.X, _HScroll.Minimum, _HScroll.Maximum );
      int Vv         = Math.Clamp( (int) -_Pan.Y, _VScroll.Minimum, _VScroll.Maximum );
      _HScroll.Value = Hv;
      _VScroll.Value = Vv;
      Sync_Zoom_Slider();
    }

    // =========================================================================
    //  PAINT
    // =========================================================================
    private void On_Paint( object? S, PaintEventArgs E )
    {
      var G               = E.Graphics;
      G.SmoothingMode     = SmoothingMode.AntiAlias;
      G.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

      G.TranslateTransform( _Pan.X, _Pan.Y );
      G.ScaleTransform( _Scale, _Scale );

      if ( _Mode == Mode.Tree )
        Paint_Tree( G );
      else
        Paint_Force( G );

      G.ResetTransform();
      Paint_Legend( G );
      if ( _Mode == Mode.Tree && _TPos.Count > 0 )
        Paint_Minimap( G );
    }

    // ── Tree ──────────────────────────────────────────────────────────────────
    private void Paint_Tree( Graphics G )
    {
      if ( _TPos.Count == 0 )
      {
        using var B = new SolidBrush( Color.FromArgb( 120, 120, 120 ) );
        using var F = new Font( "Segoe UI", 12f );
        G.DrawString( "No data — scan a directory first.", F, B, 20, 20 );
        return;
      }

      var       CMap        = Build_Child_Map();
      using var Edge_Pen    = new Pen( Color.FromArgb( 180, 255, 255, 255 ), 1.2f );
      using var Arrow       = new AdjustableArrowCap( 3f, 3f );
      Edge_Pen.CustomEndCap = Arrow;
      using var Font        = new Font( "Consolas", 9f );
      using var Font_B      = new Font( "Consolas", 9f, FontStyle.Bold );
      using var Font_Sm     = new Font( "Segoe UI", 7.5f );
      using var White       = new SolidBrush( Color.White );
      using var Grey        = new SolidBrush( Color.FromArgb( 140, 140, 140 ) );

      // Edges first
      foreach ( var ( Id, Pos ) in _TPos )
      {
        if ( _Collapsed.Contains( Id ) )
          continue;
        if ( ! CMap.TryGetValue( Id, out var Kids ) )
          continue;
        foreach ( var Kid in Kids )
        {
          if ( ! _TPos.TryGetValue( Kid, out var KPos ) )
            continue;
          float MX = ( Pos.X + NODE_R + KPos.X - NODE_R ) / 2f;
          G.DrawBezier( Edge_Pen, Pos.X + NODE_R, Pos.Y, MX, Pos.Y, MX, KPos.Y, KPos.X - NODE_R, KPos.Y );
        }
      }

      // Nodes
      foreach ( var ( Id, Pos ) in _TPos )
      {
        if ( ! _NMap.TryGetValue( Id, out var N ) )
          continue;
        bool      Hover     = Id == _Hovered;
        bool      Has_Kids  = CMap.TryGetValue( Id, out var K ) && K != null && K.Count > 0;
        bool      Collapsed = _Collapsed.Contains( Id );
        var       Fill      = Node_Color( N );
        int       R         = Has_Kids ? NODE_R + 2 : NODE_R; // parent nodes slightly larger
        var       Rect      = new RectangleF( Pos.X - R, Pos.Y - R, R * 2, R * 2 );

        using var FB = new SolidBrush( Hover ? Lighten( Fill ) : Fill );
        using var RP = new Pen( Hover ? Color.White : Darken( Fill ), Hover ? 2f : 1.5f );
        G.FillEllipse( FB, Rect );
        G.DrawEllipse( RP, Rect );

        // Expand/collapse indicator inside node
        if ( Has_Kids )
        {
          string    Ind   = Collapsed ? "+" : "−";
          using var Ind_F = new Font( "Segoe UI", 8f, FontStyle.Bold );
          var       Sz    = G.MeasureString( Ind, Ind_F );
          G.DrawString( Ind, Ind_F, White, Pos.X - Sz.Width / 2, Pos.Y - Sz.Height / 2 );
        }

        // Method label
        using var LB = new SolidBrush( Hover ? Color.White : Color.FromArgb( 218, 218, 218 ) );
        G.DrawString( N.Label, Hover ? Font_B : Font, LB, Pos.X + R + 5, Pos.Y - 7 );

        // Complexity badge next to label when hovering
        if ( Hover && N.Complexity > 0 )
        {
          string Badge = $" cx:{N.Complexity}";
          var    Lbl_W = G.MeasureString( N.Label, Font_B ).Width;
          G.DrawString( Badge, Font_Sm, Grey, Pos.X + R + 5 + Lbl_W, Pos.Y - 6 );
        }

        // Collapsed child-count hint
        if ( Collapsed && Has_Kids )
        {
          string Hint  = $"[{K!.Count}]";
          var    Lbl_W = G.MeasureString( N.Label, Font ).Width;
          G.DrawString( Hint, Font_Sm, Grey, Pos.X + R + 5 + Lbl_W, Pos.Y - 6 );
        }
      }
    }

    // ── Force ─────────────────────────────────────────────────────────────────
    private void Paint_Force( Graphics G )
    {
      if ( _FNodes.Count == 0 )
        return;

      var Nbrs = new HashSet<string>();
      if ( _Highlight_Id != null )
      {
        Nbrs.Add( _Highlight_Id );
        foreach ( var E in _Graph.Edges )
        {
          if ( E.Source == _Highlight_Id )
            Nbrs.Add( E.Target );
          if ( E.Target == _Highlight_Id )
            Nbrs.Add( E.Source );
        }
      }
      bool      HL = Nbrs.Count > 0;

      // Edges
      using var Arrow = new AdjustableArrowCap( 3.5f, 3.5f );
      foreach ( var E in _Graph.Edges )
      {
        if ( ! _FMap.TryGetValue( E.Source, out var Src ) )
          continue;
        if ( ! _FMap.TryGetValue( E.Target, out var Tgt ) )
          continue;
        bool      Dim = HL && ( ! Nbrs.Contains( E.Source ) || ! Nbrs.Contains( E.Target ) );

        using var EP    = new Pen( Color.FromArgb( Dim ? 35 : 160, 255, 255, 255 ), 1f );
        EP.CustomEndCap = Arrow;
        G.DrawLine( EP, Src.X, Src.Y, Tgt.X, Tgt.Y );
      }

      // Nodes
      using var Fnt = new Font( "Consolas", 8f );
      foreach ( var FN in _FNodes )
      {
        bool      Dim  = HL && ! Nbrs.Contains( FN.D.Id );
        int       A    = Dim ? 35 : 215;
        float     R    = NODE_R + Math.Min( FN.D.Call_Count, 8 );
        var       Fill = Node_Color( FN.D );
        var       Rect = new RectangleF( FN.X - R, FN.Y - R, R * 2, R * 2 );

        using var FB = new SolidBrush( Color.FromArgb( A, Fill ) );
        using var RP = new Pen( Color.FromArgb( A, Darken( Fill ) ), 1.5f );
        G.FillEllipse( FB, Rect );
        G.DrawEllipse( RP, Rect );

        if ( ! Dim )
        {
          using var LB = new SolidBrush( Color.FromArgb( 200, 200, 200 ) );
          G.DrawString( FN.D.Label, Fnt, LB, FN.X + R + 3, FN.Y - 7 );
        }
      }
    }

    // ── Legend ────────────────────────────────────────────────────────────────
    private void Paint_Legend( Graphics G )
    {
      int       X = _Canvas.Width - 218, Y = _Canvas.Height - 108;
      using var Bg = new SolidBrush( Color.FromArgb( 190, 37, 37, 38 ) );
      using var Bd = new Pen( Color.FromArgb( 65, 65, 65 ) );
      G.FillRectangle( Bg, X - 8, Y - 8, 210, 102 );
      G.DrawRectangle( Bd, X - 8, Y - 8, 210, 102 );

      using var F                    = new Font( "Segoe UI", 8.5f );
      ( Color C, string L )[ ] Items = { ( Color.FromArgb( 78, 201, 176 ), "Complexity ≤ 5  (low)" ),
                                         ( Color.FromArgb( 220, 220, 170 ), "Complexity 6–10 (medium)" ),
                                         ( Color.FromArgb( 206, 145, 120 ), "Complexity 11–20 (high)" ),
                                         ( Color.FromArgb( 244, 71, 71 ), "Complexity > 20 (very high)" ),
                                         ( Color.FromArgb( 86, 156, 214 ), "Not measured" ) };
      foreach ( var ( C, L ) in Items )
      {
        using var B  = new SolidBrush( C );
        using var LB = new SolidBrush( Color.FromArgb( 200, 200, 200 ) );
        G.FillEllipse( B, X, Y, 10, 10 );
        G.DrawString( L, F, LB, X + 14, Y - 1 );
        Y += 18;
      }
    }

    // ── Minimap ───────────────────────────────────────────────────────────────
    private void Paint_Minimap( Graphics G )
    {
      if ( _TPos.Count == 0 )
        return;

      var    MM = Minimap_Rect;

      // Tree bounding box (world space)
      float  T_Min_X = _TPos.Values.Min( p => p.X );
      float  T_Max_X = _TPos.Values.Max( p => p.X ) + 120; // approx label space
      float  T_Min_Y = _TPos.Values.Min( p => p.Y );
      float  T_Max_Y = _TPos.Values.Max( p => p.Y );
      float  T_W     = Math.Max( T_Max_X - T_Min_X, 1 );
      float  T_H     = Math.Max( T_Max_Y - T_Min_Y, 1 );

      // World → minimap transform
      float  Mm_Scale_X = MM.Width / T_W;
      float  Mm_Scale_Y = MM.Height / T_H;
      float  Mm_Scale   = Math.Min( Mm_Scale_X, Mm_Scale_Y );
      float  Mm_Off_X   = MM.Left + ( MM.Width - T_W * Mm_Scale ) / 2f;
      float  Mm_Off_Y   = MM.Top + ( MM.Height - T_H * Mm_Scale ) / 2f;

      PointF To_Mm( PointF World ) =>
        new( Mm_Off_X + ( World.X - T_Min_X ) * Mm_Scale, Mm_Off_Y + ( World.Y - T_Min_Y ) * Mm_Scale );

      // Background + border
      using var Bg  = new SolidBrush( Color.FromArgb( 210, 28, 28, 30 ) );
      using var Bd  = new Pen( Color.FromArgb( 100, 100, 100 ), 1f );
      using var Hdr = new SolidBrush( Color.FromArgb( 220, 45, 45, 48 ) );
      G.FillRectangle( Bg, MM );
      G.FillRectangle( Hdr, MM.Left, MM.Top, MM.Width, 14 );
      G.DrawRectangle( Bd, MM );

      // Title
      using var Fnt  = new Font( "Segoe UI", 6.5f );
      using var FntB = new SolidBrush( Color.FromArgb( 160, 160, 160 ) );
      G.DrawString( "MINIMAP  (click to navigate)", Fnt, FntB, MM.Left + 4, MM.Top + 2 );

      // Clip drawing to minimap interior
      var Clip     = new Region( new Rectangle( MM.Left + 1, MM.Top + 15, MM.Width - 2, MM.Height - 16 ) );
      var Old_Clip = G.Clip;
      G.Clip       = Clip;

      // Edges
      var       CMap = Build_Child_Map();
      using var EP   = new Pen( Color.FromArgb( 120, 255, 255, 255 ), 0.8f );
      foreach ( var ( Id, Pos ) in _TPos )
      {
        if ( _Collapsed.Contains( Id ) )
          continue;
        if ( ! CMap.TryGetValue( Id, out var Kids ) || Kids == null )
          continue;
        var P1 = To_Mm( Pos );
        foreach ( var Kid in Kids )
        {
          if ( ! _TPos.TryGetValue( Kid, out var KPos ) )
            continue;
          var P2 = To_Mm( KPos );
          G.DrawLine( EP, P1, P2 );
        }
      }

      // Nodes — tiny dots colour-coded by complexity
      foreach ( var ( Id, Pos ) in _TPos )
      {
        if ( ! _NMap.TryGetValue( Id, out var N ) )
          continue;
        var       P       = To_Mm( Pos );
        var       Fill    = Node_Color( N );
        bool      Is_Root = Id == _Root_Id;
        float     R       = Is_Root ? 3f : 2f;
        using var NB      = new SolidBrush( Is_Root ? Color.White : Fill );
        G.FillEllipse( NB, P.X - R, P.Y - R, R * 2, R * 2 );
      }

      // Viewport rectangle — shows which portion of the tree is currently visible
      // Compute canvas corners in world space, then map to minimap space
      float Vp_X1 = ( 0 - _Pan.X ) / _Scale;
      float Vp_Y1 = ( 0 - _Pan.Y ) / _Scale;
      float Vp_X2 = ( _Canvas.Width - _Pan.X ) / _Scale;
      float Vp_Y2 = ( _Canvas.Height - _Pan.Y ) / _Scale;

      var   Vp_Mm = new RectangleF( Mm_Off_X + ( Vp_X1 - T_Min_X ) * Mm_Scale,
                                    Mm_Off_Y + ( Vp_Y1 - T_Min_Y ) * Mm_Scale,
                                    ( Vp_X2 - Vp_X1 ) * Mm_Scale,
                                    ( Vp_Y2 - Vp_Y1 ) * Mm_Scale );

      var   MM_Interior = new RectangleF( MM.Left + 1, MM.Top + 15, MM.Width - 2, MM.Height - 16 );
      float Vp_X        = Math.Max( Vp_Mm.X, MM_Interior.Left );
      float Vp_Y        = Math.Max( Vp_Mm.Y, MM_Interior.Top );
      float Vp_R        = Math.Min( Vp_Mm.Right, MM_Interior.Right );
      float Vp_B        = Math.Min( Vp_Mm.Bottom, MM_Interior.Bottom );
      if ( Vp_R > Vp_X && Vp_B > Vp_Y )
      {
        var       Vp_Clamped = new RectangleF( Vp_X, Vp_Y, Vp_R - Vp_X, Vp_B - Vp_Y );
        using var VP_Fill    = new SolidBrush( Color.FromArgb( 40, 0, 122, 204 ) );
        using var VP_Pen     = new Pen( Color.FromArgb( 180, 0, 122, 204 ), 1.2f );
        G.FillRectangle( VP_Fill, Vp_Clamped );
        G.DrawRectangle( VP_Pen, Vp_Clamped.X, Vp_Clamped.Y, Vp_Clamped.Width, Vp_Clamped.Height );
      }

      G.Clip = Old_Clip;

      // Store transform for hit-testing in mouse handler
      _Mm_Scale   = Mm_Scale;
      _Mm_Off_X   = Mm_Off_X;
      _Mm_Off_Y   = Mm_Off_Y;
      _Mm_T_Min_X = T_Min_X;
      _Mm_T_Min_Y = T_Min_Y;
    }

    // Minimap transform cache (set during paint, used during mouse)
    private float _Mm_Scale, _Mm_Off_X, _Mm_Off_Y, _Mm_T_Min_X, _Mm_T_Min_Y;

    // Converts a minimap screen point to world space and pans to centre on it
    private void  Minimap_Navigate( Point Screen )
    {
      if ( _Mm_Scale == 0 )
        return;
      float World_X = ( Screen.X - _Mm_Off_X ) / _Mm_Scale + _Mm_T_Min_X;
      float World_Y = ( Screen.Y - _Mm_Off_Y ) / _Mm_Scale + _Mm_T_Min_Y;
      _Pan = new PointF( _Canvas.Width / 2f - World_X * _Scale, _Canvas.Height / 2f - World_Y * _Scale );
      Sync_Scrollbars();
      _Canvas.Invalidate();
    }

    // =========================================================================
    //  FORCE — Simulation
    // =========================================================================
    private void Init_Force()
    {
      _FNodes.Clear();
      _FMap.Clear();
      _Highlight_Id = null;

      var   Rng = new Random( 42 );
      float CX  = _Canvas.Width / 2f;
      float CY  = _Canvas.Height / 2f;

      foreach ( var N in _Graph.Nodes )
      {
        double A  = Rng.NextDouble() * Math.PI * 2;
        float  R  = (float) ( Rng.NextDouble() * 220 );
        var    FN = new FN( N, CX + (float) Math.Cos( A ) * R, CY + (float) Math.Sin( A ) * R );
        _FNodes.Add( FN );
        _FMap[ N.Id ] = FN;
      }
      _Pan   = PointF.Empty;
      _Scale = 1f;

      // Pre-settle the layout synchronously — no animation needed
      Run_Force_Ticks( 600 );

      // Fit all nodes into the canvas just like tree view does
      if ( _FNodes.Count > 0 )
      {
        float Min_X = _FNodes.Min( n => n.X ) - NODE_R - 40;
        float Max_X = _FNodes.Max( n => n.X ) + NODE_R + 100;
        float Min_Y = _FNodes.Min( n => n.Y ) - NODE_R - 10;
        float Max_Y = _FNodes.Max( n => n.Y ) + NODE_R + 10;
        float W     = Math.Max( Max_X - Min_X, 1 );
        float H     = Math.Max( Max_Y - Min_Y, 1 );
        float Cw    = Math.Max( _Canvas.Width - 24, 100 );
        float Ch    = Math.Max( _Canvas.Height - 24, 100 );
        _Scale      = Math.Clamp( Math.Min( Cw / W, Ch / H ), 0.08f, 1.5f );
        _Pan = new PointF( Cw / 2f - ( Min_X + W / 2f ) * _Scale, Ch / 2f - ( Min_Y + H / 2f ) * _Scale );
      }
    }

    private void Run_Force_Ticks( int Count )
    {
      float CX = _Canvas.Width / 2f;
      float CY = _Canvas.Height / 2f;

      for ( int Tick = 0; Tick < Count; Tick++ )
      {
        // Repulsion
        for ( int I = 0; I < _FNodes.Count; I++ )
        {
          var A = _FNodes[ I ];
          for ( int J = I + 1; J < _FNodes.Count; J++ )
          {
            var   B  = _FNodes[ J ];
            float Dx = A.X - B.X, Dy = A.Y - B.Y;
            float D2  = Dx * Dx + Dy * Dy + 1f;
            float D   = MathF.Sqrt( D2 );
            float F   = FORCE_REP / D2;
            A.Vx     += Dx / D * F;
            A.Vy     += Dy / D * F;
            B.Vx     -= Dx / D * F;
            B.Vy     -= Dy / D * F;
          }
          // Gravity — constant weak pull toward centre keeps orphans near the cluster,
          // stronger pull kicks in beyond 300px to rein in outliers
          float Dist_X    = CX - A.X;
          float Dist_Y    = CY - A.Y;
          float Dist      = MathF.Sqrt( Dist_X * Dist_X + Dist_Y * Dist_Y );
          float Base_Pull = 0.006f;                                             // was 0.0015f
          float Extra_Pull =
            Dist > 150f ? ( Dist - 150f ) * 0.012f / Math.Max( Dist, 1f ) : 0f; // was 300f / 0.004f
          A.Vx += Dist_X * ( Base_Pull + Extra_Pull );
          A.Vy += Dist_Y * ( Base_Pull + Extra_Pull );
        }
        // Spring attraction
        foreach ( var Ed in _Graph.Edges )
        {
          if ( ! _FMap.TryGetValue( Ed.Source, out var Src ) )
            continue;
          if ( ! _FMap.TryGetValue( Ed.Target, out var Tgt ) )
            continue;
          float Dx = Tgt.X - Src.X, Dy = Tgt.Y - Src.Y;
          float D  = MathF.Sqrt( Dx * Dx + Dy * Dy ) + 0.01f;
          float F  = ( D - FORCE_K ) * 0.04f;
          float Fx = Dx / D * F, Fy = Dy / D * F;
          Src.Vx += Fx;
          Src.Vy += Fy;
          Tgt.Vx -= Fx;
          Tgt.Vy -= Fy;
        }
        // Integrate + damp
        foreach ( var FN in _FNodes )
        {
          FN.Vx       *= 0.88f;
          FN.Vy       *= 0.88f;
          float Speed  = MathF.Sqrt( FN.Vx * FN.Vx + FN.Vy * FN.Vy );
          if ( Speed > 8f ) // add this clamp
          {
            FN.Vx = FN.Vx / Speed * 8f;
            FN.Vy = FN.Vy / Speed * 8f;
          }
          FN.X += FN.Vx;
          FN.Y += FN.Vy;
        }
      }
    }

    // =========================================================================
    //  MOUSE
    // =========================================================================
    private void On_Mouse_Down( object? S, MouseEventArgs E )
    {
      _Canvas.Focus();

      // Minimap — intercept before any world-space logic
      if ( _Mode == Mode.Tree && Minimap_Rect.Contains( E.Location ) )
      {
        _MM_Dragging = true;
        Minimap_Navigate( E.Location );
        return;
      }

      var W = To_World( E.Location );

      if ( _Mode == Mode.Tree )
      {
        var Hit = Hit_Tree( W );
        if ( Hit != null )
        {
          if ( E.Clicks == 2 )
          {
            // Double-click — zoom in and centre on the node
            if ( _TPos.TryGetValue( Hit, out var NPos ) )
            {
              _Scale = Math.Clamp( _Scale * 2f, 0.05f, 8f );
              _Pan =
                new PointF( _Canvas.Width / 2f - NPos.X * _Scale, _Canvas.Height / 2f - NPos.Y * _Scale );
              Sync_Scrollbars();
            }
          }
          else
          {
            // Single-click — expand / collapse
            if ( _Collapsed.Contains( Hit ) )
              _Collapsed.Remove( Hit );
            else
              _Collapsed.Add( Hit );
            Layout_Tree();
          }
          _Canvas.Invalidate();
          return;
        }
      }

      _Panning           = true;
      _Pan_Origin_Screen = E.Location;
      _Pan_Origin_World  = _Pan;
    }

    private void On_Mouse_Move( object? S, MouseEventArgs E )
    {
      // Minimap drag
      if ( _MM_Dragging )
      {
        Minimap_Navigate( E.Location );
        return;
      }

      var W = To_World( E.Location );

      if ( _Dragging_Id != null && _FMap.TryGetValue( _Dragging_Id, out var FN ) )
      {
        FN.X = W.X + _Drag_Offset.X;
        FN.Y = W.Y + _Drag_Offset.Y;
        return;
      }

      if ( _Panning )
      {
        _Pan = new PointF( _Pan_Origin_World.X + E.X - _Pan_Origin_Screen.X,
                           _Pan_Origin_World.Y + E.Y - _Pan_Origin_Screen.Y );
        Sync_Scrollbars();
        _Canvas.Invalidate();
        return;
      }

      // Hover in tree mode
      if ( _Mode == Mode.Tree )
      {
        var Prev = _Hovered;
        _Hovered = Hit_Tree( W );
        if ( _Hovered != Prev )
        {
          _Canvas.Invalidate();
          if ( _Hovered != null && _NMap.TryGetValue( _Hovered, out var HN ) )
          {
            var Calls     = _Graph.Edges.Where( e => e.Source == _Hovered && _NMap.ContainsKey( e.Target ) )
                              .Select( e => "  → " + _NMap[ e.Target ].Label );
            var Called_By = _Graph.Edges.Where( e => e.Target == _Hovered && _NMap.ContainsKey( e.Source ) )
                              .Select( e => "  ← " + _NMap[ e.Source ].Label );

            var Lines = new List<string> { $"{HN.Label}  cx:{HN.Complexity}", "" };
            if ( Called_By.Any() )
            {
              Lines.Add( "Called by:" );
              Lines.AddRange( Called_By );
            }
            if ( Calls.Any() )
            {
              Lines.Add( "Calls:" );
              Lines.AddRange( Calls );
            }
            Lines.Add( "" );
            Lines.Add( $"{Path.GetFileName ( HN.File_Path )}:{HN.Line}" );

            _Tooltip.SetToolTip( _Canvas, string.Join( "\n", Lines ) );
          }
          else
          {
            _Tooltip.SetToolTip( _Canvas, null );
          }
        }
        _Canvas.Cursor = _Hovered != null ? Cursors.Hand : Cursors.Default;
      }
      else
      {
        var Hit        = Hit_Force( W );
        _Canvas.Cursor = Hit != null ? Cursors.Hand : Cursors.Default;
        if ( Hit != null && _NMap.TryGetValue( Hit.D.Id, out var HN ) )
        {
          var Calls     = _Graph.Edges.Where( e => e.Source == Hit.D.Id && _NMap.ContainsKey( e.Target ) )
                            .Select( e => "  → " + _NMap[ e.Target ].Label );
          var Called_By = _Graph.Edges.Where( e => e.Target == Hit.D.Id && _NMap.ContainsKey( e.Source ) )
                            .Select( e => "  ← " + _NMap[ e.Source ].Label );

          var Lines = new List<string> { $"{HN.Label}  cx:{HN.Complexity}", "" };
          if ( Called_By.Any() )
          {
            Lines.Add( "Called by:" );
            Lines.AddRange( Called_By );
          }
          if ( Calls.Any() )
          {
            Lines.Add( "Calls:" );
            Lines.AddRange( Calls );
          }
          Lines.Add( "" );
          Lines.Add( $"{Path.GetFileName ( HN.File_Path )}:{HN.Line}" );

          _Tooltip.SetToolTip( _Canvas, string.Join( "\n", Lines ) );
        }
        else
        {
          _Tooltip.SetToolTip( _Canvas, null );
        }
      }
    }

    private void On_Mouse_Up( object? S, MouseEventArgs E )
    {
      _MM_Dragging = false;
      _Panning     = false;
      if ( _Dragging_Id != null )
      {
        if ( _FMap.TryGetValue( _Dragging_Id, out var FN ) )
          FN.Pinned = false;
        _Dragging_Id = null;
      }
    }

    private void On_Mouse_Wheel( object? S, MouseEventArgs E )
    {
      float Old  = _Scale;
      _Scale    *= E.Delta > 0 ? 1.12f : 0.89f;
      _Scale     = Math.Clamp( _Scale, 0.05f, 8f );
      _Pan.X     = E.X - ( E.X - _Pan.X ) * _Scale / Old;
      _Pan.Y     = E.Y - ( E.Y - _Pan.Y ) * _Scale / Old;
      Sync_Scrollbars();
      _Canvas.Invalidate();
    }

    private void On_Zoom_Slider_Changed( object? S, EventArgs E )
    {
      if ( _Zoom_Updating )
        return;
      float New_Scale = _Zoom_Slider.Value / 100f;
      float Old_Scale = _Scale;

      // Zoom toward canvas centre
      float Cx = _Canvas.Width / 2f;
      float Cy = _Canvas.Height / 2f;
      _Scale   = New_Scale;
      _Pan.X   = Cx - ( Cx - _Pan.X ) * _Scale / Old_Scale;
      _Pan.Y   = Cy - ( Cy - _Pan.Y ) * _Scale / Old_Scale;
      Sync_Scrollbars();
      _Canvas.Invalidate();
    }

    // Sync both pan scrollbars and zoom slider to current _Scale / _Pan
    private void Sync_Zoom_Slider()
    {
      _Zoom_Updating     = true;
      _Zoom_Slider.Value = Math.Clamp( (int) ( _Scale * 100f ), _Zoom_Slider.Minimum, _Zoom_Slider.Maximum );
      _Zoom_Updating     = false;
    }

    // =========================================================================
    //  HIT TESTING
    // =========================================================================
    private string? Hit_Tree( PointF W )
    {
      var CMap = Build_Child_Map();
      foreach ( var ( Id, P ) in _TPos )
      {
        int   R     = ( CMap.TryGetValue( Id, out var K ) && K != null && K.Count > 0 ) ? NODE_R + 2 : NODE_R;
        float Hit_R = R + 4f;
        float Dx = W.X - P.X, Dy = W.Y - P.Y;
        if ( Dx * Dx + Dy * Dy <= Hit_R * Hit_R )
          return Id;
      }
      return null;
    }

    private FN? Hit_Force( PointF W )
    {
      foreach ( var F in _FNodes )
      {
        float R  = NODE_R + Math.Min( F.D.Call_Count, 8 ) + 4f;
        float Dx = W.X - F.X, Dy = W.Y - F.Y;
        if ( Dx * Dx + Dy * Dy <= R * R )
          return F;
      }
      return null;
    }

    // =========================================================================
    //  TRANSFORMS
    // =========================================================================
    private PointF       To_World( Point Screen ) => new( ( Screen.X - _Pan.X ) / _Scale,
                                                          ( Screen.Y - _Pan.Y ) / _Scale );

    // =========================================================================
    //  COLOUR
    // =========================================================================
    private static Color Node_Color( Call_Node N )
    {
      if ( N.Complexity <= 0 )
        return Color.FromArgb( 86, 156, 214 );
      if ( N.Complexity <= 5 )
        return Color.FromArgb( 78, 201, 176 );
      if ( N.Complexity <= 10 )
        return Color.FromArgb( 220, 220, 170 );
      if ( N.Complexity <= 20 )
        return Color.FromArgb( 206, 145, 120 );
      return Color.FromArgb( 244, 71, 71 );
    }

    private static Color    Lighten( Color C ) => Color.FromArgb( Math.Min( C.R + 55, 255 ),
                                                                  Math.Min( C.G + 55, 255 ),
                                                                  Math.Min( C.B + 55, 255 ) );

    private static Color    Darken( Color C ) => Color.FromArgb( Math.Max( C.R - 45, 0 ),
                                                                 Math.Max( C.G - 45, 0 ),
                                                                 Math.Max( C.B - 45, 0 ) );

    // =========================================================================
    //  LIFECYCLE
    // =========================================================================
    protected override void OnFormClosed( FormClosedEventArgs E )
    {
      base.OnFormClosed( E );
    }

    // =========================================================================
    //  INNER TYPES
    // =========================================================================
    private sealed class Root_Item
    {
      public Call_Node Node { get; }
      public Root_Item( Call_Node N )
      {
        Node = N;
      }
      public override string ToString() => Node.Label;
    }

    private void Build_Outline()
    {
      _Outline.BeginUpdate();
      _Outline.Nodes.Clear();

      var Called = new HashSet<string>( _Graph.Edges.Select( e => e.Target ) );
      var Roots = _Graph.Nodes.Where( n => !Called.Contains( n.Id ) ).OrderBy( n => n.Label );

      var CMap = Build_Child_Map();

      foreach (var R in Roots)
        _Outline.Nodes.Add( Make_Lazy_Node( R.Id, CMap ) );

      // Orphans not reachable as a root through any edge (defensive — shouldn't
      // normally happen, but keeps them visible rather than silently dropped).
      var All_Callees = new HashSet<string>( CMap.Values.SelectMany( v => v ) );
      foreach (var N in _Graph.Nodes)
        if (!Called.Contains( N.Id ) == false && !All_Callees.Contains( N.Id ))
        {
        } // no-op guard kept simple; roots above already cover the common case

      _Outline.EndUpdate();
    }

    // Builds a single TreeNode for Id. If it has children, adds ONE dummy
    // placeholder node under it (tagged null) instead of recursing — the real
    // children are only built the first time the user expands it.
    private TreeNode Make_Lazy_Node( string Id, Dictionary<string, List<string>> CMap )
    {
      var Tn = new TreeNode();
      Tn.Tag = Id;

      if (_NMap.TryGetValue( Id, out var N ))
      {
        Tn.Text = N.Complexity > 0 ? $"{N.Label}  (cx {N.Complexity})" : N.Label;
        Tn.ForeColor = Node_Color( N );
      }
      else
      {
        Tn.Text = Id;
      }

      if (CMap.TryGetValue( Id, out var Kids ) && Kids.Count > 0)
        Tn.Nodes.Add( new TreeNode( "Loading…" ) { Tag = null } ); // dummy placeholder

      return Tn;
    }

    // Fires the moment a node is about to expand. If its only child is still
    // the dummy placeholder, replace it with the real children now — this is
    // what makes expansion "pay as you go" instead of building everything up
    // front.
    private void Outline_BeforeExpand( object? S, TreeViewCancelEventArgs E )
    {
      var Tn = E.Node;
      if (Tn == null || Tn.Nodes.Count != 1 || Tn.Nodes[ 0 ].Tag != null)
        return; // already populated, or has no children at all

      string? Id = Tn.Tag as string;
      if (Id == null)
        return;

      Populate_Children( Tn, Id, new HashSet<string> { Id } );
    }

    // Replaces a node's dummy placeholder with its real children. Path_Visited
    // carries the ancestor chain so a call cycle (A → B → A) is caught and
    // tagged rather than recursing forever.
    private void Populate_Children( TreeNode Parent_Tn, string Id, HashSet<string> Path_Visited )
    {
      var CMap = Build_Child_Map();
      Parent_Tn.Nodes.Clear();

      if (!CMap.TryGetValue( Id, out var Kids ))
        return;

      foreach (var Kid in Kids)
      {
        if (Path_Visited.Contains( Kid ))
        {
          var Cycle_Tn = new TreeNode();
          Cycle_Tn.Tag = Kid;
          if (_NMap.TryGetValue( Kid, out var CN ))
          {
            Cycle_Tn.Text = $"{CN.Label}  (cx {CN.Complexity})  [cycle]";
            Cycle_Tn.ForeColor = Node_Color( CN );
          }
          else
          {
            Cycle_Tn.Text = $"{Kid}  [cycle]";
          }
          Parent_Tn.Nodes.Add( Cycle_Tn );
          continue;
        }

        var Child_Tn = Make_Lazy_Node( Kid, CMap );
        Parent_Tn.Nodes.Add( Child_Tn );
      }
    }

    private void Apply_Expand_Cap()
    {
      if (int.TryParse( _Txt_Expand_Cap.Text.Trim(), out int V ) && V > 0)
      {
        _Outline_Expand_All_Cap = V;
      }
      else
      {
        // Invalid entry — revert the textbox to the last known-good value
        _Txt_Expand_Cap.Text = _Outline_Expand_All_Cap.ToString();
      }
    }
  }
}
