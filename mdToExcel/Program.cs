using System;
using mdToExcel;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            DevnotesProcessor processor = new DevnotesProcessor(Constants.BaseFolder);
            processor.ProcessDevnotes();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] An unexpected error occurred: {ex.Message}");
        }
    }
}
