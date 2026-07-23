using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows.Forms;

namespace Data_Dictionary_Generator
{
  internal class Email_Settings_Dialog : Form
  {
    // ── Controls ──────────────────────────────────────────────────────────
    private readonly TextBox _Txt_Host;
    private readonly TextBox _Txt_Port;
    private readonly TextBox _Txt_Username;
    private readonly TextBox _Txt_Password;
    private readonly TextBox _Txt_From;
    private readonly TextBox _Txt_From_Name;
    private readonly Button _Btn_Save;
    private readonly Button _Btn_Cancel;
    private readonly Label _Lbl_Status;

    private static readonly string Config_Path =
     Path.Combine (
         Directory.GetParent ( AppContext.BaseDirectory )?.Parent?.Parent?.Parent?.FullName
         ?? AppContext.BaseDirectory,
         "appsettings.json" );

    // ── Constructor ───────────────────────────────────────────────────────

    public Email_Settings_Dialog ( )
    {
      Text = "Email Settings";
      Size = new Size ( 420, 400 );
      MinimumSize = new Size ( 420, 400 );
      MaximumSize = new Size ( 420, 400 );
      StartPosition = FormStartPosition.CenterParent;
      FormBorderStyle = FormBorderStyle.FixedDialog;
      MaximizeBox = false;
      MinimizeBox = false;

      var Main = new TableLayoutPanel
      {
        Dock = DockStyle.Fill,
        Padding = new Padding ( 16 ),
        ColumnCount = 2,
        RowCount = 10,
        AutoSize = false
      };
      Main.ColumnStyles.Add ( new ColumnStyle ( SizeType.Absolute, 100 ) );
      Main.ColumnStyles.Add ( new ColumnStyle ( SizeType.Percent, 100 ) );
      for ( int I = 0; I < 10; I++ )
        Main.RowStyles.Add ( new RowStyle ( SizeType.AutoSize ) );

      int Row = 0;

      _Txt_Host = Add_Row ( Main, "SMTP Host:", "smtp.gmail.com", Row++ );
      _Txt_Port = Add_Row ( Main, "Port:", "587", Row++ );
      _Txt_Username = Add_Row ( Main, "Username:", "", Row++ );
      _Txt_Password = Add_Row ( Main, "App Password:", "", Row++, Password: true );

      // Warning note under password field
      Main.Controls.Add ( new Label ( ), 0, Row );
      Main.Controls.Add ( new Label
      {
        Text = "⚠  This must be a Google App Password, not your regular Gmail password.",
        Dock = DockStyle.Fill,
        ForeColor = Color.DarkOrange,
        Font = new Font ( "Segoe UI", 8F, FontStyle.Italic ),
        Margin = new Padding ( 0, 0, 0, 6 ),
        AutoSize = false
      }, 1, Row++ );

      _Txt_From = Add_Row ( Main, "From:", "", Row++ );
      _Txt_From_Name = Add_Row ( Main, "Display Name:", "", Row++ );

      // Help link
      Main.Controls.Add ( new Label ( ), 0, Row );
      var Lbl_Help = new LinkLabel
      {
        Text = "How to create a Google App Password",
        Dock = DockStyle.Fill,
        Margin = new Padding ( 0, 2, 0, 8 ),
        Font = new Font ( "Segoe UI", 8.5F )
      };
      Lbl_Help.LinkClicked += ( S, E ) =>
          System.Diagnostics.Process.Start ( new System.Diagnostics.ProcessStartInfo
          {
            FileName = "https://myaccount.google.com/apppasswords",
            UseShellExecute = true
          } );
      Main.Controls.Add ( Lbl_Help, 1, Row++ );

      // Status label
      _Lbl_Status = new Label
      {
        Dock = DockStyle.Fill,
        ForeColor = Color.DarkRed,
        Font = new Font ( "Segoe UI", 8.5F ),
        Margin = new Padding ( 0, 2, 0, 4 )
      };
      Main.Controls.Add ( new Label ( ), 0, Row );
      Main.Controls.Add ( _Lbl_Status, 1, Row++ );

      // Buttons
      var Btn_Panel = new FlowLayoutPanel
      {
        FlowDirection = FlowDirection.RightToLeft,
        Dock = DockStyle.Fill,
        AutoSize = true,
        Margin = new Padding ( 0, 4, 0, 0 )
      };
      _Btn_Cancel = new Button
      {
        Text = "Cancel",
        Size = new Size ( 80, 28 ),
        DialogResult = DialogResult.Cancel,
        Margin = new Padding ( 6, 0, 0, 0 )
      };
      _Btn_Save = new Button
      {
        Text = "Save",
        Size = new Size ( 80, 28 ),
        Margin = new Padding ( 6, 0, 0, 0 )
      };
      Btn_Panel.Controls.Add ( _Btn_Cancel );
      Btn_Panel.Controls.Add ( _Btn_Save );
      Main.Controls.Add ( new Label ( ), 0, Row );
      Main.Controls.Add ( Btn_Panel, 1, Row++ );

      Controls.Add ( Main );
      CancelButton = _Btn_Cancel;
      AcceptButton = _Btn_Save;

      _Btn_Save.Click += On_Save_Click;

      Load_Existing_Config ( );
    }

