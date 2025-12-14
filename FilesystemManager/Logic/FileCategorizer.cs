// Logic/FileCategorizer.cs
using FilesystemScanner.Data;

namespace FilesystemScanner.Logic
{
    /// <summary>
    /// Concrete implementation of file categorization logic.
    /// </summary>
    public class FileCategorizer : IFileCategorizer
    {
        private readonly Dictionary<string, FileCategory> _categoryMap = new(StringComparer.OrdinalIgnoreCase)
        {
            // Images
            { ".png", FileCategory.Image }, { ".jpg", FileCategory.Image }, { ".jpeg", FileCategory.Image },
            { ".gif", FileCategory.Image }, { ".svg", FileCategory.Image }, 

            // Videos
            { ".mp4", FileCategory.Video }, { ".mov", FileCategory.Video }, { ".avi", FileCategory.Video },
            { ".mkv", FileCategory.Video }, 

            // Audio
            { ".mp3", FileCategory.Audio }, { ".wav", FileCategory.Audio }, { ".flac", FileCategory.Audio },
            
            // Documents
            { ".pdf", FileCategory.Document }, { ".docx", FileCategory.Document }, { ".doc", FileCategory.Document },
            { ".xlsx", FileCategory.Document }, { ".txt", FileCategory.Document }, 

            // Archives
            { ".zip", FileCategory.Archive }, { ".rar", FileCategory.Archive }, { ".7z", FileCategory.Archive },
            
            // Code
            { ".cs", FileCategory.Code }, { ".js", FileCategory.Code }, { ".html", FileCategory.Code },
            { ".css", FileCategory.Code }, { ".json", FileCategory.Code }, { ".py", FileCategory.Code }
        };

        public FileCategory Categorize(string extension)
        {
            string key = extension.ToLowerInvariant();

            if (_categoryMap.TryGetValue(key, out FileCategory category))
            {
                return category;
            }

            return FileCategory.Other;
        }
    }
}