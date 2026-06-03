using System.Text.Json;

public static class FileSystemServices
{
    // Orchestrates the full pipeline: collects entries, prints to console, and exports to JSON
    public static void ListAndExportDirectoryContents(string path, string jsonOutputPath)
    {
        var directoryContents = new List<DirectoryContent>();        

        foreach (var directory in Directory.GetDirectories(path))
        {
            directoryContents.Add(GetDirectoryContent(directory));            
        }

        foreach (var file in Directory.GetFiles(path))
        {                
            directoryContents.Add(GetFileContent(file));
        }

        DirectorySummary directorySummary = GetDirectorySummary(directoryContents);

        ConsolePrinter(directoryContents, directorySummary);
        JsonWriter(directoryContents, jsonOutputPath + "/directory_contents.json");
        JsonWriter(directorySummary, jsonOutputPath + "/directory_summary.json");
        
    }

    // Returns true if the directory exists; prints an error and returns false otherwise
    public static bool CheckIfDirectoryExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Console.WriteLine($"The directory '{path}' does not exist.");
                return false;
            }
            return true;
        }

    // Reads metadata for a directory; returns a fallback entry with Type "(error)" if access fails
    public static DirectoryContent GetDirectoryContent(string path)
    {
        try {
            var dirInfo = new DirectoryInfo(path);
            return new DirectoryContent
            {
                Name = dirInfo.Name,
                Type = "Directory",
                Size = 0,
                CreationTime = dirInfo.CreationTime,
                LastWriteTime = dirInfo.LastWriteTime
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error accessing directory '{path}': {ex.Message}");
            return new DirectoryContent
            {
                Name = Path.GetFileName(path),
                Type = "(error)",
                Size = 0,
                CreationTime = DateTime.MinValue,
                LastWriteTime = DateTime.MinValue
            };
        }
    
    }

    // Reads metadata for a file; returns a fallback entry with Type "(error)" if access fails
    public static DirectoryContent GetFileContent(string path)
    {
        try {
            var fileInfo = new FileInfo(path);
            return new DirectoryContent
            {
                Name = fileInfo.Name,
                Type = string.IsNullOrEmpty(fileInfo.Extension) ? "(none)" : fileInfo.Extension,
                Size = fileInfo.Length,
                CreationTime = fileInfo.CreationTime,
                LastWriteTime = fileInfo.LastWriteTime
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error accessing file '{path}': {ex.Message}");
            return new DirectoryContent
            {
                Name = Path.GetFileName(path),
                Type = "(error)",
                Size = 0,
                CreationTime = DateTime.MinValue,
                LastWriteTime = DateTime.MinValue
            };
        }
    }

    // Computes totals (directory count, file count, total size) from the collected entries
    public static DirectorySummary GetDirectorySummary(List<DirectoryContent> contents)
    {
        return new DirectorySummary
        {
            DirectoryTotal = contents.Count(e => e.Type == "Directory"),
            FileTotal = contents.Count(e => e.Type != "Directory"),
            TotalSize = contents.Where(e => e.Type != "Directory").Sum(e => e.Size),
        };
    }

    

    // Creates a directory at the given path if it doesn't already exist
    public static void CreateDirectoryIfNotExists(string path)
    {
        try {
            Directory.CreateDirectory(path);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating directory '{path}': {ex.Message}");
        }
    }

    // Serializes any object to a formatted JSON file at the given path
    public static void JsonWriter(object contents, string jsonOutputPath)
        {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(jsonOutputPath) ?? string.Empty);
                string jsonOutput = JsonSerializer.Serialize(contents, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(jsonOutputPath, jsonOutput);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating directory for output file: {ex.Message}");
                return;
            }
        }

    // Prints the directory listing as an aligned table; optionally prints a summary row at the bottom
    public static void ConsolePrinter(List<DirectoryContent> contents, DirectorySummary? summary = null)
    {
        if (contents == null || contents.Count == 0)
        {
            Console.WriteLine("No files or directories found.");
            return;
        } 

        int colWidth = Math.Max(contents.Max(e => e.Name?.Length ?? 0) + 2, "File/Directory Name".Length);
        
        Console.WriteLine($"{"File/Directory Name".PadRight(colWidth)} | {"Type".PadRight(10)} | {"Size".PadRight(10 + 6)} | {"Creation Time".PadRight(21)} | {"Last Write Time".PadRight(21)}");

        foreach (var entry in contents)
        {
            Console.WriteLine($"{entry.Name?.PadRight(colWidth)} | {entry.Type?.PadRight(10)} | {(entry.Type == "Directory" ? "N/A".PadLeft(16) : $"{entry.Size,10} bytes")} | {entry.CreationTime} | {entry.LastWriteTime}");
        }

        Console.WriteLine("-".PadRight(colWidth + 10 + 10 + 21 + 21 + 12, '-'));
        if (summary != null)
        {
            Console.WriteLine($"Directories: {summary.DirectoryTotal} | Files: {summary.FileTotal} | Total Items: {summary.TotalItems} | Total Size: {summary.TotalSize} bytes");
        }
    }
        
}