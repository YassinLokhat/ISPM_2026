using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Upsilon.Apps.Tools.FindR.Models;
using Upsilon.Apps.Tools.FindR.Models.Filters;
using Upsilon.Common.Forms;
using Upsilon.Common.Library;
using FindR.Properties;

namespace Upsilon.Apps.Tools.FindR
{
   public partial class MainControl : UserControl, IYWindow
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

      private Context _context = new();
      public Context Context
      {
         get => _context;
         set
         {
            if (_context == value)
            {
               return;
            }

            _context = value;

            _updateContextGUI();
         }
      }

      private readonly YLocker _locker = new();

      public MainControl(string[] args)
      {
         InitializeComponent();

         Text = YAssemblyInformations.GetAppTitle(YVersionFormat.Simple, true);

         searchResult_TV.ImageList = new ImageList();
         searchResult_TV.ImageList.Images.Add(nameof(Resources.Icon), Resources.Icon);
         searchResult_TV.ImageList.Images.Add(nameof(Resources.FolderIcon), Resources.FolderIcon);
         searchResult_TV.ImageList.Images.Add(nameof(Resources.FileIcon), Resources.FileIcon);
         searchResult_TV.ImageList.Images.Add(nameof(Resources.HitIcon), Resources.HitIcon);

         searchResult_TV.NodeMouseDoubleClick += _searchResult_TV_NodeMouseDoubleClick;

         workingDirectory_TB.TextChanged += _workingDirectory_TB_TextChanged;
         maxFileSize_NUD.ValueChanged += _maxFileSize_NUD_ValueChanged;
         browse_B.Click += _browse_B_Click;

         showExtentionsInclusion_B.Click += _showExtentions_B_Click;
         showExtentionsExclusion_B.Click += _showExtentions_B_Click;

         includeFileDirectory_TB.TextChanged += _filter_Changed;
         includeFileName_TB.TextChanged += _filter_Changed;
         includeFileExtension_TB.TextChanged += _filter_Changed;
         excludeFileDirectory_TB.TextChanged += _filter_Changed;
         excludeFileName_TB.TextChanged += _filter_Changed;
         excludeFileExtension_TB.TextChanged += _filter_Changed;

         searchPattern_TB.TextChanged += _searchFilter_Changed;
         regex_RB.CheckedChanged += _searchFilter_Changed;
         extended_RB.CheckedChanged += _searchFilter_Changed;
         plainText_RB.CheckedChanged += _searchFilter_Changed;
         ignoreCase_CKB.CheckedChanged += _searchFilter_Changed;
         matchWord_CKB.CheckedChanged += _searchFilter_Changed;

         clearIncludeFileDirectory_B.Click += _clear_B_Click;
         clearIncludeFileName_B.Click += _clear_B_Click;
         clearIncludeFileExtension_B.Click += _clear_B_Click;
         clearExcludeFileDirectory_B.Click += _clear_B_Click;
         clearExcludeFileName_B.Click += _clear_B_Click;
         clearExcludeFileExtension_B.Click += _clear_B_Click;
         clearSearchPattern_B.Click += _clear_B_Click;
         clearReplaceBy_B.Click += _clear_B_Click;

         findAll_B.Click += _findOrReplaceAll_B_Click;
         replaceAll_B.Click += _findOrReplaceAll_B_Click;

         searchPattern_TB.KeyUp += _textbox_Validated;
         replaceBy_TB.KeyUp += _textbox_Validated;
         workingDirectory_TB.KeyUp += _textbox_Validated;

         HandleCreated += _handleCreated;

         if (args.Any(x => !x.IsNullOrWhiteSpace()))
         {
            _open(string.Join(' ', args));
         }
      }

      private void _handleCreated(object? sender, EventArgs e)
      {
         Window.AcceptButton = Window.CancelButton = new Button();
      }

      private void _textbox_Validated(object? sender, KeyEventArgs e)
      {
         if (e.KeyCode == Keys.Enter)
         {
            if (sender == workingDirectory_TB)
            {
               _browse_B_Click(browse_B, e);
            }
            else if (sender == replaceBy_TB)
            {
               _findOrReplaceAll_B_Click(replaceAll_B, e);
            }
            else
            {
               _findOrReplaceAll_B_Click(findAll_B, e);
            }
         }
      }

      private void _clear_B_Click(object? sender, EventArgs e)
      {
         if (sender is not Button button)
         {
            return;
         }

         if (button.Parent.Controls.Cast<Control>().FirstOrDefault(x => x.GetType() == typeof(TextBox)) is TextBox textBox)
         {
            textBox.Text = string.Empty;
         }
      }

