// Data/ScannedFile.cs
using System.IO;
using System.Text.Json.Serialization;
using FilesystemScanner.Data;
using FilesystemScanner.Logic;

namespace FilesystemScanner.Data
{
    /// <summary>
    /// Represents all collected data for a single scanned file.
    /// </summary>
    public class ScannedFile
    {
        public string Name { get; set; } = string.Empty;

        public string FullPath { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        [JsonIgnore]
        public DateTime LastModifiedTime { get; set; }

        public string LastModifiedIso { get; set; } = string.Empty;

        public string Extension { get; set; } = string.Empty;

        public bool IsHidden { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public FileCategory Category { get; set; }

        /// <summary>
        /// Converts raw FileInfo data into a structured ScannedFile object.
        /// </summary>
        public static ScannedFile FromFileInfo(FileInfo info, IFileCategorizer categorizer)
        {
            return new ScannedFile
            {
                Name = info.Name,
                FullPath = info.FullName,
                SizeBytes = info.Length,
                LastModifiedTime = info.LastWriteTimeUtc,
                LastModifiedIso = info.LastWriteTimeUtc.ToString("o"),
                Extension = info.Extension.ToLowerInvariant(),
                IsHidden = info.Attributes.HasFlag(FileAttributes.Hidden),
                Category = categorizer.Categorize(info.Extension.ToLowerInvariant())
            };
        }
    }
}