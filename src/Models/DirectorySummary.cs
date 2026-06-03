    public class DirectorySummary
    {
        public int DirectoryTotal { get; set; }
        public int FileTotal { get; set; }
        public int TotalItems => DirectoryTotal + FileTotal;
        public long TotalSize { get; set; }

    }