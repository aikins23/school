using System;
using System.IO;
using System.Threading.Tasks;
using kingdom_Preparatory_School_Management_System.Common;

namespace kingdom_Preparatory_School_Management_System.Services
{
    /// <summary>
    /// Service for database backup and recovery operations
    /// </summary>
    public static class DatabaseBackupService
    {
        public static async Task<ServiceResult> CreateBackupAsync()
        {
            try
            {
                string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SmartSchoolDB.mdf");
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SmartSchoolDB_log.ldf");

                string backupFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KPS_Backups");
                if (!Directory.Exists(backupFolder)) Directory.CreateDirectory(backupFolder);

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupDbPath = Path.Combine(backupFolder, $"KPS_Backup_{timestamp}.mdf");
                string backupLogPath = Path.Combine(backupFolder, $"KPS_Backup_{timestamp}_log.ldf");

                await Task.Run(() => {
                    if (File.Exists(dbPath)) File.Copy(dbPath, backupDbPath, true);
                    if (File.Exists(logPath)) File.Copy(logPath, backupLogPath, true);
                });

                return ServiceResult.Ok($"Backup created successfully at:\n{backupDbPath}");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure("Backup failed: " + ex.Message);
            }
        }

        public static async Task<ServiceResult> RestoreBackupAsync(string backupPath)
        {
            try
            {
                if (!File.Exists(backupPath)) return ServiceResult.Failure("Backup file not found.");
                return ServiceResult.Failure("Automatic restore is disabled while the application is active. Please contact support for manual restoration.");    
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure("Restore failed: " + ex.Message);
            }
        }
    }
}
