using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Upsilon.Common.Forms;
using Upsilon.Common.Library;
using System.ComponentModel;
using Toolkit.Properties;

namespace Upsilon.Apps.Tools.Toolkit.Tools
{
   public partial class FileTypeExtractor : UserControl, ITool
   {
      #region ITool

      private enum Arguments
      {
         e = 1,
         extentions,
         s,
         source,
         d,
         destination,
      }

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
      private readonly YListArgument<Arguments> _extentions;
      private readonly YValueArgument<Arguments> _source;
      private readonly YValueArgument<Arguments> _destination;

      public void Parse(string args)
      {
         _ = ArgumentParser.Parse(args);

         fileExtentions_TB.Text = string.Join(" ", _extentions.Values);

         sourceDirectory_TB.Text = _source.Value;

         destinationDirectory_TB.Text = _isDestinationDirectoryValid(_destination.Value) ? _destination.Value : string.Empty;
      }

      public string GetHelp() => ((YArgumentParser<Arguments>)ArgumentParser).GetHelp();

      #endregion

      public FileTypeExtractor()
      {
         InitializeComponent();

         Text = GetType().Name;

         YArgumentParser<Arguments> argumentParser = new(description: "Move all files of a given type from a directory to another.", addHelp: false);
         _extentions = new(description: "File Type extensions (ex : *.txt, *.mp3, etc...).", name: Arguments.extentions, Arguments.e, arg: "EXT", defaultValues: Array.Empty<string>());
         _source = new(description: "The source directory absolute path.", name: Arguments.source, alias: Arguments.s, arg: "SRC", defaultValue: string.Empty);
         _destination = new(description: "The destination directory absolute path.", name: Arguments.destination, alias: Arguments.d, arg: "DST", defaultValue: string.Empty);

         ArgumentParser = argumentParser
             .RegisterArgument(_extentions)
             .RegisterArgument(_source)
             .RegisterArgument(_destination);

         extract_B.Click += _extract_B_Click;
         browseSource_B.Click += _browse_B_Click;
         browseDestination_B.Click += _browse_B_Click;
      }

      private void _extract_B_Click(object? sender, EventArgs e)
      {
         if (!Directory.Exists(sourceDirectory_TB.Text))
         {
            _ = YUserInteract.Alert($"'{sourceDirectory_TB.Text}' is not an existing directory");
            return;
         }

         if (!_isDestinationDirectoryValid(destinationDirectory_TB.Text))
         {
            _ = YUserInteract.Alert($"'{destinationDirectory_TB.Text}' is not a valid destination directory");
            return;
         }

         string[] files = Directory.GetFiles(sourceDirectory_TB.Text, fileExtentions_TB.Text, SearchOption.AllDirectories)
             .Where(x => !x.Contains(destinationDirectory_TB.Text))
             .ToArray();

         foreach (string sourceFile in files)
         {
            string destFile = sourceFile.Replace(sourceDirectory_TB.Text, destinationDirectory_TB.Text);
            string destDir = Path.GetDirectoryName(destFile) ?? "./";

            if (!File.Exists(sourceFile))
            {
               log_TB.Text += $"'{sourceFile}' not found.";
               continue;
            }

            if (File.Exists(destFile))
            {
               log_TB.Text += $"'{destFile}' already exists.";
               continue;
            }

            if (!Directory.Exists(destDir))
            {
               _ = Directory.CreateDirectory(destDir);
            }

            File.Move(sourceFile, destFile);
            log_TB.Text += $"'{sourceFile}' moved to '{destFile}'.";
         }
      }

      private void _browse_B_Click(object? sender, EventArgs e)
      {
         FolderBrowserDialog browse = new();

         if (browse.ShowDialog() != DialogResult.OK)
         {
            return;
         }

         if (sender == browseSource_B)
         {
            sourceDirectory_TB.Text = browse.SelectedPath;
         }
         else if (_isDestinationDirectoryValid(browse.SelectedPath))
         {
            destinationDirectory_TB.Text = browse.SelectedPath;
         }
      }

      private static bool _isDestinationDirectoryValid(string? destinationDirectory)
      {
         if (string.IsNullOrWhiteSpace(destinationDirectory))
         {
            return false;
         }

         if (Directory.Exists(destinationDirectory))
         {
            return true;
         }

         try
         {
            _ = Directory.CreateDirectory(destinationDirectory ?? string.Empty);
            return true;
         }
         catch
         {
            return false;
         }
      }
   }
}
