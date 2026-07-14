using System;
using System.Drawing;
using System.Windows.Forms;
using Upsilon.Common.Forms;
using Upsilon.Common.Library;
using System.ComponentModel;
using Toolkit.Properties;

namespace Upsilon.Apps.Tools.Toolkit.Tools
{
   public partial class SmartDuplicate : UserControl, ITool
   {
      private enum Arguments
      {
         
      }

      #region ITool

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

      public YRawArgumentParser ArgumentParser { get; private set; }

      public void Parse(string args) { }

      public string GetHelp() => ((YArgumentParser<Arguments>)ArgumentParser).GetHelp();

      #endregion

      private enum Config
      {
         Opacity,
         Pin,
      }

      private readonly YConfigurationProvider<Config> _configProvider;
      private double _opacity = 0.50;

      public SmartDuplicate()
      {
         InitializeComponent();

         Text = GetType().Name;

         ArgumentParser = new YArgumentParser<Arguments>(description: "Duplicate texte and replace specific parts.", addHelp: false);

         _configProvider = new YConfigurationProvider<Config>($"./Tools/{nameof(SmartDuplicate)}/{nameof(SmartDuplicate)}.config");

         if (_configProvider.HasConfiguration(Config.Opacity))
         {
            _opacity = _configProvider.GetConfiguration<double>(Config.Opacity);
         }

         if (_configProvider.HasConfiguration(Config.Pin))
         {
            Window.TopMost = _configProvider.GetConfiguration<bool>(Config.Pin);

            tssbPin.Visible = Window.TopMost;
            tssbUnpin.Visible = !Window.TopMost;
         }

         _opacity_TB.Value = (int)(_opacity * 100);
         _opacity_TB.ValueChanged += _opacity_TB_ValueChanged;

         _data_dgv.EnableHeadersVisualStyles = false;
         _data_dgv.ColumnHeadersDefaultCellStyle.BackColor
             = _data_dgv.RowHeadersDefaultCellStyle.BackColor
             = _data_dgv.DefaultCellStyle.BackColor
             = Color.Black;
         _data_dgv.ColumnHeadersDefaultCellStyle.ForeColor
             = _data_dgv.RowHeadersDefaultCellStyle.ForeColor
             = _data_dgv.DefaultCellStyle.ForeColor
             = Color.White;

         _ = YHotKeyManager.RegisterHotKey(Keys.D, KeyModifiers.Alt | KeyModifiers.Control);
         _ = YHotKeyManager.RegisterHotKey(Keys.D, KeyModifiers.Control | KeyModifiers.Shift);
         YHotKeyManager.HotKeyPressed += _hotKeyManager_HotKeyPressed1;

         tssbPin.Click += _cbPin_CheckedChanged;
         tssbUnpin.Click += _cbPin_CheckedChanged;
         Resize += _smartDuplicate_Resize;

         HandleCreated += _handleCreated;
      }

      private void _smartDuplicate_Resize(object? sender, EventArgs e)
      {
         _opacity_TB.Location = new Point(_opacity_TB.Location.X, Height - _opacity_TB.Height);
      }

      private void _handleCreated(object? sender, EventArgs e)
      {
         Window.FormClosing += _mainForm_FormClosing;
         Window.Activated += _mainForm_Activated;
         Window.Deactivate += _mainForm_Deactivate;
      }

      private void _opacity_TB_ValueChanged(object? sender, EventArgs e)
      {
         _opacity = (double)_opacity_TB.Value / 100;
      }

      private void _mainForm_FormClosing(object? sender, FormClosingEventArgs e)
      {
         _configProvider.SetConfiguration(Config.Opacity, _opacity);
         _configProvider.SetConfiguration(Config.Pin, Window.TopMost);
      }

      private void _hotKeyManager_HotKeyPressed1(object? sender, YHotKeyEventArgs e)
      {
         try
         {
            string sourceText = Clipboard.GetText();
            string targetText = "";

            if (string.IsNullOrEmpty(sourceText))
               return;

            for (int i = 1; i < _data_dgv.ColumnCount; i++)
            {
               string text = sourceText;

               for (int j = 0; j < _data_dgv.Rows.Count - 1; j++)
               {
                  string source = $"{_data_dgv.Rows[j].Cells[0].Value}";
                  string target = $"{_data_dgv.Rows[j].Cells[i].Value}";

                  if (!string.IsNullOrEmpty(source))
                  {
                     text = text.Replace(source, target);
                  }
               }

               targetText += text;
            }

            if ((e.Modifiers & KeyModifiers.Alt) == KeyModifiers.Alt)
            {
               targetText = sourceText + targetText;
            }

            Clipboard.SetText(targetText);
         }
         catch (Exception ex)
         {
            _ = YUserInteract.Alert(ex.Message);
         }
      }

      private void _mainForm_Activated(object? sender, EventArgs e)
      {
         try { Window.Opacity = 1.00; } catch { }
      }

      private void _mainForm_Deactivate(object? sender, EventArgs e)
      {
         try { Window.Opacity = _opacity; } catch { }
      }

      private void _removeDestinationToolStripMenuItem_Click(object? sender, EventArgs e)
      {
         _data_dgv.Columns.RemoveAt(_data_dgv.Columns.Count - 1);

         removeDestinationToolStripMenuItem.Enabled = _data_dgv.Columns.Count > 2;
      }

      private void _addDestinationToolStripMenuItem_Click(object? sender, EventArgs e)
      {
         DataGridViewTextBoxColumn destination = new()
         {
            HeaderText = "Destination " + _data_dgv.Columns.Count,
            Name = "Column" + (_data_dgv.Columns.Count + 1),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
            SortMode = DataGridViewColumnSortMode.NotSortable,
         };

         _ = _data_dgv.Columns.Add(destination);

         removeDestinationToolStripMenuItem.Enabled = _data_dgv.Columns.Count > 2;
      }

      private void _cbPin_CheckedChanged(object? sender, EventArgs e)
      {
         Window.TopMost = !Window.TopMost;

         tssbPin.Visible = Window.TopMost;
         tssbUnpin.Visible = !Window.TopMost;
      }
   }
}