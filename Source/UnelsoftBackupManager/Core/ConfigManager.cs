using System;
using System.IO;
using Newtonsoft.Json;
using UnelsoftBackupManager.Core.Models;
using UnelsoftBackupManager.Core.Utils;

namespace UnelsoftBackupManager.Core
{
    public class ConfigManager
    {
        private readonly string _jobsDir;
        private AppConfig _currentConfig;
        private string _currentJobName;

        public ConfigManager()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _jobsDir = Path.Combine(baseDir, "Jobs");
            if (!Directory.Exists(_jobsDir)) Directory.CreateDirectory(_jobsDir);
            
            // Migrate old config if exists, otherwise load default
            string oldConfig = Path.Combine(baseDir, "config.json");
            if (File.Exists(oldConfig))
            {
                File.Move(oldConfig, Path.Combine(_jobsDir, "Backup Principal.json"));
            }

            LoadJob("Backup Principal");
        }

        public AppConfig Config => _currentConfig;
        public string CurrentJobName => _currentJobName;
        public string JobsDir => _jobsDir;

        public void LoadJob(string jobName)
        {
            _currentJobName = jobName;
            string path = Path.Combine(_jobsDir, $"{jobName}.json");
            
            if (File.Exists(path))
            {
                try
                {
                    string json = File.ReadAllText(path);
                    _currentConfig = JsonConvert.DeserializeObject<AppConfig>(json) ?? new AppConfig();
                }
                catch
                {
                    _currentConfig = new AppConfig();
                }
            }
            else
            {
                _currentConfig = new AppConfig();
                // If it's the first run/default, save it immediately so file exists
                if (jobName == "Backup Principal") SaveConfig(); 
            }
        }

        public void SaveConfig()
        {
            string path = Path.Combine(_jobsDir, $"{_currentJobName}.json");
            try
            {
                string json = JsonConvert.SerializeObject(_currentConfig, Formatting.Indented);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving job {_currentJobName}: {ex.Message}");
            }
        }

        public List<string> ListJobs()
        {
            var files = Directory.GetFiles(_jobsDir, "*.json");
            List<string> jobs = new List<string>();
            foreach (var f in files)
            {
                if (f.EndsWith("_history.json")) continue; // Exclude history files
                jobs.Add(Path.GetFileNameWithoutExtension(f));
            }
            jobs.Sort(); // Enforce Alphabetical Order
            return jobs;
        }
        
        public void DeleteJob(string jobName)
        {
            string path = Path.Combine(_jobsDir, $"{jobName}.json");
            if (File.Exists(path)) File.Delete(path);
        }

        // Helpers remain the same
        public string GetMysqlDumpPath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path1 = Path.Combine(baseDir, "Config", "mysqldump.exe");
            if (File.Exists(path1)) return path1;
            string path2 = Path.Combine(baseDir, "Config", "bin", "mysqldump.exe");
            if (File.Exists(path2)) return path2;
            return ""; 
        }
        
         public string GetMysqlPath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path1 = Path.Combine(baseDir, "Config", "mysql.exe");
            if (File.Exists(path1)) return path1;
            string path2 = Path.Combine(baseDir, "Config", "bin", "mysql.exe");
            if (File.Exists(path2)) return path2;
            return ""; 
        }
    }
}
