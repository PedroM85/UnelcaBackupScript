using System;
using System.Collections.Generic;

namespace UnelsoftBackupManager.Core.Interfaces
{
    public interface IBackupStrategy
    {
        void Connect(string server, int port, string user, string password);
        List<string> GetDatabases();
        string BackupDatabase(string dbName, string outputFolder);
    }
}