      private void _updateContextGUI()
      {
         if (!Directory.Exists(Context.WorkingDirectory))
         {
            _browse_B_Click(browse_B, EventArgs.Empty);
         }

         Context.Reload();

         workingDirectoryTotalFiles_L.Text = Context.ToString();
         filteredFiles_L.Text = string.Empty;
         searchResult_L.Text = string.Empty;

         searchResult_TV.Nodes.Clear();

         _locker.Lock();

         workingDirectory_TB.Text = _context.WorkingDirectory;
         maxFileSize_NUD.Value = _context.MaximumFileSize;

         includeFileDirectory_TB.Text = Context.FilterContainer.IncludeFileDirectoryFilter.Criteria;
         includeFileName_TB.Text = Context.FilterContainer.IncludeFileNameFilter.Criteria;
         includeFileExtension_TB.Text = Context.FilterContainer.IncludeFileExtentionFilter.Criteria;
         excludeFileDirectory_TB.Text = Context.FilterContainer.ExcludeFileDirectoryFilter.Criteria;
         excludeFileName_TB.Text = Context.FilterContainer.ExcludeFileNameFilter.Criteria;
         excludeFileExtension_TB.Text = Context.FilterContainer.ExcludeFileExtentionFilter.Criteria;

         _locker.Unlock();
      }

      private void _searchResult_TV_NodeMouseDoubleClick(object? sender, TreeNodeMouseClickEventArgs e)
      {
         if (e.Node.Nodes.Count != 0)
         {
            return;
         }

         if (File.Exists(e.Node.Name))
         {
            try
            {
               _ = Upsilon.Common.Library.YStaticMethods.ProcessStart("notepad++", $"\"{e.Node.Name}\"");
            }
            catch
            {
               _ = Upsilon.Common.Library.YStaticMethods.OpenFileOrUrl(e.Node.Name);
            }
         }
         else
         {
            try
            {
               _ = Upsilon.Common.Library.YStaticMethods.ProcessStart("notepad++", $"\"{e.Node.Parent.Name}\" {e.Node.Name}");
            }
            catch
            {
               _ = Upsilon.Common.Library.YStaticMethods.OpenFileOrUrl(e.Node.Parent.Name);
            }
         }
      }

      private void _findOrReplaceAll_B_Click(object? sender, EventArgs e)
      {
         if (!Directory.Exists(workingDirectory_TB.Text))
         {
            return;
         }

         if (sender == replaceAll_B
             && (searchPattern_TB.Text.IsNullOrEmpty()
                 || YUserInteract.Ask("Are you sure you want to replace all occurence of the search pattern in the working directory that match all the filters?", "Replace all") != DialogResult.Yes))
         {
            return;
         }

         DateTime start = DateTime.Now;

         List<FileDetails> files = Context.ApplyFileFilters();

         workingDirectoryTotalFiles_L.Text = Context.ToString();
         filteredFiles_L.Text = $"Filtered files : {files.Count}.";

         files = Context.ApplyContentFilters(files, sender == replaceAll_B, replaceBy_TB.Text);

         if (!searchPattern_TB.Text.IsNullOrEmpty())
         {
            searchResult_L.Text = $"Search result : {files.Sum(x => x.MatchesLines.Count)}.";
         }

         TreeNode root = _populateResult(files);

         TimeSpan duration = DateTime.Now - start;

         if (searchResult_TV.Nodes.Count != 0)
         {
            searchResult_TV.Nodes[0].Text = searchResult_TV.Nodes[0].Text.Replace("#", $"{duration.TotalSeconds}");
            root.Text = root.Text.Replace("#", $"{duration.TotalSeconds}");
         }
      }

      private TreeNode _populateResult(List<FileDetails> files)
      {
         int hits = searchPattern_TB.Text.IsNullOrEmpty() ? files.Count : files.Sum(x => x.MatchesLines.Count);
         string text = $"{hits} {(hits <= 1 ? "hit" : "hits")} in #s";

         TreeNode root = searchResult_TV.Nodes.Insert(0, $"{Context.FilterContainer} : {text}");
         root.SelectedImageKey = root.ImageKey = nameof(Resources.Icon);

         root = root.Nodes.Add($"{workingDirectory_TB.Text} ({text})");
         root.Name = workingDirectory_TB.Text;
         root.SelectedImageKey = root.ImageKey = nameof(Resources.FolderIcon);

         foreach (FileDetails file in files.OrderBy(x => x.FilePath))
         {
            hits = file.MatchesLines.Count;
            text = $"{file.FilePath.Replace(workingDirectory_TB.Text, "")}".Trim('\\');

            if (!searchPattern_TB.Text.IsNullOrEmpty())
            {
               text += $" ({hits} {(hits <= 1 ? "hit" : "hits")})";
            }

            TreeNode fileNode = root.Nodes.Add(text);
            fileNode.Name = file.FilePath;
            fileNode.SelectedImageKey = fileNode.ImageKey = nameof(Resources.FileIcon);

            foreach ((long, int) match in file.MatchesLines.OrderBy(x => x.Item2).OrderBy(x => x.Item1))
            {
               text = $"({match.Item1 + 1},{match.Item2 + 1}) : {FileDetails.GetOverview(file.FileLines?[match.Item1] ?? string.Empty, match.Item2, maxSize: 100, margin: 5)}";

               TreeNode resultNode = fileNode.Nodes.Add(text);
               resultNode.Name = $"-n{match.Item1 + 1} -c{match.Item2 + 1}";
               resultNode.SelectedImageKey = resultNode.ImageKey = nameof(Resources.HitIcon);
            }
         }

         searchResult_TV.CollapseAll();

         if (searchResult_TV.Nodes.Count != 0)
         {
            searchResult_TV.Nodes[0].Expand();
            root.Expand();
         }

         return root;
      }

