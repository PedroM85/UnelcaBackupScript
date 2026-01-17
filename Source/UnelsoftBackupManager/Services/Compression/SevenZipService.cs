using System;
using System.Diagnostics;
using System.IO;
using UnelsoftBackupManager.Core.Models;
using UnelsoftBackupManager.Core.Utils;

namespace UnelsoftBackupManager.Services.Compression
{
    public static class SevenZipService
    {
        public static void CompressFile(string sourceFile, string destArchive, AppConfig config)
        {
            // 1. Resolve Executable
            string exePath = config.Compression7zPath;
            if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
            {
                // Fallback check
                if (File.Exists(@"C:\Program Files\7-Zip\7z.exe")) exePath = @"C:\Program Files\7-Zip\7z.exe";
                else if (File.Exists(@"C:\Program Files (x86)\7-Zip\7z.exe")) exePath = @"C:\Program Files (x86)\7-Zip\7z.exe";
                else throw new FileNotFoundException("No se encontró 7z.exe. Verifique la configuración.");
            }

            // 2. Resolve Parameters
            // Level
            int level = 5; // Normal
            if (config.CompressionLevel == "Fast") level = 1;
            else if (config.CompressionLevel == "Ultra") level = 9;

            // Password & Encryption
            string password = SecurityHelper.Unprotect(config.CompressionPasswordEncrypted);
            string encSwitch = "";
            
            if (!string.IsNullOrEmpty(password))
            {
                // Escape quotes in password? Usually 7z handles params well, but let's be careful.
                // We'll put password in double quotes. If it has double quotes, escape them.
                password = password.Replace("\"", "\\\""); 
                encSwitch = $"-p\"{password}\"";
                
                if (config.CompressionEncryptHeaders)
                {
                    encSwitch += " -mhe=on";
                }
            }

            // 3. Command Construction
            // a: add
            // -t7z: 7z format
            // -mx=N: compression level
            // -y: assume yes
            // -ssw: compress shared files (optional, risky for DBs but SQL file is ours)
            // "{dest}" "{source}"
            
            string args = $"a -t7z -mx={level} {encSwitch} -y \"{destArchive}\" \"{sourceFile}\"";

            // 4. Execution
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process p = Process.Start(psi))
            {
                string output = p.StandardOutput.ReadToEnd();
                string error = p.StandardError.ReadToEnd();
                p.WaitForExit();

                if (p.ExitCode != 0)
                {
                    throw new Exception($"7-Zip Error (Code {p.ExitCode}): {error} \nOutput: {output}");
                }
            }
        }
    }
}
