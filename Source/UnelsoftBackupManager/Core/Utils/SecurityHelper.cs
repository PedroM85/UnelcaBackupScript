using System;
using System.Security.Cryptography;
using System.Text;

namespace UnelsoftBackupManager.Core.Utils
{
    public static class SecurityHelper
    {
        // Usa DPAPI (Data Protection API) de Windows. 
        // Solo el usuario actual en esta máquina puede desencriptarlo.
        public static string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return "";
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plainText);
                byte[] protectedBytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(protectedBytes);
            }
            catch
            {
                return "";
            }
        }

        public static string Unprotect(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText)) return "";
            try
            {
                byte[] protectedBytes = Convert.FromBase64String(encryptedText);
                byte[] bytes = ProtectedData.Unprotect(protectedBytes, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(bytes);
            }
            catch
            {
                return "";
            }
        }
    }
}