      private void _showExtentions_B_Click(object? sender, EventArgs e)
      {
         string[] extentions = Context.Files
             .Select(x => Path.GetExtension(x.FilePath).Trim().TrimStart('.').ToLower())
             .Distinct()
             .OrderBy(x => x)
             .ToArray();

         if (sender == showExtentionsInclusion_B)
         {
            includeFileExtension_TB.Text = (includeFileExtension_TB.Text.Trim('|') + "|" + AddExtensionsControl.ShowDialog(extentions)).Trim('|');
         }
         else if (sender == showExtentionsExclusion_B)
         {
            excludeFileExtension_TB.Text = (excludeFileExtension_TB.Text.Trim('|') + "|" + AddExtensionsControl.ShowDialog(extentions)).Trim('|');
         }
      }

      private void _searchFilter_Changed(object? sender, EventArgs e)
      {
         if (_locker.IsLocked)
         {
            return;
         }

         Context.FilterContainer.ContentFilter.SearchPattern = searchPattern_TB.Text;
         Context.FilterContainer.ContentFilter.Mode = regex_RB.Checked ? ContentFilter.SearchMode.Regex
             : extended_RB.Checked ? ContentFilter.SearchMode.Extended
             : ContentFilter.SearchMode.PlainText;
         Context.FilterContainer.ContentFilter.IgnoreCase = ignoreCase_CKB.Checked;
         Context.FilterContainer.ContentFilter.MatchWord = matchWord_CKB.Checked;
      }

      private void _filter_Changed(object? sender, EventArgs e)
      {
         if (_locker.IsLocked)
         {
            return;
         }

         if (sender is not TextBox s)
         {
            return;
         }

         if (s == includeFileDirectory_TB)
         {
            Context.FilterContainer.IncludeFileDirectoryFilter.Criteria = s.Text;
         }
         else if (s == includeFileName_TB)
         {
            Context.FilterContainer.IncludeFileNameFilter.Criteria = s.Text;
         }
         else if (s == includeFileExtension_TB)
         {
            Context.FilterContainer.IncludeFileExtentionFilter.Criteria = s.Text;
         }
         else if (s == excludeFileDirectory_TB)
         {
            Context.FilterContainer.ExcludeFileDirectoryFilter.Criteria = s.Text;
         }
         else if (s == excludeFileName_TB)
         {
            Context.FilterContainer.ExcludeFileNameFilter.Criteria = s.Text;
         }
         else if (s == excludeFileExtension_TB)
         {
            Context.FilterContainer.ExcludeFileExtentionFilter.Criteria = s.Text;
         }
      }

      private void _maxFileSize_NUD_ValueChanged(object? sender, EventArgs e)
      {
         if (_locker.IsLocked)
         {
            return;
         }

         Context.MaximumFileSize = (long)maxFileSize_NUD.Value;
         _updateContextGUI();
      }

      private void _workingDirectory_TB_TextChanged(object? sender, EventArgs e)
      {
         if (_locker.IsLocked)
         {
            return;
         }

         try
         {
            Context.WorkingDirectory = workingDirectory_TB.Text;
            _updateContextGUI();
         }
         catch (YException ex)
         {
            ex.Handle();
            _ = YUserInteract.Alert("Invalid working directory");
         }
      }

      private void _browse_B_Click(object? sender, EventArgs e)
      {
         FolderBrowserDialog browser = new()
         {
            Description = "Select a working directory",
            UseDescriptionForTitle = true,
         };

         if (browser.ShowDialog() != DialogResult.OK)
         {
            return;
         }

         workingDirectory_TB.Text = browser.SelectedPath;
      }

      private void _openToolStripMenuItem_Click(object sender, EventArgs e)
      {
         OpenFileDialog openFileDialog = new()
         {
            Title = "Open FindR context",
            Filter = "FindR Context|*.frc|Any filetype|*",
         };

         if (openFileDialog.ShowDialog() != DialogResult.OK)
         {
            return;
         }

         _open(openFileDialog.FileName);
      }

      private void _open(string contextFile)
      {
         try
         {
            Context = File.ReadAllText(contextFile).DeserializeObject<Context>();
         }
         catch (Exception ex)
         {
            _ = YUserInteract.Alert(ex.Message);
         }
      }

      private void _saveToolStripMenuItem_Click(object sender, EventArgs e)
      {
         SaveFileDialog saveFileDialog = new()
         {
            Title = "Save FindR context",
            Filter = "FindR Context|*.frc|Any filetype|*",
            FileName = $"{Path.GetFileName(Context.WorkingDirectory)}_Context.frc",
         };

         if (saveFileDialog.ShowDialog() != DialogResult.OK)
         {
            return;
         }

         _save(saveFileDialog.FileName);
      }

      private void _save(string contextFile)
      {
         try
         {
            File.WriteAllText(contextFile, Context.SerializeObject(indent: true));
         }
         catch (Exception ex)
         {
            _ = YUserInteract.Alert(ex.Message);
         }
      }
   }
}
