using System.Text;
using System.Text.RegularExpressions;

namespace LuteBot.LiveInput
{
    /// <summary>
    /// Makes a key open the console in Mordhau, by adding it to the game's Input.ini
    /// </summary>
    public static class MordhauConsoleKey
    {
        private const string SectionHeader = "[/Script/Engine.InputSettings]";
        private const string BackupExtension = ".lutebot-backup";

        /// <summary>
        /// Keys that don't type a character and have the same name in the game as in Keys.
        /// End is missing on purpose, it is the suicide key in Mordhau
        /// </summary>
        public static readonly string[] SupportedKeys = { "Home", "PageUp", "PageDown", "Insert", "Delete" };

        public static bool IsSetUp(string content, string keyName)
        {
            return FindKey(SplitLines(content), keyName, out _, out _);
        }

        /// <summary>
        /// Adds the key to the file and keeps a backup of the original next to it.  The game must be closed, it overwrites the file otherwise
        /// </summary>
        /// <returns>False if the key was already set up</returns>
        public static bool AddToFile(string iniPath, string keyName)
        {
            string content;
            Encoding encoding;
            using (var reader = new StreamReader(iniPath, new UTF8Encoding(false), true))
            {
                content = reader.ReadToEnd();
                encoding = reader.CurrentEncoding; // The game uses UTF-16 if there are special characters in it
            }

            var newContent = AddToContent(content, keyName);
            if (newContent == content)
                return false;

            if (!File.Exists(iniPath + BackupExtension))
                File.Copy(iniPath, iniPath + BackupExtension);
            File.WriteAllText(iniPath, newContent, encoding);
            return true;
        }

        public static string AddToContent(string content, string keyName)
        {
            var newLine = content.Contains("\r\n") || !content.Contains('\n') ? "\r\n" : "\n";
            var lines = SplitLines(content);
            // Without the "+" that the game's own default files use, because the saved file is a plain list of all values
            var newEntry = "ConsoleKeys=" + keyName;

            if (FindKey(lines, keyName, out var section, out var insertAt))
                return content;
            // The list replaces the default one, so if there is none yet it also needs the usual key
            if (insertAt < 0)
                newEntry = "ConsoleKeys=Tilde" + newLine + newEntry;
            if (section < 0)
            {
                var separator = content.Length == 0 || content.EndsWith('\n') ? "" : newLine;
                return content + separator + newLine + SectionHeader + newLine + newEntry + newLine;
            }

            lines.Insert(insertAt < 0 ? section + 1 : insertAt, newEntry);
            lines.RemoveAll(l => l.Trim() == "+ConsoleKeys=" + keyName); // Written by the first version of this, which did not open the console
            return string.Join(newLine, lines);
        }

        private static List<string> SplitLines(string content)
        {
            return content.Split('\n').Select(l => l.TrimEnd('\r')).ToList();
        }

        /// <param name="section">The line of the section header, or -1</param>
        /// <param name="insertAt">The line after the last console key, or -1 if there is none</param>
        /// <returns>True if the key opens the console</returns>
        private static bool FindKey(List<string> lines, string keyName, out int section, out int insertAt)
        {
            insertAt = -1;
            section = lines.FindIndex(l => l.Trim().Equals(SectionHeader, StringComparison.OrdinalIgnoreCase));
            if (section < 0)
                return false;

            int sectionEnd = lines.FindIndex(section + 1, l => l.TrimStart().StartsWith('['));
            if (sectionEnd < 0)
                sectionEnd = lines.Count;

            bool isSetUp = false;
            for (int i = section + 1; i < sectionEnd; i++)
            {
                var match = Regex.Match(lines[i], @"^\s*ConsoleKeys\s*=\s*(.*?)\s*$", RegexOptions.IgnoreCase);
                if (!match.Success)
                    continue;
                insertAt = i + 1;
                isSetUp |= match.Groups[1].Value.Equals(keyName, StringComparison.OrdinalIgnoreCase);
            }
            return isSetUp;
        }
    }
}
