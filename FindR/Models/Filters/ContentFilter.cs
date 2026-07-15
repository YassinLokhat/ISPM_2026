using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Upsilon.Common.Forms;
using Upsilon.Common.Library;

namespace Upsilon.Apps.Tools.FindR.Models.Filters
{
   public class ContentFilter
   {
      public enum SearchMode
      {
         PlainText,
         Extended,
         Regex,
      }

      public string SearchPattern { get; set; } = string.Empty;
      public SearchMode Mode { get; set; } = SearchMode.PlainText;
      public bool MatchWord { get; set; }
      public bool IgnoreCase { get; set; }

      public IEnumerable<FileDetails> ApplyTo(IEnumerable<FileDetails> files, bool replace, string replaceBy)
      {
         if (SearchPattern.IsNullOrEmpty())
         {
            return files;
         }

         string searchPattern = SearchPattern;

         if (Mode == SearchMode.PlainText)
         {
            searchPattern = Regex.Escape(searchPattern);
         }
         else if (Mode == SearchMode.Extended)
         {
            searchPattern = Regex.Escape(searchPattern)
                .Replace(@"\\a", @"\a")
                .Replace(@"\\b", @"\b")
                .Replace(@"\\f", @"\f")
                .Replace(@"\\n", @"\n")
                .Replace(@"\\r", @"\r")
                .Replace(@"\\t", @"\t")
                .Replace(@"\\v", @"\v")
                .Replace(@"\\'", @"\'")
                .Replace(@"\\\", @"\\")
                .Replace("\\\\\"", "\\\"");
         }

         searchPattern = MatchWord ? $"\\b{searchPattern}\\b" : searchPattern;

         List<FileDetails> filteredFiles = new();

         _ = Parallel.ForEach(files, file =>
         {
            if (MatchedBy(file, searchPattern, replace, replaceBy))
            {
               lock (filteredFiles)
               {
                  filteredFiles.Add(file);
                  return;
               }
            }
         });

         return filteredFiles;
      }

      public bool MatchedBy(FileDetails file, string searchPattern, bool replace, string replaceBy)
      {
         file.Reload();

         if (file.FileLines == null)
         {
            _ = YUserInteract.Alert($"'{file.FilePath}' cannot be loaded.");
            return false;
         }

         file.MatchesLines.Clear();

         _ = Parallel.ForEach(file.FileLines, (line, _, lineNumber) =>
         {
            Match[] matches = Regex.Matches(line, searchPattern, IgnoreCase ? RegexOptions.IgnoreCase : RegexOptions.None).ToArray();

            foreach (Match match in matches)
            {
               lock (file.MatchesLines) file.MatchesLines.Add((lineNumber, match.Index));
            }
         });

         if (replace
             && file.FileContent != null
             && file.MatchesLines.Any())

         {
            File.WriteAllText(file.FilePath, Regex.Replace(file.FileContent, searchPattern, replaceBy, IgnoreCase ? RegexOptions.IgnoreCase : RegexOptions.None), System.Text.Encoding.UTF8);
            file.Reload();
         }

         return file.MatchesLines.Any();
      }

      public override string ToString()
      {
         return SearchPattern.IsNullOrEmpty() ? string.Empty : $"{GetType().Name}(SearchPattern = '{SearchPattern}', Mode = {Mode}{(MatchWord ? ", MatchWord" : "")}{(IgnoreCase ? ", IgnoreCase" : "")}), ".Trim();
      }
   }
}
