using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using UnelsoftBackupManager.Core;
using UnelsoftBackupManager.Core.Interfaces;
using UnelsoftBackupManager.Core.Models;

namespace UnelsoftBackupManager.Services.Notifications
{
    public class SmtpEmailService : INotificationService
    {
        private readonly ConfigManager _configManager;

        public SmtpEmailService(ConfigManager configManager)
        {
            _configManager = configManager;
        }

        public void SendReport(string subject, string body, List<string> errors)
        {
            var config = _configManager.Config;
            if (string.IsNullOrEmpty(config.EmailTo)) return;

            bool isSuccess = errors == null || errors.Count == 0;
            if (isSuccess && config.EmailSkipOnSuccess) return; 
            if (!isSuccess && config.EmailSkipOnFailure) return; 

            try
            {
                SendEmailInternal(config, subject, body);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enviando email: {ex.Message}");
            }
        }

        public void SendTestEmail(AppConfig config)
        {
            // For test, we force sending even if "Skip" is checked, 
            // but we respect the config passed (which comes from UI).
            // Actually config passed from UI will have just server settings.
            // We want to verify connectivity.
            SendEmailInternal(config, "Prueba de Backup Manager", "Este es un correo de prueba para verificar tu configuración.\n\n¡Éxito!");
        }

        private void SendEmailInternal(AppConfig config, string subject, string body)
        {
            // Logic adapted to support both Gmail (Legacy) and Custom SMTP
             string smtpServer = config.EmailUseGmail ? "smtp.gmail.com" : config.SmtpServer;
             int smtpPort = config.EmailUseGmail ? 587 : config.SmtpPort;
             bool enableSsl = config.EmailUseGmail ? true : config.SmtpSsl;
             
             // Auth
             // Priority: 1. Config (UI), 2. Environment (.env), 3. Hardcoded (Removed)
             
             string envUser = Environment.GetEnvironmentVariable("DEFAULT_EMAIL_USER") ?? "";
             string envPass = Environment.GetEnvironmentVariable("DEFAULT_EMAIL_PASS") ?? "";

             string smtpUser = config.EmailUseGmail 
                                ? (!string.IsNullOrEmpty(config.SmtpUser) ? config.SmtpUser : envUser) 
                                : config.SmtpUser;
                                
             string smtpPassRaw = config.EmailUseGmail
                                ? (!string.IsNullOrEmpty(config.SmtpPassEncrypted) ? Core.Utils.SecurityHelper.Unprotect(config.SmtpPassEncrypted) : envPass)
                                : Core.Utils.SecurityHelper.Unprotect(config.SmtpPassEncrypted);

             string fromEmail = config.EmailUseGmail ? smtpUser : config.EmailFrom;
             if (string.IsNullOrEmpty(fromEmail)) fromEmail = smtpUser; // Fallback

             using (SmtpClient client = new SmtpClient(smtpServer, smtpPort))
             {
                 client.EnableSsl = enableSsl;
                 client.Credentials = new NetworkCredential(smtpUser, smtpPassRaw);
                 // client.DeliveryMethod = SmtpDeliveryMethod.Network; // Default

                 using (MailMessage mail = new MailMessage())
                 {
                     mail.From = new MailAddress(fromEmail);
                     
                     if (string.IsNullOrEmpty(config.EmailTo)) throw new Exception("No hay destinatarios configurados.");

                     foreach (var addr in config.EmailTo.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                     {
                         mail.To.Add(addr.Trim());
                     }
                     
                     mail.Subject = subject;
                     mail.Body = body;
                     mail.IsBodyHtml = false; 

                     client.Send(mail);
                 }
             }
        }
    }
}
