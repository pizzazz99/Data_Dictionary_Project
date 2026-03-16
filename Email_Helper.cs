/*
 * =============================================================================
 * EMAIL HELPER - Email.cs
 * =============================================================================
 *
 * DESCRIPTION:
 * ------------
 * A self-contained, zero-dependency email helper class built on
 * System.Net.Mail (SMTP). Drop this single file into any C# project and
 * add "using Email_Helper;" to start sending email.
 *
 * CREDENTIAL RESOLUTION ORDER (first non-null value wins):
 *   1. Constructor / fluent parameters passed directly in code
 *   2. App config  (appsettings.json  or  App.config)
 *   3. Environment variables
 *
 * =============================================================================
 * QUICK START:
 * =============================================================================
 *
 *   // Minimal — credentials from config/environment
 *   await Email.Create()
 *       .To("alice@example.com")
 *       .Subject("Hello")
 *       .Body("Plain text body")
 *       .SendAsync();
 *
 *   // HTML with attachment
 *   await Email.Create()
 *       .To("alice@example.com", "bob@example.com")
 *       .CC("manager@example.com")
 *       .Subject("Report")
 *       .Html("<h1>Report</h1><p>See attached.</p>")
 *       .Attach(@"C:\reports\q3.pdf")
 *       .SendAsync();
 *
 *   // Embedded image in HTML body
 *   await Email.Create()
 *       .To("alice@example.com")
 *       .Subject("Look at this")
 *       .Html("<h1>Chart</h1><img src='cid:chart1'>")
 *       .EmbedImage(@"C:\images\chart.png", "chart1")
 *       .SendAsync();
 *
 *   // Override credentials inline
 *   await Email.Create()
 *       .Host("smtp.gmail.com", 587)
 *       .Credentials("me@gmail.com", "app-password")
 *       .From("me@gmail.com", "My App")
 *       .To("alice@example.com")
 *       .Subject("Test")
 *       .Body("Hello from Gmail")
 *       .SendAsync();
 *
 * =============================================================================
 * CONFIGURATION:
 * =============================================================================
 *
 * appsettings.json / App.config keys:
 *   Email:Host           SMTP hostname          e.g. smtp.gmail.com
 *   Email:Port           SMTP port              e.g. 587
 *   Email:Username       Auth username
 *   Email:Password       Auth password
 *   Email:From           Default sender address
 *   Email:FromName       Default sender display name
 *   Email:EnableSsl      true / false           default: true
 *
 * Environment variables (same keys, colon replaced with double-underscore):
 *   EMAIL__HOST, EMAIL__PORT, EMAIL__USERNAME, EMAIL__PASSWORD,
 *   EMAIL__FROM, EMAIL__FROMNAME, EMAIL__ENABLESSL
 *
 * =============================================================================
 * AUTHOR:      Mike Williams
 * VERSION:     1.0.0
 * LICENSE:     MIT
 * =============================================================================
 */

using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text.Json;
using System.Text.Json.Nodes;



namespace Email_Helper
{
  /// <summary>
  /// Fluent, zero-dependency SMTP email builder.
  /// Credentials resolve from: code → appsettings.json/App.config → environment.
  /// </summary>
  public class Email : IDisposable
  {
    // ── Internal State ────────────────────────────────────────────────────
    private string? _Host;
    private int? _Port;
    private string? _Username;
    private string? _Password;
    private bool? _Enable_Ssl;
    private string? _From_Address;
    private string? _From_Name;
    private readonly List<string> _To = new ( );
    private readonly List<string> _CC = new ( );
    private readonly List<string> _BCC = new ( );
    private string? _Subject;
    private string? _Body;
    private bool _Is_Html = false;
    private readonly List<Attachment> _Attachments = new ( );
    private readonly List<(string Path, string Content_Id)> _Embedded = new ( );
    private int _Timeout_Ms = 30_000;
    private bool _Disposed = false;

    // ── Factory ───────────────────────────────────────────────────────────

    /// <summary>Creates a new Email builder instance.</summary>
    public static Email Create ( ) => new Email ( );

    // ── SMTP Configuration ────────────────────────────────────────────────

    /// <summary>Sets the SMTP host and port explicitly.</summary>
    public Email Host ( string Host, int Port = 587 )
    {
      _Host = Host;
      _Port = Port;
      return this;
    }

