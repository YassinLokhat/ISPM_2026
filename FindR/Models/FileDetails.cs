using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Upsilon.Common.Library;

namespace Upsilon.Apps.Tools.FindR.Models
{
   public class FileDetails
   {
      public string FilePath { get; private set; } = string.Empty;
      public long FileSize { get; private set; } = 0;
      public string FileHash { get; private set; } = string.Empty;

      public string? FileContent { get; private set; }
      public string[]? FileLines { get; private set; }

      public List<(long, int)> MatchesLines { get; private set; } = new();

      public FileDetails(string filePath)
      {
         FilePath = filePath;
      }

      public void Reload()
      {
         long fileSize = GetFileSize(FilePath);
         string fileHash = GetFileHash(FilePath);

         if (FileLines == null
             || FileContent == null
             || FileSize != fileSize
             || FileHash != fileHash)
         {
            try
            {
               FileLines = File.ReadAllLines(FilePath);
               FileContent = string.Join(Environment.NewLine, FileLines);

               FileSize = fileSize;
               FileHash = fileHash;
            }
            catch { }
         }
      }

      public static long GetFileSize(string filePath)
      {
         return !File.Exists(filePath) ? throw new YException($"'{filePath}' does not exists") : new FileInfo(filePath).Length;
      }

      public static string GetFileHash(string filePath)
      {
         if (!File.Exists(filePath))
         {
            throw new YException($"'{filePath}' does not exists");
         }

         using BufferedStream stream = new(File.OpenRead(filePath), 1200000);
         SHA256 sha = SHA256.Create();
         byte[] checksum = sha.ComputeHash(stream);

         return BitConverter.ToString(checksum).Replace("-", string.Empty);
      }

      public static string GetOverview(string content, int startIndex, int maxSize, int margin)
      {
         if (content.Length < maxSize)
         {
            return Regex.Escape(content);
         }

         if (startIndex < margin)
         {
            startIndex = 0;
         }
         else
         {
            startIndex -= margin;
         }

         content = content[startIndex..];

         return content.Length < maxSize ? Regex.Escape(content) : Regex.Escape(content[..maxSize]);
      }

      public static bool CanOpen(string filePath, bool logErrors)
      {
         try
         {
            using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
            {
               stream.Close();
            }

            return true;
         }
         catch (Exception ex)
         {
            if (logErrors)
            {
               Context.Log(ex.Message);
            }

            return false;
         }
      }
   }
}
