namespace mdToExcel
{
    public static class Constants
    {
        // Base folder path
        public const string BaseFolder = @"C:\Devnotes"; //change path as needed

        // Regex Patterns
        public const string DropPattern = @"drop\s*(\d+)";
        public const string StoryPattern = @"story\s*-(\d+)";
        public const string DevnotesPattern = @"devnotes\s*:";

        // Worksheet & Headers
        public const string WorksheetName = "DevNotes";
        public const string HeaderStoryNumber = "StoryNumber";
        public const string HeaderDevnotes = "Devnotes";

        // File Extensions
        public const string MarkdownExtension = "*.md";

        // Output naming convention
        public const string OutputFileFormat = "devnotes_drop_{0}.xlsx";

        // Log messages
        public const string LogWarnExists = "[WARN] Excel for drop {0} already exists. Skipping...";
        public const string LogSuccess = "[SUCCESS] Excel file created at: {0}";
        public const string LogError = "[ERROR] Failed to create Excel file for drop {0}: {1}";
        public const string LogDebugSkip = "[DEBUG] Skipping non-drop entry: {0}";
        public const string LogInfoMdCount = "[INFO] Found {0} .md files.";
    }
}
