/*
 * =============================================================================
 * EMAIL BUTTON CONTROL - Email_Button.cs
 * =============================================================================
 *
 * DESCRIPTION:
 * ------------
 * A self-contained WinForms Button control that opens a fully-featured
 * email compose dialog when clicked. Drop this single file into any WinForms
 * project alongside Email.cs and add it to any form or panel.
 *
 * REQUIREMENTS:
 *   - Email.cs (Email_Helper namespace) must also be in the project
 *   - .NET 9 / net9.0-windows
 *   - No NuGet packages required
 *
 * =============================================================================
 * USAGE:
 * =============================================================================
 *
 *   // In code (e.g. Form constructor or Load event):
 *   var Email_Btn = new Email_Button();
 *   Email_Btn.Default_To      = "support@example.com";
 *   Email_Btn.Default_Subject = "Feedback from My App";
 *   Email_Btn.Default_Body    = "Hi,\n\n";
 *   panel1.Controls.Add( Email_Btn );
 *
 *   // Pre-attach a file every time the dialog opens:
 *   Email_Btn.Default_Attachment = @"C:\logs\app.log";
 *
 *   // Override SMTP credentials on the button:
 *   Email_Btn.Smtp_Host     = "smtp.gmail.com";
 *   Email_Btn.Smtp_Port     = 587;
 *   Email_Btn.Smtp_Username = "you@gmail.com";
 *   Email_Btn.Smtp_Password = "your-app-password";
 *   Email_Btn.Smtp_From     = "you@gmail.com";
 *
 *   // React after a send succeeds:
 *   Email_Btn.Email_Sent += ( Sender, Args ) =>
 *       MessageBox.Show( $"Sent to {Args.To}!" );
 *
 *   // React after a send fails:
 *   Email_Btn.Email_Failed += ( Sender, Args ) =>
 *       MessageBox.Show( $"Failed: {Args.Error.Message}" );
 *
 *   // In Designer.cs (optional — all properties are designer-visible):
 *   this.Email_Button1.Default_To      = "alice@example.com";
 *   this.Email_Button1.Default_Subject = "Hello";
 *
 * =============================================================================
 * DIALOG FEATURES:
 * =============================================================================
 *
 *   - To / CC / BCC fields (comma-separated addresses)
 *   - Subject line
 *   - Plain text / HTML toggle
 *   - Body text area
 *   - Attach files (multiple, listed with remove option)
 *   - Send button with async progress indicator
 *   - Cancel button
 *   - Inline error display (no modal popups on failure)
 *
 * =============================================================================
 * AUTHOR:      Mike Williams
 * VERSION:     1.0.0
 * LICENSE:     MIT
 * =============================================================================
 */

