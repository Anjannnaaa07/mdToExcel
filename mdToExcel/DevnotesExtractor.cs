using System.Text.RegularExpressions;

namespace mdToExcel
{
    public static class DevnotesExtractor
    {
        private static readonly Regex _devnotesStartRegex = new Regex(Constants.DevnotesPattern, RegexOptions.IgnoreCase);

        public static string Extract(string content)
        {
            Match match = _devnotesStartRegex.Match(content);
            if (!match.Success)
            {
                return string.Empty;
            }

            int startIndex = match.Index + match.Length;
            int endIndex = content.IndexOf("\n-", startIndex);

            if (endIndex == -1)
            {
                endIndex = content.Length;
            }

            string devnotes = content.Substring(startIndex, endIndex - startIndex).Trim();
            return devnotes;
        }
    }
}
