# 📂 Filesystem Scanner Utility

## Project Overview

This is a C# console application designed to recursively scan a user-specified directory, collect file metadata (size, date, category), and generate structured reports for analysis and error logging.

The project structure adheres strictly to Object-Oriented Design (OOD) principles, including **Separation of Concerns (SoC)** and the **Dependency Inversion Principle (DIP)**.

---

## 🚀 Getting Started

### Prerequisites

* .NET SDK (Version 7.0 or higher)
* Visual Studio IDE (recommended for running) or Visual Studio Code with the C# extension.

### Execution

1.  **Open the Solution:** Open the `FilesystemScanner.sln` file in Visual Studio IDE.
2.  **Run:** Press **F5** or click the green **Start** button.
3.  **Input:** The console will prompt you to enter the root directory path to begin the scan.

### Output Artifacts

Upon completion, the application saves two JSON files to the project's output directory (`bin/Debug/...`):

1.  **`report_[timestamp].json`**: The main report containing the final summary statistics and the full list of all collected file records.
2.  **`scan_log_[timestamp].json`**: Contains only the list of errors encountered during the scan (e.g., `UnauthorizedAccessException`, `IOException`).

---

## 🛠️ Design and Structure

The project is divided into three key folders to isolate responsibilities:

### 1. `Logic`

Contains the core business rules and functional execution.

| File | Purpose | Key Concept |
| :--- | :--- | :--- |
| **`Scanner.cs`** | Core engine for **recursive directory traversal** and data collection. | **Recursion** and **Robust Error Handling** (via nested `try-catch/when` blocks). |
| **`IFileCategorizer.cs`** | Defines the contract for categorization. | **Interface/Abstraction** (enforces the Dependency Inversion Principle). |
| **`FileCategorizer.cs`** | Implements the categorization rules. | **High-Performance Lookup** (uses a `Dictionary` for O(1) extension mapping). |

### 2. `Data`

Defines the fundamental data structures used throughout the application.

| File | Purpose | Key Concept |
| :--- | :--- | :--- |
| **`FileCategory.cs`** | Defines the fixed list of file categories (`Image`, `Video`, `Document`, etc.). | **`enum`** (Ensures type safety and limits possible values). |
| **`ScannedFile.cs`** | The data model for a single file record. | **Static Factory Method** (`FromFileInfo`) to cleanly create the model from raw `System.IO.FileInfo`. |

### 3. `Reporting`

Handles data aggregation, formatting, and outputting results.

| File | Purpose | Key Concept |
| :--- | :--- | :--- |
| **`ScanResult.cs`** | The main aggregate object holding all collected data and final statistics. | **Master Data Container** (passed by reference throughout the scan). |
| **`ReportGenerator.cs`** | Handles console printing and file serialization. | **LINQ** (`OrderByDescending`, `Take(10)`) is used for generating the Top 10 lists efficiently. |
| **`ScanError.cs`** | Data model for logging errors. | **Timestamped Logging** (captures path and exception type). |

---

## 📐 Key Design Features

### Recursive Scanning and Error Handling

The `Scanner.cs` uses recursion via the `ScanDirectory` method. Critical error handling is implemented using specific `try-catch` blocks:

```csharp
// Scanner.cs - Critical Directory Error Handling
catch (Exception ex) when (ex is UnauthorizedAccessException || ex is DirectoryNotFoundException)
{
    // Logs the directory error and stops recursion on this branch.
    result.Errors.Add(ScanError.Create(path, $"Directory access error: {ex.Message}", ex.GetType().Name));
    return; // Stops recursion here.
}