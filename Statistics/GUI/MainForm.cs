using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Upsilon.Apps.Tools.Statistics.Model;
using Upsilon.Common.Forms;
using Upsilon.Common.Library;

namespace Upsilon.Apps.Tools.Statistics.GUI
{
   public partial class MainForm : Form
   {
      private enum Config
      {
         RecentFiles,
      }

      private readonly YConfigurationProvider<Config> _configurationProvider;
      private readonly List<string> _recentFiles;

      public MainForm()
      {
         InitializeComponent();

         Text = YAssemblyInformations.GetAppTitle(YVersionFormat.Simple, true);

         _configurationProvider = new YConfigurationProvider<Config>();

         _recentFiles = _configurationProvider.HasConfiguration(Config.RecentFiles)
             ? _configurationProvider.GetConfiguration<List<string>>(Config.RecentFiles) ?? new()
             : new();

         _syncRecentFiles();
      }

      private void _syncRecentFiles()
      {
         _configurationProvider.SetConfiguration(Config.RecentFiles, _recentFiles);
         recentFilesToolStripMenuItem.DropDownItems.Clear();

         for (int i = 0; i < _recentFiles.Count && i < 9; i++)
         {
            string file = _recentFiles[i];

            ToolStripMenuItem toolStripMenuItem = new()
            {
               AutoSize = true,
               Text = file,
               ToolTipText = file,
               ShowShortcutKeys = true,
               ShortcutKeys = Keys.Control | (Keys.D0 + i + 1)
            };

            toolStripMenuItem.Click += _toolStripMenuItem_Click;

            _ = recentFilesToolStripMenuItem.DropDownItems.Add(toolStripMenuItem);
         }

         recentFilesToolStripMenuItem.Enabled = recentFilesToolStripMenuItem.DropDownItems.Count != 0;
      }

      private void _toolStripMenuItem_Click(object? sender, EventArgs e)
      {
         ToolStripMenuItem? toolStripMenuItem = sender as ToolStripMenuItem;

         _loadCsv(toolStripMenuItem?.Text ?? string.Empty);
      }

      private void _openToolStripMenuItem_Click(object sender, EventArgs e)
      {
         OpenFileDialog openFileDialog = new()
         {
            Title = "Open Comma separated CSV file",
            Filter = "Comma separated CSV file (*.csv)|*.csv|All files (*)|*",
         };

         if (openFileDialog.ShowDialog() != DialogResult.OK)
         {
            return;
         }

         _loadCsv(openFileDialog.FileName);
      }

      private void _loadCsv(string csvFile)
      {
         List<string> keys = new();
         string[] lines;

         try
         {
            lines = File.ReadAllLines(csvFile)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToArray();

            if (!lines.Any())
            {
               throw new Exception("File is empty.");
            }
         }
         catch (Exception ex)
         {
            _ = YUserInteract.Alert(ex.Message);
            return;
         }

         Text = YAssemblyInformations.GetAppTitle(YVersionFormat.Simple, true) + " - " + Path.GetFileName(csvFile);

         _ = _recentFiles.Remove(csvFile);
         _recentFiles.Insert(0, csvFile);
         _syncRecentFiles();

         string[] valueNames = lines[0].SplitNotNull(',');
         lines = lines[1..].Reverse().ToArray();
         string keyName = valueNames[0];
         valueNames = valueNames[1..];
         List<List<double>> valuesSet = new();

         foreach (string? line in lines)
         {
            string[] data = line.SplitNotNull(',');

            if (data.Length != valueNames.Length + 1)
            {
               continue;
            }

            keys.Add(data[0]);
            data = data[1..];

            for (int i = 0; i < data.Length; i++)
            {
               if (i >= valuesSet.Count)
               {
                  valuesSet.Add(new List<double>());
               }

               valuesSet[i].Add(double.Parse(data[i]));
            }
         }

         statisticSetContainer_SSC.Clear();
         for (int i = 0; i < valuesSet.Count; i++)
         {
            StatisticSet set = new(keyName: keyName,
                valueName: valueNames[i],
                keys: keys,
                values: valuesSet[i]);

            statisticSetContainer_SSC.Add(set);
         }
      }
   }
}
