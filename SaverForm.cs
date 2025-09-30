using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace Screensaver
{
  public class SaverForm : Form
  {
    private WebView2 _web;
    private Point _lastMousePos;
    private bool _armed;
    private System.Windows.Forms.Timer? _mouseCheckTimer;

    public SaverForm(bool isPrimary, SaverForm? mainForm = null)
    {
      FormBorderStyle = FormBorderStyle.None;
      StartPosition = FormStartPosition.Manual;
      // Span ALL monitors (entire virtual desktop)
      Bounds = SystemInformation.VirtualScreen;
      TopMost = true;
      KeyPreview = true;
      ShowInTaskbar = false;
      BackColor = Color.Black;

      // Single WebView2 spanning all screens
      _web = new WebView2 { Dock = DockStyle.Fill };
      Controls.Add(_web);

      Shown += async (_, __) =>
      {
        try
        {
          await _web.EnsureCoreWebView2Async();
          string htmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, "3pipesjs.html");
          _web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
          _web.CoreWebView2.Settings.AreDevToolsEnabled = false;
          _web.CoreWebView2.Settings.IsStatusBarEnabled = false;
          _web.CoreWebView2.Settings.IsZoomControlEnabled = false;
          _web.Source = new Uri(htmlPath);
          Cursor.Hide();
          
          // Delay before arming to avoid immediate exit from window setup
          await System.Threading.Tasks.Task.Delay(1500);
          _lastMousePos = Cursor.Position;
          _armed = true;
          
          // Start mouse position polling
          _mouseCheckTimer = new System.Windows.Forms.Timer { Interval = 100 }; // Check every 100ms
          _mouseCheckTimer.Tick += (s, ev) => CheckMouseMovement();
          _mouseCheckTimer.Start();
        }
        catch (Exception ex)
        {
          MessageBox.Show(ex.ToString(), "WebView2 initialization failed");
          ExitScreensaver();
        }
      };

      // Exit handlers (keyboard, mouse clicks, and wheel)
      KeyDown += (_, e) => ExitScreensaver();
      MouseDown += (_, __) => ExitScreensaver();
      MouseWheel += (_, __) => ExitScreensaver();
    }

    private void CheckMouseMovement()
    {
      if (!_armed) return;
      
      var currentPos = Cursor.Position;
      if (Distance(currentPos, _lastMousePos) > 5)
      {
        ExitScreensaver();
      }
    }

    private void ExitScreensaver()
    {
      if (!_armed) return;
      _armed = false; // prevent multiple exits
      Application.Exit();
    }

    private static double Distance(Point a, Point b)
    {
      int dx = a.X - b.X; int dy = a.Y - b.Y;
      return Math.Sqrt(dx * dx + dy * dy);
    }

    protected override CreateParams CreateParams
    {
      get
      {
        var cp = base.CreateParams;
        cp.ExStyle |= 0x80; // WS_EX_TOOLWINDOW to avoid alt-tab
        return cp;
      }
    }

    protected override void OnClosed(EventArgs e)
    {
      base.OnClosed(e);
      
      // Cleanup
      _mouseCheckTimer?.Stop();
      _mouseCheckTimer?.Dispose();
      
      try { Cursor.Show(); } catch { }
    }
  }
}
