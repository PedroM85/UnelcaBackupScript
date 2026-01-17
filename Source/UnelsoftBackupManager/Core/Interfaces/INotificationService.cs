using System.Collections.Generic;

namespace UnelsoftBackupManager.Core.Interfaces
{
    public interface INotificationService
    {
        void SendReport(string subject, string body, List<string> errors);
    }
}