    /// <summary>Sets SMTP credentials explicitly.</summary>
    public Email Credentials ( string Username, string Password )
    {
      _Username = Username;
      _Password = Password;
      return this;
    }

    /// <summary>Enables or disables SSL/TLS (default: true).</summary>
    public Email Ssl ( bool Enable = true )
    {
      _Enable_Ssl = Enable;
      return this;
    }

    /// <summary>Sets the connection timeout in milliseconds (default: 30000).</summary>
    public Email Timeout ( int Milliseconds )
    {
      _Timeout_Ms = Milliseconds;
      return this;
    }

    // ── Sender / Recipients ───────────────────────────────────────────────

    /// <summary>Sets the From address and optional display name.</summary>
    public Email From ( string Address, string? Display_Name = null )
    {
      _From_Address = Address;
      _From_Name = Display_Name;
      return this;
    }

    /// <summary>Adds one or more To recipients.</summary>
    public Email To ( params string [ ] Addresses )
    {
      _To.AddRange ( Addresses.Where ( A => !string.IsNullOrWhiteSpace ( A ) ) );
      return this;
    }

    /// <summary>Adds one or more CC recipients.</summary>
    public Email CC ( params string [ ] Addresses )
    {
      _CC.AddRange ( Addresses.Where ( A => !string.IsNullOrWhiteSpace ( A ) ) );
      return this;
    }

    /// <summary>Adds one or more BCC recipients.</summary>
    public Email BCC ( params string [ ] Addresses )
    {
      _BCC.AddRange ( Addresses.Where ( A => !string.IsNullOrWhiteSpace ( A ) ) );
      return this;
    }

    // ── Subject / Body ────────────────────────────────────────────────────

    /// <summary>Sets the email subject line.</summary>
    public Email Subject ( string Subject )
    {
      _Subject = Subject;
      return this;
    }

    /// <summary>Sets a plain-text body.</summary>
    public Email Body ( string Text )
    {
      _Body = Text;
      _Is_Html = false;
      return this;
    }

    /// <summary>Sets an HTML body.</summary>
    public Email Html ( string Html )
    {
      _Body = Html;
      _Is_Html = true;
      return this;
    }

    // ── Attachments ───────────────────────────────────────────────────────

    /// <summary>
    /// Attaches a file from disk.
    /// Optionally override the display name shown in the email client.
    /// </summary>
    public Email Attach ( string File_Path, string? Display_Name = null )
    {
      if ( !File.Exists ( File_Path ) )
        throw new FileNotFoundException ( $"Attachment not found: {File_Path}" );

      var Attachment = new Attachment ( File_Path );
      if ( !string.IsNullOrEmpty ( Display_Name ) )
        Attachment.Name = Display_Name;
      _Attachments.Add ( Attachment );
      return this;
    }

    /// <summary>
    /// Attaches a file from a byte array.
    /// </summary>
    public Email Attach ( byte [ ] Data, string File_Name, string Mime_Type = "application/octet-stream" )
    {
      var Stream = new MemoryStream ( Data );
      var Attachment = new Attachment ( Stream, File_Name, Mime_Type );
      _Attachments.Add ( Attachment );
      return this;
    }

    /// <summary>
    /// Embeds an image inline in the HTML body.
    /// Reference it in HTML as: &lt;img src="cid:YOUR_CONTENT_ID"&gt;
    /// </summary>
    public Email EmbedImage ( string Image_Path, string Content_Id )
    {
      if ( !File.Exists ( Image_Path ) )
        throw new FileNotFoundException ( $"Embedded image not found: {Image_Path}" );

      _Embedded.Add ( (Image_Path, Content_Id) );
      return this;
    }

    // ── Send ──────────────────────────────────────────────────────────────

    /// <summary>Sends the email asynchronously.</summary>
    public async Task SendAsync ( CancellationToken Cancellation_Token = default )
    {
      var Config = Resolve_Config ( );
      var Message = Build_Message ( Config );

      using var Client = new SmtpClient ( Config.Host, Config.Port )
      {
        EnableSsl = Config.Enable_Ssl,
        Credentials = new NetworkCredential ( Config.Username, Config.Password ),
        Timeout = _Timeout_Ms,
        DeliveryMethod = SmtpDeliveryMethod.Network,
        UseDefaultCredentials = false
      };

      await Client.SendMailAsync ( Message, Cancellation_Token );
    }

