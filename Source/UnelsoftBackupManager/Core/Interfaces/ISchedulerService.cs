using System;
using System.Collections.Generic;

namespace UnelsoftBackupManager.Core.Interfaces
{
    public struct ScheduledTaskInfo
    {
        public string Name;
        public bool IsEnabled;
        public string NextRunTime;
        public List<string> TriggerTimes;
        
        // Extended Monitor Info
        public DateTime LastRunTime;
        public int LastTaskResult;
        public string State; // Running, Ready, etc.
    }

    public interface ISchedulerService
    {
        void CreateTask(string taskName, string executablePath, string arguments, Models.AppConfig config, string user, string password);
        void DeleteTask(string taskName);
        ScheduledTaskInfo? GetTaskStatus(string taskName);
    }
}
