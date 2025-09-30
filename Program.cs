using System;
using System.Linq;
using System.Windows.Forms;

namespace Screensaver
{
  internal static class Program
  {
    [STAThread]
    static void Main(string[] args)
    {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);

      string mode = args.FirstOrDefault()?.ToLowerInvariant() ?? "/s";
      if (mode.StartsWith("/c"))
      {
        MessageBox.Show("No configuration.", "3D Pipes Screensaver", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return;
      }

      // Single window spanning all monitors - simpler approach
      var mainForm = new SaverForm(isPrimary: true);
      Application.Run(mainForm);
    }
  }
}
