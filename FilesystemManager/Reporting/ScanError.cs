// Reporting/ScanError.cs
using System.Text.Json.Serialization;

namespace FilesystemScanner.Reporting
{
    /// <summary>
    /// Data model for collecting and reporting errors during the scan.
    /// </summary>
    public class ScanError
    {
        public string Timestamp { get; set; } = DateTimeOffset.UtcNow.ToString("o");
        public string TargetPath { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public string ExceptionType { get; set; } = string.Empty;

        /// <summary>
        /// Factory method to easily create a new error record.
        /// </summary>
        public static ScanError Create(string targetPath, string message, string exceptionType)
        {
            return new ScanError
            {
                TargetPath = targetPath,
                ErrorMessage = message,
                ExceptionType = exceptionType
            };
        }
    }
}