    // ── Load existing values into fields ──────────────────────────────────

    private void Load_Existing_Config ( )
    {
      if ( !File.Exists ( Config_Path ) )
        return;
      try
      {
        var Json = File.ReadAllText ( Config_Path );
        var Doc = JsonDocument.Parse ( Json );
        if ( !Doc.RootElement.TryGetProperty ( "Email", out var S ) )
          return;

        Set_If_Present ( S, "Host", _Txt_Host );
        Set_If_Present ( S, "Port", _Txt_Port );
        Set_If_Present ( S, "Username", _Txt_Username );
        Set_If_Present ( S, "Password", _Txt_Password );
        Set_If_Present ( S, "From", _Txt_From );
        Set_If_Present ( S, "FromName", _Txt_From_Name );
      }
      catch { /* ignore — fields stay at defaults */ }
    }

    private static void Set_If_Present ( JsonElement Section, string Key, TextBox Txt )
    {
      if ( Section.TryGetProperty ( Key, out var Val ) )
      {
        var S = Val.GetString ( );
        if ( !string.IsNullOrWhiteSpace ( S ) )
          Txt.Text = S;
      }
    }

    // ── Save ──────────────────────────────────────────────────────────────

    private void On_Save_Click ( object? Sender, EventArgs E )
    {
      _Lbl_Status.ForeColor = Color.DarkRed;

      if ( string.IsNullOrWhiteSpace ( _Txt_Host.Text ) )
      {
        _Lbl_Status.Text = "SMTP Host is required.";
        return;
      }
      if ( string.IsNullOrWhiteSpace ( _Txt_Username.Text ) )
      {
        _Lbl_Status.Text = "Username is required.";
        return;
      }
      if ( string.IsNullOrWhiteSpace ( _Txt_Password.Text ) )
      {
        _Lbl_Status.Text = "Google App Password is required.";
        return;
      }
      if ( string.IsNullOrWhiteSpace ( _Txt_From.Text ) )
      {
        _Lbl_Status.Text = "From address is required.";
        return;
      }

      try
      {
        // Read existing JSON so we don't wipe other sections
        JsonObject Root;
        if ( File.Exists ( Config_Path ) )
        {
          Root = JsonNode.Parse ( File.ReadAllText ( Config_Path ) )?.AsObject ( )
                 ?? new JsonObject ( );
        }
        else
        {
          Root = new JsonObject ( );
        }

        Root [ "Email" ] = new JsonObject
        {
          [ "Host" ] = _Txt_Host.Text.Trim ( ),
          [ "Port" ] = _Txt_Port.Text.Trim ( ),
          [ "Username" ] = _Txt_Username.Text.Trim ( ),
          [ "Password" ] = _Txt_Password.Text.Trim ( ),
          [ "From" ] = _Txt_From.Text.Trim ( ),
          [ "FromName" ] = _Txt_From_Name.Text.Trim ( ),
          [ "EnableSsl" ] = "true"
        };

        File.WriteAllText ( Config_Path,
            Root.ToJsonString ( new JsonSerializerOptions { WriteIndented = true } ) );

        DialogResult = DialogResult.OK;
        Close ( );
      }
      catch ( Exception Ex )
      {
        _Lbl_Status.Text = $"Could not save: {Ex.Message}";
      }
    }

    // ── Helper ────────────────────────────────────────────────────────────

    private static TextBox Add_Row ( TableLayoutPanel Table, string Label_Text,
        string Default, int Row, bool Password = false )
    {
      Table.Controls.Add ( new Label
      {
        Text = Label_Text,
        TextAlign = ContentAlignment.MiddleRight,
        Dock = DockStyle.Fill,
        Margin = new Padding ( 0, 6, 6, 0 ),
        Font = new Font ( "Segoe UI", 9F )
      }, 0, Row );

      var Txt = new TextBox
      {
        Text = Default,
        Dock = DockStyle.Fill,
        Margin = new Padding ( 0, 3, 0, 3 ),
        Font = new Font ( "Segoe UI", 9F ),
        PasswordChar = Password ? '●' : '\0'
      };
      Table.Controls.Add ( Txt, 1, Row );
      return Txt;
    }
  }
}
