using System;
using System.Collections.Generic;
using UnelsoftBackupManager.Core.Models;

namespace UnelsoftBackupManager.Core.Interfaces
{
    public class SimpleFileInfo
    {
        public string Name;
        public DateTime Date;
        public long Size;
    }

    public interface IDestinationProvider
    {
        string Name { get; }
        
        // Initialize with config (credentials, paths)
        void Configure(AppConfig config);
        
        // Checks if destination is reachable
        bool TestConnection();

        // Transfers the backup file to destination
        // Returns the final path or identifier
        string Upload(string sourceFilePath, string targetFileName);

        // Lists available backups (for Retention Policy)
        List<SimpleFileInfo> ListBackups();

        // Deletes a backup (for Retention Policy)
        void Delete(string fileName);

        // Optional: Space Check
        long GetFreeSpace(); 
    }
}
