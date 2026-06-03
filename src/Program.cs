public class Program
{
    public static void Main(string[] args)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew(); // start timer

        // First arg is the directory to scan; defaults to current directory
        string path = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
        // Second arg is where to write JSON output; defaults to current directory
        string jsonOutputPath = args.Length > 1 ? args[1] : Directory.GetCurrentDirectory();

        // Abort if the scan target doesn't exist
        if (!FileSystemServices.CheckIfDirectoryExists(path))
        {
            return;
        }
        // Create the output directory if it doesn't exist yet
        if (!FileSystemServices.CheckIfDirectoryExists(jsonOutputPath))
        {
            FileSystemServices.CreateDirectoryIfNotExists(jsonOutputPath);
        }

        FileSystemServices.ListAndExportDirectoryContents(path, jsonOutputPath);

        stopwatch.Stop(); // stop timer
        Console.WriteLine($"\nExecution Time: {stopwatch.Elapsed.TotalSeconds} seconds");
    }

   
}
