// Logic/Scanner.cs
using System.IO;
using System.Security;
using FilesystemScanner.Data;
using FilesystemScanner.Reporting;

namespace FilesystemScanner.Logic
{
    /// <summary>
    /// Performs the recursive filesystem scan and handles error collection.
    /// </summary>
    public class Scanner
    {
        private readonly IFileCategorizer _categorizer;

        public Scanner(IFileCategorizer categorizer)
        {
            _categorizer = categorizer;
        }

        public ScanResult ExecuteScan(string rootPath)
        {
            ScanResult result = new ScanResult
            {
                RootPath = rootPath,
                ScanTimestamp = DateTimeOffset.UtcNow
            };

            ScanDirectory(rootPath, result);

            // --- Finalize statistics after recursion is complete ---
            result.TotalFiles = result.ScannedFiles.Count;
            result.TotalSizeBytes = result.ScannedFiles.Sum(f => f.SizeBytes);

            result.CategoryCounts = result.ScannedFiles
                .GroupBy(f => f.Category)
                .ToDictionary(g => g.Key, g => g.Count());

            // Ensure ALL categories are reported, even those with zero files.
            foreach (FileCategory category in Enum.GetValues(typeof(FileCategory)))
            {
                if (!result.CategoryCounts.ContainsKey(category))
                {
                    result.CategoryCounts[category] = 0;
                }
            }

            return result;
        }

        private void ScanDirectory(string path, ScanResult result)
        {
            DirectoryInfo directory = new DirectoryInfo(path);

            // --- 1. Process Files and Handle File Access Errors ---
            try
            {
                FileInfo[] files = directory.GetFiles("*", SearchOption.TopDirectoryOnly);

                foreach (FileInfo fileInfo in files)
                {
                    try
                    {
                        ScannedFile file = ScannedFile.FromFileInfo(fileInfo, _categorizer);
                        result.ScannedFiles.Add(file);
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FileNotFoundException)
                    {
                        result.Errors.Add(ScanError.Create(fileInfo.FullName, $"Error processing file: {ex.Message}", ex.GetType().Name));
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add(ScanError.Create(fileInfo.FullName, $"Unexpected error: {ex.Message}", ex.GetType().Name));
                    }
                }
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is DirectoryNotFoundException)
            {
                result.Errors.Add(ScanError.Create(path, $"Directory access error: {ex.Message}", ex.GetType().Name));
                return;
            }

            // --- 2. Process Subdirectories (Recursion) ---
            try
            {
                DirectoryInfo[] subDirectories = directory.GetDirectories("*", SearchOption.TopDirectoryOnly);
                foreach (DirectoryInfo subDir in subDirectories)
                {
                    ScanDirectory(subDir.FullName, result);
                }
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException)
            {
                result.Errors.Add(ScanError.Create(path, $"Error enumerating subdirectories: {ex.Message}", ex.GetType().Name));
            }
        }
    }
}