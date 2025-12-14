// Reporting/ScanResult.cs
using System.Text.Json.Serialization;
using FilesystemScanner.Data;

namespace FilesystemScanner.Reporting
{
    /// <summary>
    /// Consolidated object holding all scan data and statistics.
    /// </summary>
    public class ScanResult
    {
        public string RootPath { get; set; } = string.Empty;

        [JsonIgnore]
        public DateTimeOffset ScanTimestamp { get; set; }

        public string ScanTimestampIso => ScanTimestamp.ToString("o");

        // Summary Statistics (calculated after the scan)
        public int TotalFiles { get; set; }
        public long TotalSizeBytes { get; set; }

        public Dictionary<FileCategory, int> CategoryCounts { get; set; } = new();

        // Data Lists (populated during the scan)
        public List<ScannedFile> ScannedFiles { get; set; } = new();
        public List<ScanError> Errors { get; set; } = new();
    }
}
