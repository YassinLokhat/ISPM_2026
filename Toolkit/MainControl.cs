using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Upsilon.Apps.Tools.Toolkit.Tools;
using Upsilon.Common.Forms;
using Upsilon.Common.Library;
using System.ComponentModel;
using Toolkit.Properties;

namespace Upsilon.Apps.Tools.Toolkit
{
   public partial class MainControl : UserControl, IYWindow
   {
      #region IYWindow

      public Icon Icon => Resources.Icon;

      private YWindow? _window = null;
      [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

      private readonly List<ITool> _tools;

      public MainControl(string[] args)
      {
         InitializeComponent();

         Text = YAssemblyInformations.GetAppTitle(YVersionFormat.Simple, true);

         YException.LogFile = Path.Combine(YAssemblyInformations.GetAssemblyDirectory(), "unhandled.exceptions.log");

         Type[] toolTypes = Assembly
             .GetExecutingAssembly()
             .GetTypes()
             .Where(t => t != typeof(ITool) && typeof(ITool).IsAssignableFrom(t))
             .ToArray();

         _tools = new();

         foreach (Type toolType in toolTypes)
         {
            if (Activator.CreateInstance(toolType) is ITool tool)
            {
               _tools.Add(tool);
            }
         }

         if (args.Length != 0)
         {
            string toolName = args.First();
            args = args[1..];

            ITool? tool = _tools.FirstOrDefault(t => t.GetType().Name == toolName);

            if (tool != null)
            {
               _open(tool, args);
            }
            else
            {
               _ = YUserInteract.Alert($"'{toolName}' is not a {nameof(ITool)}");
            }
         }

         tools_LB.Items.AddRange(_tools.Select(x => x.GetType().Name).ToArray());

         tools_LB.SelectedIndexChanged += _tools_LB_SelectedIndexChanged;
         open_B.Click += _open_B_Click;
      }

      private void _open_B_Click(object? sender, EventArgs e)
      {
         if (tools_LB.SelectedItem == null)
            return;

         ITool? tool = _tools.FirstOrDefault(t => t.GetType().Name == tools_LB.SelectedItem.ToString());

         if (tool != null)
         {
            _open(tool);
         }
         else
         {
            _ = YUserInteract.Alert($"'{tools_LB.SelectedItem}' is not a {nameof(ITool)}");
         }
      }

      private void _tools_LB_SelectedIndexChanged(object? sender, EventArgs e)
      {
         if (tools_LB.SelectedItem == null)
            return;

         ITool? tool = _tools.FirstOrDefault(t => t.GetType().Name == tools_LB.SelectedItem.ToString());

         if (tool != null)
         {
            help_TB.Text = tool.GetHelp();
         }
         else
         {
            _ = YUserInteract.Alert($"'{tools_LB.SelectedItem}' is not a {nameof(ITool)}");
         }
      }

      private void _open(ITool tool, string[]? args = null)
      {
         try
         {
            tool.Parse(args != null ? YRawArgumentParser.JoinArgs(args) : arguments_TB.Text);
            _ = tool.Window.ShowDialog();
         }
         catch (Exception ex)
         {
            _ = YUserInteract.Alert(ex.Message);
         }
      }
   }
}
