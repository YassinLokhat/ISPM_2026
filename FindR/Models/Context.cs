using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Upsilon.Apps.Tools.FindR.Models.Filters;

namespace Upsilon.Apps.Tools.FindR.Models
{
   public class Context
   {
      public string WorkingDirectory { get; set; } = string.Empty;
      public long MaximumFileSize { get; set; } = 2500;

      private FilterContainer _filterContainer = new();
      public FilterContainer FilterContainer
      {
         get => _filterContainer;
         set
         {
            _filterContainer = value;

            _filterContainer.IncludeFileDirectoryFilter.NextFilter = _filterContainer.IncludeFileNameFilter;
            _filterContainer.IncludeFileNameFilter.NextFilter = _filterContainer.IncludeFileExtentionFilter;
            _filterContainer.IncludeFileExtentionFilter.NextFilter = _filterContainer.ExcludeFileDirectoryFilter;
            _filterContainer.ExcludeFileDirectoryFilter.NextFilter = _filterContainer.ExcludeFileNameFilter;
            _filterContainer.ExcludeFileNameFilter.NextFilter = _filterContainer.ExcludeFileExtentionFilter;
         }
      }

      [JsonIgnore]
      public FileDetails[] Files { get; private set; } = Array.Empty<FileDetails>();

      private long _totalFileCount = 0;
      private long _unopenableFileCount = 0;
      private long _maxSizeExcededFileCount = 0;
      private long _validFileCount = 0;
      private double _processTime = 0;

      public List<FileDetails> ApplyFileFilters()
      {
         _unopenableFileCount = 0;
         _maxSizeExcededFileCount = 0;

         List<FileDetails> fileDetails = new();

         _fillWithValidFiles(logErrors: false, Files.Select(x => x.FilePath), fileDetails);

         Files = _getAllFiles(logErrors: false, fileDetails).OrderBy(x => x.FilePath).ToArray();

         return FilterContainer.IncludeFileDirectoryFilter.ApplyTo(Files).OrderBy(x => x.FilePath).ToList();
      }

      public List<FileDetails> ApplyContentFilters(List<FileDetails> files, bool replace, string replaceBy)
      {
         return FilterContainer.ContentFilter.ApplyTo(files, replace, replaceBy).OrderBy(x => x.FilePath).ToList();
      }

      public void Reload()
      {
         _unopenableFileCount = 0;
         _maxSizeExcededFileCount = 0;

         Files = _getAllFiles(logErrors: true, fileDetails: new());
      }

      private FileDetails[] _getAllFiles(bool logErrors, List<FileDetails> fileDetails)
      {
         _totalFileCount = fileDetails.Count;

         IEnumerable<string> files = Directory.GetFiles(WorkingDirectory, "*", SearchOption.AllDirectories)
             .Except(fileDetails.Select(x => x.FilePath));

         _totalFileCount += files.Count();

         DateTime start = DateTime.Now;

         _fillWithValidFiles(logErrors, files, fileDetails);

         _validFileCount = fileDetails.Count;

         TimeSpan end = DateTime.Now - start;
         _processTime = end.TotalSeconds;

         start = DateTime.Now;

         _logWriter?.Close();
         _logWriter = null;
         _logFile?.Close();
         _logFile = null;

         return fileDetails.ToArray();
      }

      private void _fillWithValidFiles(bool logErrors, IEnumerable<string> sourceFiles, List<FileDetails> fileDetails)
      {
         _ = Parallel.ForEach(sourceFiles, file =>
         {
            if (FileDetails.CanOpen(file, logErrors))
            {
               long fileSize = new FileInfo(file).Length;

               if (fileSize <= (MaximumFileSize * 1024))
               {
                  lock (fileDetails)
                  {
                     fileDetails.Add(new FileDetails(file));
                  }
               }
               else
               {
                  _maxSizeExcededFileCount++;
               }
            }
            else
            {
               _unopenableFileCount++;
            }
         });
      }

      public override string ToString()
      {
         if (!Directory.Exists(WorkingDirectory))
         {
            return string.Empty;
         }

         StringBuilder sb = new($"Total files count : {_totalFileCount}. ");

         if (_unopenableFileCount != 0)
         {
            _ = sb.Append($"Unopenable files count : {_unopenableFileCount}. ");
         }

         if (_maxSizeExcededFileCount != 0)
         {
            _ = sb.Append($"Maximum size exceded files count : {_maxSizeExcededFileCount}. ");
         }

         _ = sb.Append($"Valid files count : {_validFileCount}. Process time : {_processTime}s.");

         return sb.ToString();
      }

      private static FileStream? _logFile = null;
      private static StreamWriter? _logWriter = null;

      public static void Log(string message)
      {
         _logFile ??= new FileStream("error.log", FileMode.Append, FileAccess.Write);
         _logWriter ??= new StreamWriter(_logFile);

         _logWriter.WriteLine($"{DateTime.Now:yyyy/MM/dd HH:mm} - {message.Replace("\n", "\t")}");
      }
   }
}
