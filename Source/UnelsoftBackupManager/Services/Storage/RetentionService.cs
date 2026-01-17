using System;
using System.IO;
using System.Linq;
using UnelsoftBackupManager.Core.Models;

namespace UnelsoftBackupManager.Services.Storage
{
    public static class RetentionService
    {
        public static void EnforcePolicy(string backupDir, AppConfig config, Action<string> log)
        {
            if (!config.RetentionEnabled) return;

            try
            {
                var dir = new DirectoryInfo(backupDir);
                if (!dir.Exists) return;

                // Get all backup archives
                var files = dir.GetFiles("*.*")
                               .Where(f => f.Extension.Equals(".zip", StringComparison.OrdinalIgnoreCase) || 
                                           f.Extension.Equals(".7z", StringComparison.OrdinalIgnoreCase))
                               .OrderByDescending(f => f.LastWriteTime) // Newest first
                               .ToList();

                if (files.Count == 0) return;

                log($"Ejecutando Política de Retención: {config.RetentionMode} = {config.RetentionValue}");

                if (config.RetentionMode == "Count")
                {
                    // Keep last N
                    int keep = config.RetentionValue;
                    if (files.Count > keep)
                    {
                        var toDelete = files.Skip(keep).ToList();
                        foreach (var f in toDelete)
                        {
                            try
                            {
                                f.Delete();
                                log($"[Limpieza] Borrado exceso (Count): {f.Name}");
                            }
                            catch (Exception ex)
                            {
                                log($"[Error Limpieza] {f.Name}: {ex.Message}");
                            }
                        }
                    }
                }
                else // Days
                {
                    DateTime threshold = DateTime.Now.AddDays(-config.RetentionValue);
                    foreach (var f in files)
                    {
                        if (f.LastWriteTime < threshold)
                        {
                            try
                            {
                                f.Delete();
                                log($"[Limpieza] Borrado antigüedad ({config.RetentionValue}d): {f.Name}");
                            }
                            catch (Exception ex)
                            {
                                log($"[Error Limpieza] {f.Name}: {ex.Message}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log($"Error general en política de retención: {ex.Message}");
            }
        }

        public static bool CheckDiskSpace(string path, double estimatedMb, Action<string> log)
        {
            try
            {
                DriveInfo drive = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(path)));
                long freeBytes = drive.AvailableFreeSpace;
                long requiredBytes = (long)(estimatedMb * 1024 * 1024 * 2); // Factor seguridad x2

                double freeMb = freeBytes / (1024.0 * 1024.0);

                log($"Espacio en Disco: {freeMb:N2} MB Libres. (Estimado requerido: {estimatedMb * 2:N2} MB)");

                if (freeBytes < requiredBytes)
                {
                    log("⛔ ALERTA CRÍTICA: Espacio insuficiente en disco para realizar el backup de forma segura.");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                log($"Advertencia: No se pudo verificar espacio en disco ({ex.Message}). Continuando...");
                return true; // Assume true if we can't check (network share issues etc)
            }
        }
    }
}
