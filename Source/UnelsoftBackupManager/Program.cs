using System;
using System.Linq;
using System.Windows.Forms;
using UnelsoftBackupManager.Core;
using UnelsoftBackupManager.Forms;
using UnelsoftBackupManager.Services.BackupStrategies;
using UnelsoftBackupManager.Services.Notifications;

namespace UnelsoftBackupManager
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // Load Environment Variables (.env)
            Core.Utils.EnvLoader.Load();

            // Modo Headless (Tarea programada)
            if (args.Contains("--run"))
            {
                RunHeadless();
            }
            // Modo GUI (Configurador)
            else
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }

        static void RunHeadless()
        {
            try
            {
                // Composición manual de servicios
                ConfigManager config = new ConfigManager();
                MariaDbBackupStrategy strategy = new MariaDbBackupStrategy(config);
                SmtpEmailService info = new SmtpEmailService(config);
                
                BackupEngine engine = new BackupEngine(config, strategy, info);
                engine.RunBackupProcess();
            }
            catch (Exception ex)
            {
                // Fallback log windows event log si todo falla
                try 
                { 
                    System.Diagnostics.EventLog.WriteEntry("UnelsoftBackupManager", $"Fatal Error: {ex}", System.Diagnostics.EventLogEntryType.Error); 
                } catch { }
            }
        }
    }
}