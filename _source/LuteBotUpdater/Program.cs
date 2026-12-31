using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace LuteBotUpdater
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 1)
            {
                Console.WriteLine("The path must be explicitly passed to avoid erasing the wrong files");
                Console.WriteLine(@"Usage: LuteBotUpdater.exe C:\Path\to\LuteBotFolder");
                return;
            }
            string installPath = args[0];

            string downloadUrl = GetLatestVersionUrl();
            if(downloadUrl == null)
            {
                Console.WriteLine("Could not update LuteBot");
                return;
            }

            string zipName = "LuteBot.zip";


            try
            {
                // Get the zip file name out
                var zipMatch = Regex.Match(downloadUrl, @"([^\/]*.zip)");
                if (zipMatch.Success)
                    zipName = zipMatch.Groups[1].Value;

                string downloadPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LuteBot", "UpdaterDownloads");
                if (Directory.Exists(downloadPath))
                    Directory.Delete(downloadPath, true);
                Directory.CreateDirectory(downloadPath);

                downloadPath = Path.Combine(downloadPath, zipName);

                // A thought: Maybe if called without args, it should copy itself to appdata, then call the copy with the args pointing at the folder it was called from
                // But probably not.  It's going to wipe an entire folder, it needs to be a bit careful and require giving the folder explicitly

                // I guess it should maybe, not wipe the folder, and just replace on extract.  That feels risky, but should be OK now that everything we write is in appdata
                // And is less risky than just wiping an arbitrary folder

                // LuteBot should call this and immediately close itself
                Console.WriteLine("Waiting for LuteBot to close");
                var lutebotProcesses = Process.GetProcessesByName("LuteBot");
                foreach (var p in lutebotProcesses)
                    p.WaitForExit();

                // Setup/Clear a downloads folder


                Console.WriteLine($"Downloading zip file from {downloadUrl}");
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                using (WebClient client = new WebClient())
                {
                    client.DownloadFile(downloadUrl, downloadPath);
                }
                Console.WriteLine($"Extracting zip file to {installPath}");


                using (var zip = ZipFile.OpenRead(downloadPath))
                {
                    foreach (var entry in zip.Entries)
                    {
                        if (!string.IsNullOrWhiteSpace(entry.Name)) // These would be directories, but we just copy every file individually... 
                        {
                            var targetPath = Path.Combine(installPath, entry.FullName);
                            // Make sure the folder exists
                            Directory.CreateDirectory(Path.GetDirectoryName(targetPath));
                            entry.ExtractToFile(targetPath, true);
                        }
                    }
                }

                Console.WriteLine("Starting LuteBot");
                Process.Start(Path.Combine(installPath, "LuteBot.exe"));
                Console.WriteLine("Done!");
                // Let it close itself.  
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR: " + e.Message);
                Console.WriteLine(e.StackTrace);
                Console.WriteLine($"\nInstall could not be completed.  You should update manually from {downloadUrl}");
                Console.Read();
            }
        }

        private const string ReleasesUrl = "https://github.com/bugfishtm/LuteBot3/releases";
        private static Regex tagRegex = new Regex(Regex.Escape(ReleasesUrl) + @"\/tag\/(v?[0-9]+(?:\.[0-9]+)+)", RegexOptions.Compiled);
        private static Regex downloadRegex = new Regex(@"<a href=[""'](\/[^""']*\/releases\/download\/[^""']*\.zip)[""']", RegexOptions.Compiled);
        // Github changed things on me.  There is no longer a link in the lazy-loaded download page
        // So now we look for: bugfishtm/LuteBot3/releases/tag/v3.4.3
        // And then in the list of its files, bugfishtm/LuteBot3/releases/expanded_assets/v3.4.3, for the attached zip
        public static string GetLatestVersionUrl()
        {
            var versionPage = GetPage(ReleasesUrl + "/latest"); // Arbitrary 10s timeout seems fine
            if (versionPage != null)
            {
                var tagMatch = tagRegex.Match(versionPage);
                var filesPage = tagMatch.Success ? GetPage($"{ReleasesUrl}/expanded_assets/{tagMatch.Groups[1].Value}") : null;
                var downloadMatch = downloadRegex.Match(filesPage ?? "");
                if (downloadMatch.Success)
                {
                    return "https://github.com" + downloadMatch.Groups[1].Value;
                }
                Console.WriteLine("Failed to match with a download link for latest version.  Aborting");
            }
            return null;
        }

        private static string GetPage(string url)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12; // Didn't I already do this?
                using (System.Net.WebClient client = new System.Net.WebClient())
                {
                    return client.DownloadString(url);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Version Check Failed - could not determine the latest LuteBot version\n" +
                    $"You are offline, or something is wrong\nYou can manually check for an updated version at {ReleasesUrl}\n\n{ex.Message}\n{ex.StackTrace}");
            }
            return null;
        }
    }
}
