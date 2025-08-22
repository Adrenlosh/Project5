using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Project5.Controller.Utils
{
    public static class MiscUtils
    {


        public static bool IsSubDirectoryOf(string potentialSubdirectory, string directory)
        {
            potentialSubdirectory = Path.GetFullPath(potentialSubdirectory);
            directory = Path.GetFullPath(directory);
            if (potentialSubdirectory.Length < directory.Length)
            {
                return false;
            }
            if (!directory.EndsWith(Path.DirectorySeparatorChar.ToString()))
            {
                directory += Path.DirectorySeparatorChar;
            }
            return potentialSubdirectory.StartsWith(directory, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsDesignMode()
        {
            bool returnFlag = false;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                returnFlag = true;
            else if (Process.GetCurrentProcess().ProcessName == "DesignToolsServer" || Process.GetCurrentProcess().ProcessName == "devenv")
                returnFlag = true;
            return returnFlag;
        }

        public static bool IsUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            if (Regex.IsMatch(url, @"^[A-Za-z]+://"))
                return true;
            else
                return false;
        }

        public static long GetFileSize(string sFullName)
        {
            long lSize = 0;
            if (File.Exists(sFullName))
                lSize = new FileInfo(sFullName).Length;
            return lSize;
        }

        public static string FormatFileSize(long factSize)
        {
            string size;
            double sizeInBytes = factSize;
            if (sizeInBytes < 1024)
                size = sizeInBytes.ToString("F0") + " Byte";
            else if (sizeInBytes < 1048576)
                size = (sizeInBytes / 1024.0).ToString("F2") + " KiB";
            else if (sizeInBytes < 1073741824)
                size = (sizeInBytes / (1024.0 * 1024.0)).ToString("F2") + " MiB";
            else if (sizeInBytes < 1099511627776) // 1TB  
                size = (sizeInBytes / (1024.0 * 1024.0 * 1024.0)).ToString("F2") + " GiB"; 
            else
                size = (sizeInBytes / (1024.0 * 1024.0 * 1024.0 * 1024.0)).ToString("F2") + " TiB";
            return size;
        }

        public static string Windows1254ToGB2312(string input)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            byte[] bytes = Encoding.GetEncoding(1254).GetBytes(input);
            return Encoding.GetEncoding(936).GetString(bytes, 0, bytes.Length);
        }

        public static string[] SegmentCommandLine(string args)
        {
            var nch = args.Length;
            var argv = new string[nch];
            var psrc = args;
            bool inquote;
            bool copychar;
            int numslash;
            int pNumArgs = 0;
            inquote = false;
            var currentIndex = 0;
            for (; ; )
            {
                if (currentIndex != psrc.Length)
                {
                    while (currentIndex != psrc.Length && (psrc[currentIndex] == ' ' || psrc[currentIndex] == '\t'))
                    {
                        currentIndex++;
                    }
                }
                if (currentIndex == psrc.Length)
                    break;
                var result = string.Empty;
                for (; ; )
                {
                    copychar = true;
                    numslash = 0;
                    while (currentIndex != psrc.Length && psrc[currentIndex] == '\\')
                    {
                        currentIndex++;
                        ++numslash;
                    }
                    if (currentIndex != psrc.Length && psrc[currentIndex] == '"')
                    {
                        if (numslash % 2 == 0)
                        {
                            if (inquote && psrc.Length != currentIndex + 1 && psrc[currentIndex + 1] == '"')
                            {
                                currentIndex++;
                            }
                            else
                            {
                                copychar = false;
                                inquote = !inquote;
                            }
                        }
                        numslash /= 2;
                    }
                    while (numslash != 0)
                    {
                        numslash--;
                        result += '\\';
                    }
                    if (currentIndex == psrc.Length || !inquote && (psrc[currentIndex] == ' ' || psrc[currentIndex] == '\t'))
                        break;
                    if (copychar)
                    {
                        result += psrc[currentIndex];
                    }
                    currentIndex++;
                }
                argv[pNumArgs] = result;
                pNumArgs++;
            }
            return argv.TakeWhile(n => n != null).ToArray();
        }

        public static void CreateDirectoryRecursively(string fileFullPath)
        {
            if (File.Exists(fileFullPath))
            {
                return;
            }
            string? dirPath = Path.GetDirectoryName(fileFullPath);
            if (dirPath != null && !Directory.Exists(dirPath))
            {
                CreateDirectoryRecursively(dirPath);
            }

            if (dirPath != null)
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static FilePickerFileType[] ParseFileTypeFilter(string filterString)
        {
            var parts = filterString.Split('|');
            var result = new List<FilePickerFileType>();
            for (int i = 0; i + 1 < parts.Length; i += 2)
            {
                var name = parts[i];
                var patterns = parts[i + 1].Split(';').Select(p => p.Trim()).ToArray();
                result.Add(new FilePickerFileType(name) { Patterns = patterns });
            }
            return result.ToArray();
        }

        public static Bitmap? ByteToImage(byte[] data)
        {
            if (data == null || data.Length == 0)
                return null;

            using var ms = new MemoryStream(data);
            return new Bitmap(ms);
        }
    }
}