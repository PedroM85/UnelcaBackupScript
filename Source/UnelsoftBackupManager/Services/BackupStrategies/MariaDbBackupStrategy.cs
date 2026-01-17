using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using UnelsoftBackupManager.Core;
using UnelsoftBackupManager.Core.Interfaces;

namespace UnelsoftBackupManager.Services.BackupStrategies
{
    public class MariaDbBackupStrategy : IBackupStrategy
    {
        private readonly ConfigManager _configManager;

        public MariaDbBackupStrategy(ConfigManager configManager)
        {
            _configManager = configManager;
        }

        public void Connect(string server, int port, string user, string password)
        {
            string mysqlExe = _configManager.GetMysqlPath();
            if (string.IsNullOrEmpty(mysqlExe)) throw new FileNotFoundException("No se encontró mysql.exe en la carpeta Config.");

            // Prueba simple de conexión
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = mysqlExe,
                Arguments = $"-h {server} -P {port} -u {user} -p{password} -e \"SELECT 1;\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process p = Process.Start(psi))
            {
                string err = p.StandardError.ReadToEnd();
                p.WaitForExit();
                if (p.ExitCode != 0)
                {
                    throw new Exception($"Error de conexión: {err}");
                }
            }
        }

        public List<string> GetDatabases()
        {
            var list = new List<string>();
            string mysqlExe = _configManager.GetMysqlPath();
            var config = _configManager.Config;
            string pass = Core.Utils.SecurityHelper.Unprotect(config.DbPasswordEncrypted);

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = mysqlExe,
                Arguments = $"-h {config.ServerIP} -P {config.Port} -u {config.DbUser} -p{pass} -e \"SHOW DATABASES;\" --skip-column-names",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process p = Process.Start(psi))
            {
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();

                using (StringReader reader = new StringReader(output))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        line = line.Trim();
                        // Filtros por defecto
                        if (!string.IsNullOrEmpty(line) && 
                            line != "information_schema" && 
                            line != "performance_schema" && 
                            line != "mysql" && 
                            line != "sys")
                        {
                            list.Add(line);
                        }
                    }
                }
            }
            return list;
        }

        public string BackupDatabase(string dbName, string outputFolder)
        {
            string dumpExe = _configManager.GetMysqlDumpPath();
            if (string.IsNullOrEmpty(dumpExe)) throw new FileNotFoundException("No se encontró mysqldump.exe.");

            var config = _configManager.Config;
            string pass = Core.Utils.SecurityHelper.Unprotect(config.DbPasswordEncrypted);
            
            string date = DateTime.Now.ToString("yyyy-MM-dd_HHmm");
            string sqlFile = Path.Combine(outputFolder, $"{dbName}-{date}.sql");
            string zipFile = Path.Combine(outputFolder, $"{dbName}-{date}.zip");

            // Comando mysqldump
            // Nota: El password va pegado a -p
            string args = $"-h {config.ServerIP} -P {config.Port} -u {config.DbUser} -p{pass} --single-transaction --quick --lock-tables=false {dbName} -r \"{sqlFile}\"";

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = dumpExe,
                Arguments = args,
                RedirectStandardOutput = true, 
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process p = Process.Start(psi))
            {
                string err = p.StandardError.ReadToEnd();
                p.WaitForExit();
                if (p.ExitCode != 0)
                {
                    throw new Exception($"Error mysqldump en {dbName}: {err}");
                }
            }

            // Comprimir
            string finalArchive = zipFile;
            
            // Phase 2: Compression Selection
            if (config.CompressionMethod == "7Zip")
            {
                // Change extension to .7z if appropriate or user preference. 
                // We'll use .7z extension for clarity.
                finalArchive = Path.ChangeExtension(zipFile, ".7z");
                if (File.Exists(finalArchive)) File.Delete(finalArchive);

                try 
                {
                    Services.Compression.SevenZipService.CompressFile(sqlFile, finalArchive, config);
                }
                catch (Exception ex)
                {
                    // Fallback or Rethrow? 
                    // If 7-Zip specifically requested, failing is better than silently doing standard Zip without encryption
                    throw new Exception("Error en compresión 7-Zip: " + ex.Message);
                }
            }
            else
            {
                // Standard ZIP
                if (File.Exists(zipFile)) File.Delete(zipFile);
                using (ZipArchive zip = ZipFile.Open(zipFile, ZipArchiveMode.Create))
                {
                    zip.CreateEntryFromFile(sqlFile, Path.GetFileName(sqlFile));
                }
            }

            // Borrar SQL original
            if (File.Exists(sqlFile)) File.Delete(sqlFile);

            return finalArchive;
        }
    }
}
