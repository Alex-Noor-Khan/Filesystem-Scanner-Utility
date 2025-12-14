// Reporting/ReportGenerator.cs
using System.Text.Json;
using FilesystemScanner.Data;
using System.Reflection; // For getting assembly information

namespace FilesystemScanner.Reporting
{
    /// <summary>
    /// Handles console output and generation of JSON/Log files.
    /// </summary>
    public class ReportGenerator
    {
        public string JsonReportPath { get; private set; } = string.Empty;
        public string LogFilePath { get; private set; } = string.Empty;

        // --- Helper for formatting byte sizes (MB/GB) ---
        private static string FormatBytes(long bytes)
        {
            string[] Suffix = { "B", "KB", "MB", "GB", "TB" };
            double dblSByte = bytes;
            int i;
            for (i = 0; i < Suffix.Length && bytes >= 1024; i++, bytes /= 1024)
            {
                dblSByte = bytes / 1024.0;
            }

            return $"{dblSByte:0.##} {Suffix[i]}";
        }

        // --- Helper for printing list to console ---
        private static void PrintFileList(IEnumerable<ScannedFile> files, Func<ScannedFile, string> valueSelector)
        {
            if (!files.Any())
            {
                Console.WriteLine("    (None found)");
                return;
            }

            foreach (var f in files)
            {
                Console.WriteLine($"    {valueSelector(f),-10} - {f.Name} ({f.FullPath})");
            }
        }


        // --- 1. Console Output (Requirement 4) ---
        public void PrintSummary(ScanResult result)
        {
            Console.WriteLine("\n=============================================");
            Console.WriteLine("           ⚡ FILE SYSTEM SCAN SUMMARY");
            Console.WriteLine("=============================================");

            // --- File Statistics ---
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[FILE STATISTICS]");
            Console.ResetColor();
            Console.WriteLine($"Total Files Scanned: {result.TotalFiles:N0}");
            Console.WriteLine($"Total Combined Size: {FormatBytes(result.TotalSizeBytes)}");
            Console.WriteLine($"Total Errors Logged: {result.Errors.Count:N0}");

            // Additional Counts (Hidden and No Extension)
            int hiddenCount = result.ScannedFiles.Count(f => f.IsHidden);
            int noExtensionCount = result.ScannedFiles.Count(f => string.IsNullOrEmpty(f.Extension));
            Console.WriteLine($"Hidden Files Count:  {hiddenCount:N0}");
            Console.WriteLine($"Files with No Extension: {noExtensionCount:N0}");

            // --- Category Totals ---
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[CATEGORY BREAKDOWN]");
            Console.ResetColor();

            var sortedCategories = result.CategoryCounts.OrderByDescending(kv => kv.Value);
            foreach (var kvp in sortedCategories)
            {
                // Ensures proper pluralization and formatting
                Console.WriteLine($"  - {kvp.Key,-10}: {kvp.Value:N0} files");
            }

            // --- Special Lists (Top 10) ---
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[TOP 10 LISTS]");
            Console.ResetColor();

            // Largest Files
            Console.WriteLine("\n--- Largest Files (Top 10) ---");
            var largestFiles = result.ScannedFiles.OrderByDescending(f => f.SizeBytes).Take(10);
            PrintFileList(largestFiles, f => FormatBytes(f.SizeBytes));

            // Newest Files (Ordering descending based on LastModifiedTime)
            Console.WriteLine("\n--- Newest Modification Date (Top 10) ---");
            var newestFiles = result.ScannedFiles.OrderByDescending(f => f.LastModifiedTime).Take(10);
            PrintFileList(newestFiles, f => f.LastModifiedTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));

            // Oldest Files (Ordering ascending based on LastModifiedTime)
            Console.WriteLine("\n--- Oldest Modification Date (Top 10) ---");
            var oldestFiles = result.ScannedFiles.OrderBy(f => f.LastModifiedTime).Take(10);
            PrintFileList(oldestFiles, f => f.LastModifiedTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
        }

        // --- 2. File Output (JSON & Log - Requirement 5) ---
        public void GenerateReports(ScanResult result)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

            // A. JSON Report (Full data + summary)
            JsonReportPath = $"report_{timestamp}.json";

            // Create the structured anonymous type for the report
            var jsonReportData = new
            {
                Summary = new
                {
                    result.RootPath,
                    ScanTime = result.ScanTimestampIso,
                    result.TotalFiles,
                    TotalSize = FormatBytes(result.TotalSizeBytes),
                    CategoryCounts = result.CategoryCounts,
                    TotalErrors = result.Errors.Count
                },
                Files = result.ScannedFiles
            };

            SaveJsonFile(JsonReportPath, jsonReportData);

            // B. Log File (Errors only)
            LogFilePath = $"scan_log_{timestamp}.json";
            SaveJsonFile(LogFilePath, result.Errors);
        }

        private void SaveJsonFile<T>(string filePath, T data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            try
            {
                string jsonString = JsonSerializer.Serialize(data, options);
                File.WriteAllText(filePath, jsonString);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"CRITICAL ERROR: Could not save report file '{filePath}'. Error: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
