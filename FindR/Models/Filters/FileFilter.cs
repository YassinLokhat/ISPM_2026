using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Upsilon.Common.Library;

namespace Upsilon.Apps.Tools.FindR.Models.Filters
{
   public interface IFileFilter
   {
      [JsonIgnore]
      IFileFilter? NextFilter { get; set; }

      string Criteria { get; set; }

      IEnumerable<FileDetails> ApplyTo(IEnumerable<FileDetails> files);
      bool MatchedBy(FileDetails file);
   }

   public abstract class FileFilter : IFileFilter
   {
      [JsonIgnore]
      public IFileFilter? NextFilter { get; set; }
      public string Criteria { get; set; } = string.Empty;

      public virtual IEnumerable<FileDetails> ApplyTo(IEnumerable<FileDetails> files)
      {
         if (Criteria.IsNullOrEmpty())
         {
            return NextFilter?.ApplyTo(files) ?? files;
         }

         List<FileDetails> filteredFiles = new();

         _ = Parallel.ForEach(files, file =>
         {
            if (MatchedBy(file))
            {
               lock (filteredFiles)
               {
                  filteredFiles.Add(file);
                  return;
               }
            }
         });

         return NextFilter?.ApplyTo(filteredFiles) ?? filteredFiles;
      }

      public abstract bool MatchedBy(FileDetails file);

      public override string ToString()
      {
         return Criteria.IsNullOrEmpty() ? string.Empty : $"{GetType().Name}('{Criteria}'), ";
      }
   }

   public class IncludeFileDirectoryFilter : FileFilter
   {
      public override bool MatchedBy(FileDetails file)
      {
         if (Criteria.IsNullOrEmpty())
         {
            return true;
         }

         string searchArea = Path.GetDirectoryName(file.FilePath) ?? string.Empty;

         return Criteria.ToLower().SplitNotNull('|').Any(x => searchArea.ToLower().Contains(x));
      }
   }

   public class IncludeFileNameFilter : FileFilter
   {
      public override bool MatchedBy(FileDetails file)
      {
         return Criteria.IsNullOrEmpty() || Criteria.ToLower().SplitNotNull('|').Any(x => Path.GetFileName(file.FilePath).ToLower().Contains(x));
      }
   }

   public class IncludeFileExtentionFilter : FileFilter
   {
      public override bool MatchedBy(FileDetails file)
      {
         return Criteria.IsNullOrEmpty() || Criteria.ToLower().SplitNotNull('|').Any(x => Path.GetExtension(file.FilePath).ToLower() == $".{x.Trim().TrimStart('.')}");
      }
   }

   public class ExcludeFileDirectoryFilter : FileFilter
   {
      public override bool MatchedBy(FileDetails file)
      {
         if (Criteria.IsNullOrEmpty())
         {
            return true;
         }

         string searchArea = Path.GetDirectoryName(file.FilePath) ?? string.Empty;

         return Criteria.ToLower().SplitNotNull('|').All(x => !searchArea.ToLower().Contains(x));
      }
   }

   public class ExcludeFileNameFilter : FileFilter
   {
      public override bool MatchedBy(FileDetails file)
      {
         return Criteria.IsNullOrEmpty() || Criteria.ToLower().SplitNotNull('|').All(x => !Path.GetFileName(file.FilePath).ToLower().Contains(x));
      }
   }

   public class ExcludeFileExtentionFilter : FileFilter
   {
      public override bool MatchedBy(FileDetails file)
      {
         return Criteria.IsNullOrEmpty() || Criteria.ToLower().SplitNotNull('|').All(x => Path.GetExtension(file.FilePath).ToLower() != $".{x.Trim().TrimStart('.')}");
      }
   }
}
