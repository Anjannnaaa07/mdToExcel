using System.Text.RegularExpressions;

namespace mdToExcel
{
    public static class StoryNumberExtractor
    {
        private static readonly Regex _storyNumberRegex = new Regex(Constants.StoryPattern, RegexOptions.IgnoreCase);

        public static string Extract(string fileName)
        {
            Match match = _storyNumberRegex.Match(fileName);
            return match.Success ? match.Groups[1].Value : string.Empty;
        }
    }
}
