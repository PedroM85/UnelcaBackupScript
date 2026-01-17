using System;

namespace UnelsoftBackupManager.Core.Models
{
    public class BackupHistoryEntry
    {
        public DateTime Date { get; set; }
        public string Status { get; set; } // "Success", "Failed"
        public string SizeLabel { get; set; } // e.g. "350 MB"
        public string BackupType { get; set; } = "Full"; // For now always "Full"
        public string ZipPath { get; set; }
        public string LogSummary { get; set; } // Short summary or link to full log
    }
}
