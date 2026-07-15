using FindR.Properties;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Upsilon.Common.Forms;

namespace Upsilon.Apps.Tools.FindR
{
   public partial class AddExtensionsControl : UserControl, IYWindow
   {
      #region IYWindow

      public Icon Icon => Resources.Icon;

      private YWindow? _window = null;
      public YWindow Window
      {
         get
         {
            if (_window == null
                || _window.IsDisposed)
            {
               _window = YWindow.FromControl(this);
            }

            return _window;
         }
         set
         {
            if (_window != value) _window = value;
         }
      }

      #endregion

      public string Extentions
      {
         get
         {
            return string.Join('|', extensions_CLB.CheckedItems.Cast<string>());
         }
      }

      private AddExtensionsControl(string[] extensions)
      {
         InitializeComponent();

         Text = "Extensions";

         extensions_CLB.Items.AddRange(extensions);
         checkAll_B.Click += _checkUncheckAll_B_Click;
         uncheckAll_B.Click += _checkUncheckAll_B_Click;
      }

      private void _checkUncheckAll_B_Click(object? sender, EventArgs e)
      {
         for (int i = 0; i < extensions_CLB.Items.Count; i++)
         {
            extensions_CLB.SetItemChecked(i, sender == checkAll_B);
         }
      }

      public static string ShowDialog(string[] extensions)
      {
         AddExtensionsControl control = new(extensions);
         YWindow form = YWindow.FromControl(control);

         return form.ShowDialog() != DialogResult.OK ? string.Empty : control.Extentions;
      }
   }
}
