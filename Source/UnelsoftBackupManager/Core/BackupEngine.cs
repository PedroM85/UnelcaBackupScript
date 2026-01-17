using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;
using UnelsoftBackupManager.Core.Interfaces;
using UnelsoftBackupManager.Services.BackupStrategies; // Necesario para saber si usamos MariaDB u otro por defecto
using UnelsoftBackupManager.Services.Notifications;

namespace UnelsoftBackupManager.Core
{
    public class BackupEngine
    {
        private readonly ConfigManager _configManager;
        private readonly IBackupStrategy _backupStrategy;
        private readonly INotificationService _notificationService;
        private readonly string _logFile;

        public BackupEngine(ConfigManager configManager, IBackupStrategy backupStrategy, INotificationService notificationService)
        {
            _configManager = configManager;
            _backupStrategy = backupStrategy;
            _notificationService = notificationService;
            
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _logFile = Path.Combine(baseDir, "historial_backups.log");
        }

        public event Action<string> OnLog;
        
        public void Log(string message)
        {
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string line = $"[{date}] {message}";
            Console.WriteLine(line);
            try
            {
                File.AppendAllText(_logFile, line + Environment.NewLine);
            }
            catch { /* Ignorar errores de log file lock */ }
            
            OnLog?.Invoke(line);
        }

        public void RunBackupProcess()
        {
            Log("--- INICIANDO BACKUP AUTOMÁTICO ---");
            var config = _configManager.Config;
            
            // Validar
            if (config.Databases.Count == 0)
            {
                Log("ADVERTENCIA: No hay bases de datos configuradas para backup.");
                return;
            }

            // 1. Prepare Destination Provider
            // In future versions, factory logic here (S3, FTP, etc)
            Services.Destinations.LocalDestinationProvider provider = new Services.Destinations.LocalDestinationProvider();
            provider.Configure(config);

            if (!provider.TestConnection())
            {
                Log("⛔ ERROR: No se puede acceder al destino del backup.");
                return;
            }

            // 2. Pre-Flight Space Check (via Provider)
            long freeBytes = provider.GetFreeSpace();
            if (freeBytes != -1 && freeBytes < (200 * 1024 * 1024)) // < 200MB
            {
                 // Attempt cleanup via Retention (using Provider abstraction!)
                 // We need to refactor RetentionService or do it here manually via provider methods.
                 // For now, let's keep it simple: List, Sort, Delete via Interface.
                 Log("⚠ Espacio bajo. Ejecutando limpieza preventiva...");
                 PerformRetention(provider, config);
                 
                 // Re-check
                 if (provider.GetFreeSpace() < (200 * 1024 * 1024))
                 {
                      Log("⛔ ABORTANDO: Espacio insuficiente.");
                      return;
                 }
            }

            // 3. Prepare Temp Directory for Staging
            string tempDir = Path.Combine(Path.GetTempPath(), "UnelsoftBackupStaging");
            if (!Directory.Exists(tempDir)) Directory.CreateDirectory(tempDir);

            List<string> errorList = new List<string>();
            StringBuilder reportBuilder = new StringBuilder();
            reportBuilder.AppendLine($"Reporte Automático Unelsoft");
            reportBuilder.AppendLine($"Server: {config.ServerIP}");
            reportBuilder.AppendLine($"Destino: {provider.Name}");
            reportBuilder.AppendLine("------------------------");

            string lastUploadedPath = "";

            foreach (var db in config.Databases)
            {
                try
                {
                    Log($"Procesando DB: {db}");
                    
                    // A. Create Local Archive (Staging)
                    string localZip = _backupStrategy.BackupDatabase(db, tempDir);
                    string fileName = Path.GetFileName(localZip);

                    // B. Upload/Transfer to Provider
                    Log($"Transfiriendo a destino...");
                    string destPath = provider.Upload(localZip, fileName);
                    lastUploadedPath = destPath; 
                    
                    // C. Cleanup Temp
                    if (File.Exists(localZip)) File.Delete(localZip);
                    
                    Log($"✅ OK: {db} -> Guardado.");
                    reportBuilder.AppendLine($"✅ {db}");
                }
                catch (Exception ex)
                {
                    string err = $"FALLO: {db} | {ex.Message}";
                    Log(err);
                    errorList.Add(err);
                    reportBuilder.AppendLine($"❌ {err}");
                }
            }

            // 4. Post-Backup Retention
            PerformRetention(provider, config);

            // 5. Notification
            try
            {
                string subject = errorList.Count == 0 ? "✅ Backup OK" : "❌ Backup CON ERRORES";
                string finalSubject = $"{subject} - {DateTime.Now:dd/MM}";
                _notificationService.SendReport(finalSubject, reportBuilder.ToString(), errorList);
                Log($"Reporte enviado a {config.EmailTo}");
            }
            catch (Exception ex)
            {
                Log($"Error enviando reporte final: {ex.Message}");
            }
            
            Log("--- FIN ---");
            
            // 6. History
            try
            {
                SaveHistoryRecord(config, errorList.Count == 0, reportBuilder.ToString(), lastUploadedPath);
            }
            catch (Exception ex)
            {
                Log($"Error saving history: {ex.Message}");
            }
        }

