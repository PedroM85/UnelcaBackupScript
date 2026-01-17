using System;
using System.IO;

namespace UnelsoftBackupManager.Core.Utils
{
    public static class EnvLoader
    {
        public static void Load()
        {
            try
            {
                // Prioritize file next to executable
                string exePath = AppDomain.CurrentDomain.BaseDirectory;
                string envPath = Path.Combine(exePath, ".env");

                // If not found (dev environment), try going up levels to project root
                if (!File.Exists(envPath))
                {
                    // Heuristic: Try up to 3 levels up (bin/Debug/netX.X)
                    var dir = new DirectoryInfo(exePath);
                    for (int i = 0; i < 4; i++)
                    {
                        if (dir == null) break;
                        string probe = Path.Combine(dir.FullName, ".env");
                        if (File.Exists(probe))
                        {
                            envPath = probe;
                            break;
                        }
                        dir = dir.Parent;
                    }
                }

                if (!File.Exists(envPath)) return;

                foreach (var line in File.ReadAllLines(envPath))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    if (line.TrimStart().StartsWith("#")) continue;

                    var parts = line.Split('=', 2);
                    if (parts.Length != 2) continue;

                    string key = parts[0].Trim();
                    string value = parts[1].Trim();

                    // Don't overwrite existing system env vars
                    if (Environment.GetEnvironmentVariable(key) == null)
                    {
                        Environment.SetEnvironmentVariable(key, value);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading .env: " + ex.Message);
            }
        }
    }
}
