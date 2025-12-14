// Logic/IFileCategorizer.cs
using FilesystemScanner.Data;

namespace FilesystemScanner.Logic
{
    /// <summary>
    /// Interface for mapping file extensions to defined categories.
    /// </summary>
    public interface IFileCategorizer
    {
        FileCategory Categorize(string extension);
    }
}