    /// <summary>Sends the email synchronously.</summary>
    public void Send ( )
    {
      SendAsync ( ).GetAwaiter ( ).GetResult ( );
    }

    // ── Internal Helpers ──────────────────────────────────────────────────

    private Resolved_Config Resolve_Config ( )
    {
      // Load file-based config once
      var File_Config = Load_File_Config ( );

      string Resolve ( string? Code_Val, string Config_Key, string Env_Key )
      {
        if ( !string.IsNullOrWhiteSpace ( Code_Val ) )
          return Code_Val!;

        if ( File_Config.TryGetValue ( Config_Key, out var File_Val ) &&
             !string.IsNullOrWhiteSpace ( File_Val ) )
          return File_Val!;

        var Env_Val = Environment.GetEnvironmentVariable ( Env_Key );
        return string.IsNullOrWhiteSpace ( Env_Val ) ? "" : Env_Val!;
      }

      int Resolve_Int ( int? Code_Val, string Config_Key, string Env_Key, int Fallback )
      {
        if ( Code_Val.HasValue )
          return Code_Val.Value;
        if ( File_Config.TryGetValue ( Config_Key, out var S ) && int.TryParse ( S, out int V ) )
          return V;
        var Env_Val = Environment.GetEnvironmentVariable ( Env_Key );
        return int.TryParse ( Env_Val, out int Ev ) ? Ev : Fallback;
      }

      bool Resolve_Bool ( bool? Code_Val, string Config_Key, string Env_Key, bool Fallback )
      {
        if ( Code_Val.HasValue )
          return Code_Val.Value;
        if ( File_Config.TryGetValue ( Config_Key, out var S ) && bool.TryParse ( S, out bool V ) )
          return V;
        var Env_Val = Environment.GetEnvironmentVariable ( Env_Key );
        return bool.TryParse ( Env_Val, out bool Ev ) ? Ev : Fallback;
      }

      var Host = Resolve ( _Host, "Email:Host", "EMAIL__HOST" );
      var Username = Resolve ( _Username, "Email:Username", "EMAIL__USERNAME" );
      var Password = Resolve ( _Password, "Email:Password", "EMAIL__PASSWORD" );
      var From = Resolve ( _From_Address, "Email:From", "EMAIL__FROM" );
      var From_Name = Resolve ( _From_Name, "Email:FromName", "EMAIL__FROMNAME" );
      var Port = Resolve_Int ( _Port, "Email:Port", "EMAIL__PORT", 587 );
      var Enable_Ssl = Resolve_Bool ( _Enable_Ssl, "Email:EnableSsl", "EMAIL__ENABLESSL", true );

      if ( string.IsNullOrWhiteSpace ( Host ) )
        throw new InvalidOperationException ( "Email: SMTP host is required. Set Email:Host in config or EMAIL__HOST environment variable." );
      if ( string.IsNullOrWhiteSpace ( From ) )
        throw new InvalidOperationException ( "Email: From address is required. Set Email:From in config or EMAIL__FROM environment variable." );
      if ( _To.Count == 0 )
        throw new InvalidOperationException ( "Email: At least one To recipient is required." );

      return new Resolved_Config ( Host, Port, Username, Password, Enable_Ssl, From, From_Name );
    }

    private MailMessage Build_Message ( Resolved_Config Config )
    {
      var From_Field = string.IsNullOrEmpty ( Config.From_Name )
          ? new MailAddress ( Config.From )
          : new MailAddress ( Config.From, Config.From_Name );

      var Message = new MailMessage { From = From_Field };

      foreach ( var Address in _To )
        Message.To.Add ( Address );
      foreach ( var Address in _CC )
        Message.CC.Add ( Address );
      foreach ( var Address in _BCC )
        Message.Bcc.Add ( Address );

      Message.Subject = _Subject ?? "";
      Message.IsBodyHtml = _Is_Html;

      // If we have embedded images, build an AlternateView so CIDs resolve
      if ( _Embedded.Count > 0 && _Is_Html )
      {
        var Html_View = AlternateView.CreateAlternateViewFromString (
            _Body ?? "", null, MediaTypeNames.Text.Html );

        foreach ( var (Path, Content_Id) in _Embedded )
        {
          var Ext = System.IO.Path.GetExtension ( Path ).TrimStart ( '.' ).ToLower ( );
          var Mime_Type = Ext switch
          {
            "png" => "image/png",
            "gif" => "image/gif",
            "jpg" => "image/jpeg",
            "jpeg" => "image/jpeg",
            "bmp" => "image/bmp",
            "webp" => "image/webp",
            _ => "image/png"
          };
          var Resource = new LinkedResource ( Path, Mime_Type )
          {
            ContentId = Content_Id,
            TransferEncoding = TransferEncoding.Base64
          };
          Html_View.LinkedResources.Add ( Resource );
        }

        Message.AlternateViews.Add ( Html_View );
      }
      else
      {
        Message.Body = _Body ?? "";
      }

      foreach ( var Attachment in _Attachments )
        Message.Attachments.Add ( Attachment );

      return Message;
    }

