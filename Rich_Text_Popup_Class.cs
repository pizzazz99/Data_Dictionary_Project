using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rich_Text_Popup_Namespace
{
  // =============================================================================
  // Rich_Text_Popup.cs
  // =============================================================================
  // A self-contained popup window with a RichTextBox and an OK button.
  //
  // USAGE:
  //   using ( var Popup = new Rich_Text_Popup ( "My Title", 520, 560 ) )
  //   {
  //     Popup.Add_Title   ( "My Application" );
  //     Popup.Add_Heading ( "FEATURES" );
  //     Popup.Add_Body    ( "  \u2022  Some feature" );
  //     Popup.Add_Blank   ( );
  //     Popup.Add_Body    ( "  Author: Mike Williams" );
  //     Popup.Show_Popup  ( owner_form );
  //   }
  // =============================================================================

 

 
    public class Rich_Text_Popup : IDisposable
    {
      // -------------------------------------------------------------------------
      // Private fields
      // -------------------------------------------------------------------------
      private readonly Form _Form;
      private readonly RichTextBox _Rtb;
      private bool _Disposed = false;

      // ── Default fonts ─────────────────────────────────────────────────────────
      private static readonly Font _Font_Title = new Font ( "Segoe UI", 13F, FontStyle.Bold );
      private static readonly Font _Font_Heading = new Font ( "Segoe UI", 9F, FontStyle.Bold );
      private static readonly Font _Font_Body = new Font ( "Segoe UI", 9F, FontStyle.Regular );
      private static readonly Font _Font_Mono = new Font ( "Consolas", 9F, FontStyle.Regular );

      // ── Default colours ───────────────────────────────────────────────────────
      private static readonly Color _Color_Title = Color.FromArgb ( 0, 102, 204 );
      private static readonly Color _Color_Heading = Color.FromArgb ( 60, 60, 60 );
      private static readonly Color _Color_Body = Color.FromArgb ( 40, 40, 40 );
      private static readonly Color _Color_Mono = Color.FromArgb ( 0, 80, 0 );
      private static readonly Color _Color_Warning = Color.FromArgb ( 180, 60, 0 );
      private static readonly Color _Color_Error = Color.FromArgb ( 180, 0, 0 );

      // =========================================================================
      // Constructor
      // =========================================================================
      // Parameters:
      //   Title  - Text shown in the form's title bar.
      //   Width  - Initial form width  (default 520).
      //   Height - Initial form height (default 560).
      //   Resizable - When true the user can resize the popup (default false).
      // =========================================================================
      public Rich_Text_Popup ( string Title, int Width = 520, int Height = 560, bool Resizable = false )
      {
        _Form = new Form
        {
          Text = Title,
          Size = new Size ( Width, Height ),
          StartPosition = FormStartPosition.CenterParent,
          FormBorderStyle = Resizable ? FormBorderStyle.Sizable : FormBorderStyle.FixedDialog,
          MaximizeBox = Resizable,
          MinimizeBox = false,
          ShowInTaskbar = false,
          BackColor = SystemColors.Window
        };

        // ── RichTextBox inside a padded panel ─────────────────────────────────
        _Rtb = new RichTextBox
        {
          Dock = DockStyle.Fill,
          ReadOnly = true,
          BorderStyle = BorderStyle.None,
          BackColor = SystemColors.Window,
          ScrollBars = RichTextBoxScrollBars.Vertical
        };

        var Content_Panel = new Panel
        {
          Dock = DockStyle.Fill,
          Padding = new Padding ( 14 )
        };
        Content_Panel.Controls.Add ( _Rtb );

        // ── OK button panel ───────────────────────────────────────────────────
        var Ok_Button = new Button
        {
          Text = "OK",
          DialogResult = DialogResult.OK,
          Size = new Size ( 80, 28 ),
          Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        var Button_Panel = new Panel
        {
          Dock = DockStyle.Bottom,
          Height = 44,
          Padding = new Padding ( 0, 6, 12, 6 )
        };

        Button_Panel.Controls.Add ( Ok_Button );
        Button_Panel.Layout += ( S, Args ) =>
        {
          Ok_Button.Location = new Point (
              Button_Panel.ClientSize.Width - Ok_Button.Width - 12,
              Button_Panel.ClientSize.Height - Ok_Button.Height - 8 );
        };

        _Form.Controls.Add ( Content_Panel );
        _Form.Controls.Add ( Button_Panel );
        _Form.AcceptButton = Ok_Button;
      }

      // =========================================================================
      // Content Methods
      // =========================================================================

      // -------------------------------------------------------------------------
      // Add_Title
      // -------------------------------------------------------------------------
      // Appends a large bold blue title line.
      // -------------------------------------------------------------------------
      public Rich_Text_Popup Add_Title ( string Text )
      {
        Append ( Text, _Font_Title, _Color_Title );
        return this;
      }

      // -------------------------------------------------------------------------
      // Add_Heading
      // -------------------------------------------------------------------------
      // Appends a bold dark-grey section heading with a blank line above it.
      // -------------------------------------------------------------------------
      public Rich_Text_Popup Add_Heading ( string Text )
      {
        Append ( string.Empty, _Font_Body, _Color_Body );   // blank line above
        Append ( Text, _Font_Heading, _Color_Heading );
        return this;
      }

      // -------------------------------------------------------------------------
      // Add_Body
      // -------------------------------------------------------------------------
      // Appends a standard body text line.
      // -------------------------------------------------------------------------
      public Rich_Text_Popup Add_Body ( string Text )
      {
        Append ( Text, _Font_Body, _Color_Body );
        return this;
      }

      // -------------------------------------------------------------------------
      // Add_Mono
      // -------------------------------------------------------------------------
      // Appends a monospaced (Consolas) line — useful for code, paths, values.
      // -------------------------------------------------------------------------
      public Rich_Text_Popup Add_Mono ( string Text )
      {
        Append ( Text, _Font_Mono, _Color_Mono );
        return this;
      }

      // -------------------------------------------------------------------------
      // Add_Warning
      // -------------------------------------------------------------------------
      // Appends a body line in orange — suitable for cautions or notices.
      // -------------------------------------------------------------------------
      public Rich_Text_Popup Add_Warning ( string Text )
      {
        Append ( Text, _Font_Body, _Color_Warning );
        return this;
      }

      // -------------------------------------------------------------------------
      // Add_Error
      // -------------------------------------------------------------------------
      // Appends a body line in red — suitable for errors or critical notices.
      // -------------------------------------------------------------------------
      public Rich_Text_Popup Add_Error ( string Text )
      {
        Append ( Text, _Font_Body, _Color_Error );
        return this;
      }

      // -------------------------------------------------------------------------
      // Add_Blank
      // -------------------------------------------------------------------------
      // Appends an empty line for spacing.
      // -------------------------------------------------------------------------
      public Rich_Text_Popup Add_Blank ( )
      {
        Append ( string.Empty, _Font_Body, _Color_Body );
        return this;
      }

      // -------------------------------------------------------------------------
      // Add_Separator
      // -------------------------------------------------------------------------
      // Appends a horizontal rule made of dashes.
      // -------------------------------------------------------------------------
      public Rich_Text_Popup Add_Separator ( )
      {
        Append ( new string ( '\u2500', 58 ), _Font_Mono, _Color_Heading );
        return this;
      }

      // =========================================================================
      // Display
      // =========================================================================

      // -------------------------------------------------------------------------
      // Show_Popup
      // -------------------------------------------------------------------------
      // Scrolls to the top and shows the form as a modal dialog.
      //
      // Parameters:
      //   Owner - The parent form (centres the popup over it). Pass null for
      //           screen-centred display.
      // -------------------------------------------------------------------------
      public void Show_Popup ( Form? Owner = null )
      {
        _Rtb.SelectionStart = 0;
        _Rtb.ScrollToCaret ( );

        if ( Owner != null )
          _Form.ShowDialog ( Owner );
        else
          _Form.ShowDialog ( );
      }

      // =========================================================================
      // Private Helpers
      // =========================================================================

      private void Append ( string Text, Font Font, Color Color )
      {
        _Rtb.SelectionFont = Font;
        _Rtb.SelectionColor = Color;
        _Rtb.AppendText ( Text + Environment.NewLine );
      }

      // =========================================================================
      // IDisposable
      // =========================================================================

      public void Dispose ( )
      {
        if ( !_Disposed )
        {
          _Font_Title.Dispose ( );   // only if you ever make these instance fields
          _Form.Dispose ( );
          _Disposed = true;
        }
      }
    }
  }