        private void PerformRetention(Core.Interfaces.IDestinationProvider provider, Models.AppConfig config)
        {
            if (!config.RetentionEnabled) return;
            // Log("Ejecutando Política de Retención..."); // Silent unless action taken?

            try
            {
                var backups = provider.ListBackups();
                int deletedCount = 0;

                if (config.RetentionMode == "Count")
                {
                    if (backups.Count > config.RetentionValue)
                    {
                        var toDelete = backups.Skip(config.RetentionValue).ToList();
                        foreach(var f in toDelete)
                        {
                            provider.Delete(f.Name);
                            Log($"[Retención] Eliminado antiguo: {f.Name}");
                            deletedCount++;
                        }
                    }
                }
                else // Days
                {
                    DateTime threshold = DateTime.Now.AddDays(-config.RetentionValue);
                    foreach(var f in backups)
                    {
                        if (f.Date < threshold)
                        {
                             provider.Delete(f.Name);
                             Log($"[Retención] Caducado (> {config.RetentionValue}d): {f.Name}");
                             deletedCount++;
                        }
                    }
                }
                
                if (deletedCount > 0) Log($"[Retención] Limpieza completada. {deletedCount} archivos eliminados.");
            }
            catch (Exception ex)
            {
                Log($"⚠ Error en política de retención: {ex.Message}");
            }
        }

        private void SaveHistoryRecord(Models.AppConfig config, bool success, string fullLog, string zipPath)
        {
            string historyFile = Path.Combine(_configManager.JobsDir, $"{_configManager.CurrentJobName}_history.json");
            
            // Calculate size label (Only works if local path provided)
            string sizeLabel = "";
            try 
            {
                if (!string.IsNullOrEmpty(zipPath) && File.Exists(zipPath))
                {
                     long size = new FileInfo(zipPath).Length;
                     sizeLabel = (size / (1024.0 * 1024.0)).ToString("N2") + " MB";
                }
                else
                {
                    // If remote, we can't check size easily unless Provider returns it.
                    // For now, leave empty or "Remote".
                    if (success) sizeLabel = "Remote/Saved";
                }
            } catch {}

            var entry = new Models.BackupHistoryEntry
            {
                Date = DateTime.Now,
                Status = success ? "Success" : "Failed",
                BackupType = "Full",
                LogSummary = fullLog,
                ZipPath = zipPath,
                SizeLabel = sizeLabel
            };
            
            // Read existing
            List<Models.BackupHistoryEntry> history = new List<Models.BackupHistoryEntry>();
            if (File.Exists(historyFile))
            {
                try 
                {
                    string existingJson = File.ReadAllText(historyFile);
                    history = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Models.BackupHistoryEntry>>(existingJson) ?? new List<Models.BackupHistoryEntry>();
                }
                catch {}
            }
            
            // Add new (at top)
            history.Insert(0, entry);
            
            // Keep last 50
            if (history.Count > 50) history = history.GetRange(0, 50);
            
            File.WriteAllText(historyFile, Newtonsoft.Json.JsonConvert.SerializeObject(history, Newtonsoft.Json.Formatting.Indented));
        }
    }
}