    /// <summary>
    /// Attempts to load config from appsettings.json then App.config.
    /// Returns an empty dictionary if neither is found.
    /// </summary>
    private static Dictionary<string, string> Load_File_Config ( )
    {
      var Result = new Dictionary<string, string> ( StringComparer.OrdinalIgnoreCase );

      // ── appsettings.json ──────────────────────────────────────────────
      var App_Settings_Path = Path.Combine ( AppContext.BaseDirectory, "appsettings.json" );
      if ( File.Exists ( App_Settings_Path ) )
      {
        try
        {
          var Json = File.ReadAllText ( App_Settings_Path );
          var Doc = JsonDocument.Parse ( Json );

          if ( doc_try_get ( Doc.RootElement, "Email", out var Email_Section ) )
          {
            foreach ( var Prop in Email_Section.EnumerateObject ( ) )
              Result [ $"Email:{Prop.Name}" ] = Prop.Value.GetString ( ) ?? "";
          }
        }
        catch { /* ignore malformed JSON */ }
      }

      // ── App.config / web.config  (appSettings section) ───────────────
      try
      {
        var App_Config = System.Configuration.ConfigurationManager.AppSettings;
        foreach ( string? Key in App_Config.AllKeys )
        {
          if ( Key != null && Key.StartsWith ( "Email:", StringComparison.OrdinalIgnoreCase ) )
            Result [ Key ] = App_Config [ Key ] ?? "";
        }
      }
      catch { /* System.Configuration not available in all runtimes */ }

      return Result;

      static bool doc_try_get ( JsonElement Element, string Key, out JsonElement Value )
      {
        foreach ( var Prop in Element.EnumerateObject ( ) )
        {
          if ( Prop.Name.Equals ( Key, StringComparison.OrdinalIgnoreCase ) )
          {
            Value = Prop.Value;
            return true;
          }
        }
        Value = default;
        return false;
      }
    }

    // ── IDisposable ───────────────────────────────────────────────────────

    public void Dispose ( )
    {
      if ( _Disposed )
        return;
      _Disposed = true;
      foreach ( var A in _Attachments )
        A.Dispose ( );
    }

    // ── Internal Config Record ────────────────────────────────────────────

    private record Resolved_Config (
        string Host,
        int Port,
        string Username,
        string Password,
        bool Enable_Ssl,
        string From,
        string From_Name );
  }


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
          Path.Combine ( AppContext.BaseDirectory, "appsettings.json" );

      // ── Constructor ───────────────────────────────────────────────────────

      public Email_Settings_Dialog ( )
      {
        Text = "Email Settings";
        Size = new Size ( 420, 370 );
        MinimumSize = new Size ( 420, 370 );
        MaximumSize = new Size ( 420, 370 );
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var Main = new TableLayoutPanel
        {
          Dock = DockStyle.Fill,
          Padding = new Padding ( 16 ),
          ColumnCount = 2,
          RowCount = 9,
          AutoSize = false
        };
        Main.ColumnStyles.Add ( new ColumnStyle ( SizeType.Absolute, 100 ) );
        Main.ColumnStyles.Add ( new ColumnStyle ( SizeType.Percent, 100 ) );
        for ( int I = 0; I < 9; I++ )
          Main.RowStyles.Add ( new RowStyle ( SizeType.AutoSize ) );

        int Row = 0;

        _Txt_Host = Add_Row ( Main, "SMTP Host:", "smtp.gmail.com", Row++ );
        _Txt_Port = Add_Row ( Main, "Port:", "587", Row++ );
        _Txt_Username = Add_Row ( Main, "Username:", "", Row++ );
        _Txt_Password = Add_Row ( Main, "App Password:", "", Row++, Password: true );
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
          _Lbl_Status.Text = "App Password is required.";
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

