using System.Text.Json.Serialization;
using Upsilon.Common.Library;

namespace Upsilon.Apps.Tools.FindR.Models.Filters
{
   public class FilterContainer
   {
      public IncludeFileDirectoryFilter IncludeFileDirectoryFilter { get; set; }
      public IncludeFileNameFilter IncludeFileNameFilter { get; set; }
      public IncludeFileExtentionFilter IncludeFileExtentionFilter { get; set; }
      public ExcludeFileDirectoryFilter ExcludeFileDirectoryFilter { get; set; }
      public ExcludeFileNameFilter ExcludeFileNameFilter { get; set; }
      public ExcludeFileExtentionFilter ExcludeFileExtentionFilter { get; set; }

      [JsonIgnore]
      public ContentFilter ContentFilter { get; private set; }

      public FilterContainer()
      {
         ExcludeFileExtentionFilter = new();
         ExcludeFileNameFilter = new() { NextFilter = ExcludeFileExtentionFilter, };
         ExcludeFileDirectoryFilter = new() { NextFilter = ExcludeFileNameFilter, };
         IncludeFileExtentionFilter = new() { NextFilter = ExcludeFileDirectoryFilter, };
         IncludeFileNameFilter = new() { NextFilter = IncludeFileExtentionFilter, };
         IncludeFileDirectoryFilter = new() { NextFilter = IncludeFileNameFilter, };

         ContentFilter = new();
      }

      public override string ToString()
      {
         string s = $"{ContentFilter}{IncludeFileDirectoryFilter}{IncludeFileNameFilter}{IncludeFileExtentionFilter}{ExcludeFileDirectoryFilter}{ExcludeFileNameFilter}{ExcludeFileExtentionFilter}".Trim().Trim(',');

         if (s.IsNullOrEmpty())
         {
            s = "No filter applied";
         }

         return s;
      }
   }
}
