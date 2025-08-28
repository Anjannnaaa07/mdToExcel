using System;
using System.IO;
using System.Text.RegularExpressions;
using ClosedXML.Excel;

namespace mdToExcel
{
    public class DevnotesProcessor
    {
        private readonly string _baseFolder;
        private readonly Regex _dropRegex = new Regex(Constants.DropPattern, RegexOptions.IgnoreCase);

        public DevnotesProcessor(string baseFolder)
        {
            _baseFolder = baseFolder;
        }

        public void ProcessDevnotes()
        {
            foreach (string path in Directory.GetFileSystemEntries(_baseFolder))
            {
                string name = Path.GetFileName(path);
                Match match = _dropRegex.Match(name);

                if (match.Success)
                {
                    string dropNumber = match.Groups[1].Value;
                    string outputFile = Path.Combine(_baseFolder, string.Format(Constants.OutputFileFormat, dropNumber));

                    if (File.Exists(outputFile))
                    {
                        Console.WriteLine(string.Format(Constants.LogWarnExists, dropNumber));
                        continue;
                    }

                    string folderPath = Directory.Exists(path) ? path : _baseFolder;

                    try
                    {
                        CreateExcelFile(folderPath, outputFile);
                        Console.WriteLine(string.Format(Constants.LogSuccess, outputFile));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(string.Format(Constants.LogError, dropNumber, ex.Message));
                    }
                }
                else
                {
                    Console.WriteLine(string.Format(Constants.LogDebugSkip, name));
                }
            }
        }

        private void CreateExcelFile(string folderPath, string outputFile)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(Constants.WorksheetName);
                worksheet.Cell(1, 1).Value = Constants.HeaderStoryNumber;
                worksheet.Cell(1, 2).Value = Constants.HeaderDevnotes;

                int row = 2;
                string[] files = Directory.GetFiles(folderPath, Constants.MarkdownExtension, SearchOption.AllDirectories);
                Console.WriteLine(string.Format(Constants.LogInfoMdCount, files.Length));

                foreach (string file in files)
                {
                    string content = File.ReadAllText(file);
                    string storyNumber = StoryNumberExtractor.Extract(Path.GetFileNameWithoutExtension(file));
                    string devnotes = DevnotesExtractor.Extract(content);

                    worksheet.Cell(row, 1).Value = storyNumber;
                    worksheet.Cell(row, 2).Value = devnotes;
                    row++;
                }

                workbook.SaveAs(outputFile);
            }
        }
    }
}
