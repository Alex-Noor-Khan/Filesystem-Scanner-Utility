// Program.cs
using FilesystemScanner.Data;
using FilesystemScanner.Logic;
using FilesystemScanner.Reporting;
using System.Reflection;

namespace FilesystemScanner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("⚡ Filesystem Scanner Utility (C#)");
            Console.WriteLine($"Version: {Assembly.GetExecutingAssembly().GetName().Version}");
            Console.WriteLine("---------------------------------------------");

            // 1. Get validated user input (Requirement 1)
            string rootPath = GetRootPathFromUser();

            // 2. Initialize Logic (Dependency Injection: Categorizer passed to Scanner)
            IFileCategorizer categorizer = new FileCategorizer();
            Scanner scanner = new Scanner(categorizer);

            // 3. Execute Scan
            Console.WriteLine($"\nStarting scan of: {rootPath}...");
            ScanResult result = scanner.ExecuteScan(rootPath);
            Console.WriteLine("Scan complete!");

            // 4. Reporting
            ReportGenerator generator = new ReportGenerator();

            // Console Output (Requirement 4)
            generator.PrintSummary(result);

            // File Outputs (JSON and Log - Requirement 5)
            generator.GenerateReports(result);
            Console.WriteLine("\n--- Report Generation ---");
            Console.WriteLine($"JSON Report saved to: {generator.JsonReportPath}");
            Console.WriteLine($"Log File saved to: {generator.LogFilePath}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Prompts the user for a valid folder path at runtime.
        /// </summary>
        private static string GetRootPathFromUser()
        {
            string? path;
            bool isValid = false;

            do
            {
                Console.Write("\nEnter the root folder path to scan: ");
                path = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(path))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Error: Path cannot be empty.");
                    Console.ResetColor();
                }
                else if (!System.IO.Directory.Exists(path))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: The directory '{path}' does not exist. Please try again.");
                    Console.ResetColor();
                }
                else
                {
                    isValid = true;
                }
            } while (!isValid);

            return path!;
        }
    }
}