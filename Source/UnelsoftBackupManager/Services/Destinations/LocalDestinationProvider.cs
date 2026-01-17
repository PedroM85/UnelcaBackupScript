using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnelsoftBackupManager.Core.Interfaces;
using UnelsoftBackupManager.Core.Models;

namespace UnelsoftBackupManager.Services.Destinations
{
    public class LocalDestinationProvider : IDestinationProvider
    {
        private string _targetDir;

        public string Name => "Local Disk";

        public void Configure(AppConfig config)
        {
            _targetDir = config.BackupPath;
            if (string.IsNullOrEmpty(_targetDir))
            {
                 // Default fallback
                 _targetDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DB Backup");
            }
        }

        public bool TestConnection()
        {
            try 
            {
                if (!Directory.Exists(_targetDir)) Directory.CreateDirectory(_targetDir);
                return true;
            }
            catch 
            {
                return false;
            }
        }

        public string Upload(string sourceFilePath, string targetFileName)
        {
            if (!Directory.Exists(_targetDir)) Directory.CreateDirectory(_targetDir);
            
            string destPath = Path.Combine(_targetDir, targetFileName);
            File.Copy(sourceFilePath, destPath, true);
            return destPath;
        }

        public List<SimpleFileInfo> ListBackups()
        {
            if (!Directory.Exists(_targetDir)) return new List<SimpleFileInfo>();

            var dir = new DirectoryInfo(_targetDir);
            return dir.GetFiles("*.*")
                      .Where(f => f.Extension.Equals(".zip", StringComparison.OrdinalIgnoreCase) || 
                                  f.Extension.Equals(".7z", StringComparison.OrdinalIgnoreCase))
                      .Select(f => new SimpleFileInfo 
                      { 
                          Name = f.Name, 
                          Date = f.LastWriteTime, 
                          Size = f.Length 
                      })
                      .OrderByDescending(f => f.Date)
                      .ToList();
        }

        public void Delete(string fileName)
        {
            string path = Path.Combine(_targetDir, fileName);
            if (File.Exists(path)) File.Delete(path);
        }

        public long GetFreeSpace()
        {
            try
            {
                DriveInfo drive = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(_targetDir)));
                return drive.AvailableFreeSpace;
            }
            catch
            {
                return -1;
            }
        }
    }
}
