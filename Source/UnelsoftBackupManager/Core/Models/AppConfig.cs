using System.Collections.Generic;

namespace UnelsoftBackupManager.Core.Models
{
    public class AppConfig
    {
        public string ServerIP { get; set; } = "127.0.0.1";
        public string Port { get; set; } = "3306";
        public string DbUser { get; set; } = "root";
        public string DbPasswordEncrypted { get; set; } = "";
        public string EmailTo { get; set; } = "";
        public List<string> Databases { get; set; } = new List<string>();
        public string BackupPath { get; set; } = "";

        public string SmtpServer { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
        public bool SmtpSsl { get; set; } = true;
        public string SmtpUser { get; set; } = "";
        public string SmtpPassEncrypted { get; set; } = "";

        // UI Options
        public bool EmailUseGmail { get; set; } = false; // Default Custom
        public bool EmailNotifyOnTimeout { get; set; } = false;
        public int EmailTimeoutMinutes { get; set; } = 60;

        public bool EmailSkipOnSuccess { get; set; } = true;
        public bool EmailSkipOnFailure { get; set; } = false; // New: Allow suppressing errors
        
        public string EmailFrom { get; set; } = "info@unelca.com";
        // En un caso real, esto también iría encriptado o en variables de entorno
        public string EmailUser { get; set; } = "";
        public string EmailPasswordEncrypted { get; set; } = ""; 

        // --- Professional Scheduler Config ---
        public bool ScheduleEnabled { get; set; } = false; // Master Switch
        public string ScheduleMode { get; set; } = "Daily"; // Daily, Weekly, Interval
        
        // Mode: Daily (Multiple fixed times)
        public List<string> ScheduleDailyTimes { get; set; } = new List<string>();

        // Mode: Weekly (Specific days + 1 Time)
        // Storing as ints (0=Sunday, 6=Saturday)
        public List<int> ScheduleWeeklyDays { get; set; } = new List<int>(); 
        public string ScheduleWeeklyTime { get; set; } = "00:00";

        // Mode: Interval (Loop)
        public int ScheduleIntervalValue { get; set; } = 1;
        public string ScheduleIntervalUnit { get; set; } = "Hours"; // Hours, Minutes
        public string ScheduleIntervalStartTime { get; set; } = "08:00"; // Anchor time

        // Resilience
        public bool ScheduleRetryOnFailure { get; set; } = false;
        public int ScheduleRetryCount { get; set; } = 3;
        public int ScheduleRetryIntervalMin { get; set; } = 10;
        public bool ScheduleRunAsService { get; set; } = true; // Run whether user logged on or not
        
        // Windows Credentials (Cached)
        public string WindowsRunUser { get; set; } = "";
        public string WindowsRunPasswordEncrypted { get; set; } = "";

        // --- Advanced Compression (Phase 2) ---
        public string CompressionMethod { get; set; } = "Zip"; // Zip, 7Zip
        public string CompressionLevel { get; set; } = "Normal"; // Fast, Normal, Ultra
        public string Compression7zPath { get; set; } = @"C:\Program Files\7-Zip\7z.exe"; // Auto-detect or default
        public bool CompressionEncryptHeaders { get; set; } = false;
        public string CompressionPasswordEncrypted { get; set; } = "";

        // --- Retention Policy (Phase 2) ---
        public bool RetentionEnabled { get; set; } = true;
        public string RetentionMode { get; set; } = "Days"; // "Days", "Count"
        public int RetentionValue { get; set; } = 30; // 30 Days or 30 Files
    }
}