using Email_Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Email_Button_Control
{
  // ===========================================================================
  // Event Args
  // ===========================================================================

  public class Email_Sent_Args : EventArgs
  {
    public string To
    {
      get;
    }
    public string Subject
    {
      get;
    }
    public DateTime Sent_At
    {
      get;
    }

    public Email_Sent_Args ( string Recipiant, string Mail_Subject )
    {
      To = Recipiant;
      Subject = Mail_Subject;
      Sent_At = DateTime.Now;
    }
  }

  public class Email_Failed_Args : EventArgs
  {
    public string To
    {
      get;
    }
    public string Subject
    {
      get;
    }
    public Exception Error
    {
      get;
    }

    public Email_Failed_Args ( string Recipiant, string Mail_Subject, Exception Err )
    {
      To = Recipiant;
      Subject = Mail_Subject;
      Error = Err;
    }
  }  // ← was missing, causing everything below to be inside Email_Failed_Args

  // ===========================================================================
  // Email_Button Control
  // ===========================================================================

  [ToolboxItem ( true )]
  [Description ( "A button that opens a compose-and-send email dialog." )]
  public class Email_Button : Button
  {
    // ── Designer-visible Properties ───────────────────────────────────────

    [Category ( "Email" )]
    [Description ( "Default To address(es), comma-separated." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Default_To { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "Default CC address(es), comma-separated." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Default_CC { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "Default BCC address(es), comma-separated." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Default_BCC { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "Default subject line." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Default_Subject { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "Default body text." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Default_Body { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "If true, body defaults to HTML mode." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public bool Default_Html { get; set; } = false;

    [Category ( "Email" )]
    [Description ( "Optional file to pre-attach every time the dialog opens." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Default_Attachment { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "Dialog window title." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Dialog_Title { get; set; } = "Send Email";

    // ── SMTP Override Properties (optional — falls back to Email.cs config) ──

    [Category ( "Email" )]
    [Description ( "SMTP host override. Leave blank to use appsettings.json / environment." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Smtp_Host { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "SMTP port override." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public int Smtp_Port { get; set; } = 587;

    [Category ( "Email" )]
    [Description ( "SMTP username override." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Smtp_Username { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "SMTP password override." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Smtp_Password { get; set; } = "";

    [Category ( "Email" )]
    [Description ( "From address override." )]
    [DesignerSerializationVisibility ( DesignerSerializationVisibility.Visible )]
    public string Smtp_From { get; set; } = "";

    // ── Events ────────────────────────────────────────────────────────────

    [Category ( "Email" )]
    [Description ( "Fired after an email is sent successfully." )]
    public event EventHandler<Email_Sent_Args>? Email_Sent;

    [Category ( "Email" )]
    [Description ( "Fired when an email send attempt fails." )]
    public event EventHandler<Email_Failed_Args>? Email_Failed;

    // ── Constructor ───────────────────────────────────────────────────────

    public Email_Button ( )
    {
      Text = "✉  Send Email";
      Size = new Size ( 130, 32 );
      Click += On_Button_Click;
    }

    // ── Click Handler ─────────────────────────────────────────────────────

    private void On_Button_Click ( object? Sender, EventArgs E )
    {

      var Path = System.IO.Path.Combine ( AppContext.BaseDirectory, "appsettings.json" );
     


      using var Dialog = new Email_Compose_Dialog (
          Default_To, Default_CC, Default_BCC,
          Default_Subject, Default_Body, Default_Html,
          Default_Attachment, Dialog_Title,
          Smtp_Host, Smtp_Port, Smtp_Username, Smtp_Password, Smtp_From );

      Dialog.Email_Sent += ( S, Args ) => Email_Sent?.Invoke ( this, Args );
      Dialog.Email_Failed += ( S, Args ) => Email_Failed?.Invoke ( this, Args );
      Dialog.ShowDialog ( FindForm ( ) );
    }
  }

  // ===========================================================================
  // Email_Compose_Dialog  (internal — not part of public API)
  // ===========================================================================

  internal class Email_Compose_Dialog : Form
  {
    // ── Events ────────────────────────────────────────────────────────────
    public event EventHandler<Email_Sent_Args>? Email_Sent;
    public event EventHandler<Email_Failed_Args>? Email_Failed;

    // ── Controls ──────────────────────────────────────────────────────────
    private readonly TextBox _Txt_To;
    private readonly TextBox _Txt_CC;
    private readonly TextBox _Txt_BCC;
    private readonly TextBox _Txt_Subject;
    private readonly TextBox _Txt_Body;
    private readonly CheckBox _Chk_Html;
    private readonly ListBox _Lst_Attachments;
    private readonly Button _Btn_Attach;
    private readonly Button _Btn_Remove_Attachment;
    private readonly Button _Btn_Send;
    private readonly Button _Btn_Cancel;
    private readonly Label _Lbl_Status;
    private readonly ProgressBar _Progress;

    // ── State ─────────────────────────────────────────────────────────────
    private readonly List<string> _Attachment_Paths = new ( );
    private bool _Sending = false;

    // ── SMTP overrides passed from the button ─────────────────────────────
    private readonly string _Smtp_Host;
    private readonly int _Smtp_Port;
    private readonly string _Smtp_Username;
    private readonly string _Smtp_Password;
    private readonly string _Smtp_From;

    // ── Constructor ───────────────────────────────────────────────────────

    public Email_Compose_Dialog (
        string Default_To, string Default_CC, string Default_BCC,
        string Default_Subject, string Default_Body, bool Default_Html,
        string Default_Attachment, string Title,
        string Smtp_Host, int Smtp_Port, string Smtp_Username,
        string Smtp_Password, string Smtp_From )
    {
      // Store SMTP overrides
      _Smtp_Host = Smtp_Host;
      _Smtp_Port = Smtp_Port;
      _Smtp_Username = Smtp_Username;
      _Smtp_Password = Smtp_Password;
      _Smtp_From = Smtp_From;

      Text = Title;
      Size = new Size ( 620, 600 );
      MinimumSize = new Size ( 500, 500 );
      StartPosition = FormStartPosition.CenterParent;
      FormBorderStyle = FormBorderStyle.Sizable;

      // ── Layout ────────────────────────────────────────────────────────
      // Row indices:  0=To  1=CC  2=BCC  3=Subject  4=HtmlChk  5=Body
      //               6=Files  7=AttachBtns  8=Status  9=Progress  10=SendBtns
      const int BODY_ROW = 5;

      var Main = new TableLayoutPanel
      {
        Dock = DockStyle.Fill,
        Padding = new Padding ( 12 ),
        ColumnCount = 2,
        RowCount = 11,
        AutoSize = false
      };
      Main.ColumnStyles.Add ( new ColumnStyle ( SizeType.Absolute, 80 ) );
      Main.ColumnStyles.Add ( new ColumnStyle ( SizeType.Percent, 100 ) );

      // Pre-declare all row styles BEFORE adding any controls.
      // Row 5 (Body) gets all remaining vertical space; all others are auto.
      for ( int I = 0; I < 11; I++ )
        Main.RowStyles.Add ( new RowStyle (
            I == BODY_ROW ? SizeType.Percent : SizeType.AutoSize,
            I == BODY_ROW ? 100F : 0F ) );

      int Row = 0;

      // ── To ────────────────────────────────────────────────────────────
      Main.Controls.Add ( Make_Label ( "To:" ), 0, Row );
      _Txt_To = Make_Textbox ( Default_To );
      Main.Controls.Add ( _Txt_To, 1, Row++ );

      // ── CC ────────────────────────────────────────────────────────────
      Main.Controls.Add ( Make_Label ( "CC:" ), 0, Row );
      _Txt_CC = Make_Textbox ( Default_CC );
      Main.Controls.Add ( _Txt_CC, 1, Row++ );

      // ── BCC ───────────────────────────────────────────────────────────
      Main.Controls.Add ( Make_Label ( "BCC:" ), 0, Row );
      _Txt_BCC = Make_Textbox ( Default_BCC );
      Main.Controls.Add ( _Txt_BCC, 1, Row++ );

      // ── Subject ───────────────────────────────────────────────────────
      Main.Controls.Add ( Make_Label ( "Subject:" ), 0, Row );
      _Txt_Subject = Make_Textbox ( Default_Subject );
      Main.Controls.Add ( _Txt_Subject, 1, Row++ );

      // ── HTML toggle ───────────────────────────────────────────────────
      Main.Controls.Add ( Make_Label ( "" ), 0, Row );
      _Chk_Html = new CheckBox
      {
        Text = "HTML body",
        Checked = Default_Html,
        Anchor = AnchorStyles.Left,
        Margin = new Padding ( 0, 4, 0, 4 )
      };
      Main.Controls.Add ( _Chk_Html, 1, Row++ );

      // ── Body (row 5 — expands to fill) ───────────────────────────────
      Main.Controls.Add ( Make_Label ( "Body:" ), 0, Row );
      _Txt_Body = new TextBox
      {
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        Text = Default_Body,
        Dock = DockStyle.Fill,
        Font = new Font ( "Consolas", 9.5F ),
        AcceptsReturn = true,
        AcceptsTab = true,
        Margin = new Padding ( 0, 2, 0, 2 )
      };
      Main.Controls.Add ( _Txt_Body, 1, Row++ );

      // ── Attachments label + list ──────────────────────────────────────
      Main.Controls.Add ( Make_Label ( "Files:" ), 0, Row );
      _Lst_Attachments = new ListBox
      {
        Dock = DockStyle.Fill,
        Height = 70,
        SelectionMode = SelectionMode.One,
        Margin = new Padding ( 0, 2, 0, 2 )
      };
      Main.Controls.Add ( _Lst_Attachments, 1, Row++ );

      // ── Attach / Remove buttons ───────────────────────────────────────
      Main.Controls.Add ( Make_Label ( "" ), 0, Row );
      var Attach_Panel = new FlowLayoutPanel
      {
        AutoSize = true,
        FlowDirection = FlowDirection.LeftToRight,
        Margin = new Padding ( 0 )
      };
      _Btn_Attach = new Button
      {
        Text = "Add File...",
        Size = new Size ( 90, 26 ),
        Margin = new Padding ( 0, 0, 6, 0 )
      };
      _Btn_Remove_Attachment = new Button
      {
        Text = "Remove",
        Size = new Size ( 80, 26 ),
        Enabled = false
      };
      Attach_Panel.Controls.Add ( _Btn_Attach );
      Attach_Panel.Controls.Add ( _Btn_Remove_Attachment );
      Main.Controls.Add ( Attach_Panel, 1, Row++ );

      // ── Status label ──────────────────────────────────────────────────
      _Lbl_Status = new Label
      {
        Dock = DockStyle.Fill,
        ForeColor = Color.DarkRed,
        Font = new Font ( "Segoe UI", 8.5F ),
        Margin = new Padding ( 0, 4, 0, 0 )
      };
      Main.Controls.Add ( new Label ( ), 0, Row );
      Main.Controls.Add ( _Lbl_Status, 1, Row++ );

      // ── Progress bar ─────────────────────────────────────────────────
      _Progress = new ProgressBar
      {
        Style = ProgressBarStyle.Marquee,
        Dock = DockStyle.Fill,
        Visible = false,
        Height = 8,
        Margin = new Padding ( 0 )
      };
      Main.Controls.Add ( new Label ( ), 0, Row );
      Main.Controls.Add ( _Progress, 1, Row++ );

      // ── Send / Cancel ─────────────────────────────────────────────────
      var Button_Panel = new FlowLayoutPanel
      {
        FlowDirection = FlowDirection.RightToLeft,
        Dock = DockStyle.Fill,
        AutoSize = true,
        Margin = new Padding ( 0, 6, 0, 0 )
      };
      _Btn_Cancel = new Button
      {
        Text = "Cancel",
        Size = new Size ( 90, 30 ),
        DialogResult = DialogResult.Cancel,
        Margin = new Padding ( 6, 0, 0, 0 )
      };
      _Btn_Send = new Button
      {
        Text = "Send  ✉",
        Size = new Size ( 100, 30 ),
        Margin = new Padding ( 6, 0, 0, 0 )
      };
      Button_Panel.Controls.Add ( _Btn_Cancel );
      Button_Panel.Controls.Add ( _Btn_Send );
      Main.Controls.Add ( new Label ( ), 0, Row );
      Main.Controls.Add ( Button_Panel, 1, Row++ );

      Controls.Add ( Main );
      CancelButton = _Btn_Cancel;

      // ── Wire Events ───────────────────────────────────────────────────
      _Btn_Attach.Click += On_Attach_Click;
      _Btn_Remove_Attachment.Click += On_Remove_Attachment_Click;
      _Lst_Attachments.SelectedIndexChanged += ( S, E )
          => _Btn_Remove_Attachment.Enabled = _Lst_Attachments.SelectedIndex >= 0;
      _Btn_Send.Click += On_Send_Click;

      // ── Pre-attach default file ───────────────────────────────────────
      if ( !string.IsNullOrWhiteSpace ( Default_Attachment ) &&
           File.Exists ( Default_Attachment ) )
      {
        Add_Attachment ( Default_Attachment );
      }
    }

    // ── Attachment Helpers ────────────────────────────────────────────────

    private void Add_Attachment ( string Path )
    {
      if ( _Attachment_Paths.Contains ( Path ) )
        return;
      _Attachment_Paths.Add ( Path );
      _Lst_Attachments.Items.Add ( System.IO.Path.GetFileName ( Path ) );
    }

    private void On_Attach_Click ( object? Sender, EventArgs E )
    {
      using var Dlg = new OpenFileDialog
      {
        Title = "Select File to Attach",
        Multiselect = true,
        Filter = "All files (*.*)|*.*"
      };
      if ( Dlg.ShowDialog ( this ) == DialogResult.OK )
        foreach ( var F in Dlg.FileNames )
          Add_Attachment ( F );
    }

    private void On_Remove_Attachment_Click ( object? Sender, EventArgs E )
    {
      var Idx = _Lst_Attachments.SelectedIndex;
      if ( Idx < 0 )
        return;
      _Attachment_Paths.RemoveAt ( Idx );
      _Lst_Attachments.Items.RemoveAt ( Idx );
      _Btn_Remove_Attachment.Enabled = false;
    }

    // ── Send Handler ──────────────────────────────────────────────────────

    private async void On_Send_Click ( object? Sender, EventArgs E )
    {
      if ( _Sending )
        return;

      // ── Validate ──────────────────────────────────────────────────────
      _Lbl_Status.ForeColor = Color.DarkRed;

      if ( string.IsNullOrWhiteSpace ( _Txt_To.Text ) )
      {
        _Lbl_Status.Text = "Please enter at least one To address.";
        _Txt_To.Focus ( );
        return;
      }
      if ( string.IsNullOrWhiteSpace ( _Txt_Subject.Text ) )
      {
        _Lbl_Status.Text = "Please enter a subject.";
        _Txt_Subject.Focus ( );
        return;
      }

      // ── Send ──────────────────────────────────────────────────────────
      _Sending = true;
      _Btn_Send.Enabled = false;
      _Btn_Cancel.Enabled = false;
      _Progress.Visible = true;
      _Lbl_Status.ForeColor = Color.DarkBlue;
      _Lbl_Status.Text = "Sending...";

      var To_String = _Txt_To.Text.Trim ( );
      var Subject_String = _Txt_Subject.Text.Trim ( );

      try
      {
        var Builder = Email.Create ( );

        // Apply SMTP overrides if provided; otherwise Email.cs falls back
        // to appsettings.json / environment variables automatically.
        if ( !string.IsNullOrWhiteSpace ( _Smtp_Host ) )
          Builder.Host ( _Smtp_Host, _Smtp_Port );
        if ( !string.IsNullOrWhiteSpace ( _Smtp_Username ) )
          Builder.Credentials ( _Smtp_Username, _Smtp_Password );
        if ( !string.IsNullOrWhiteSpace ( _Smtp_From ) )
          Builder.From ( _Smtp_From );

        Builder
            .To ( Split_Addresses ( _Txt_To.Text ) )
            .CC ( Split_Addresses ( _Txt_CC.Text ) )
            .BCC ( Split_Addresses ( _Txt_BCC.Text ) )
            .Subject ( Subject_String );

        if ( _Chk_Html.Checked )
          Builder.Html ( _Txt_Body.Text );
        else
          Builder.Body ( _Txt_Body.Text );

        foreach ( var P in _Attachment_Paths )
          Builder.Attach ( P );

        await Builder.SendAsync ( );

        // ── Success ───────────────────────────────────────────────────
        _Lbl_Status.ForeColor = Color.DarkGreen;
        _Lbl_Status.Text = $"✓  Email sent successfully at {DateTime.Now:HH:mm:ss}";

        Email_Sent?.Invoke ( this, new Email_Sent_Args ( To_String, Subject_String ) );

        // Auto-close after 1.5 seconds on success
        await Task.Delay ( 1500 );
        DialogResult = DialogResult.OK;
        Close ( );
      }
      catch ( Exception Ex )
      {
        _Lbl_Status.ForeColor = Color.DarkRed;
        _Lbl_Status.Text = $"✗  {Ex.Message}";
        Email_Failed?.Invoke ( this, new Email_Failed_Args ( To_String, Subject_String, Ex ) );
      }
      finally
      {
        _Sending = false;
        _Btn_Send.Enabled = true;
        _Btn_Cancel.Enabled = true;
        _Progress.Visible = false;
      }
    }

    // ── Utilities ─────────────────────────────────────────────────────────

    private static string [ ] Split_Addresses ( string Input )
        => Input.Split ( new [ ] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries )
                .Select ( A => A.Trim ( ) )
                .Where ( A => !string.IsNullOrEmpty ( A ) )
                .ToArray ( );

    private static Label Make_Label ( string Text ) => new Label
    {
      Text = Text,
      TextAlign = ContentAlignment.MiddleRight,
      Dock = DockStyle.Fill,
      Margin = new Padding ( 0, 6, 6, 0 ),
      Font = new Font ( "Segoe UI", 9F )
    };

    private static TextBox Make_Textbox ( string Text ) => new TextBox
    {
      Text = Text,
      Dock = DockStyle.Fill,
      Margin = new Padding ( 0, 3, 0, 3 ),
      Font = new Font ( "Segoe UI", 9F )
    };
  }  // ← closes Email_Compose_Dialog
}    // ← closes namespace
