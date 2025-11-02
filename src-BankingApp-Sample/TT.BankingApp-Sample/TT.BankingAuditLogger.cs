using System;
using System.Collections.Generic;
using System.IO;

namespace BankingAppSample
{
    /// <summary>
    /// TT: Banking Audit Logger using Singleton Pattern - Tracks all banking transactions for audit purposes
    /// Thread-safe logging for banking compliance
    /// </summary>
    public class BankingAuditLogger
    {
        private static readonly Lazy<BankingAuditLogger> _instance = 
            new Lazy<BankingAuditLogger>(() => new BankingAuditLogger(), isThreadSafe: true);
        
        private readonly object _lockObject = new object();
        private string _auditLogFilePath;
        private List<string> _logBuffer;
        
        private BankingAuditLogger()
        {
            _auditLogFilePath = $"logs/banking_audit_{DateTime.Now:yyyyMMdd}.log";
            _logBuffer = new List<string>();
            
            // Ensure log directory exists
            var logDir = Path.GetDirectoryName(_auditLogFilePath);
            if (!string.IsNullOrEmpty(logDir) && !Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
            }
            
            LogAuditEvent("SYSTEM", "BankingAuditLogger initialized", AuditLevel.Info);
            Console.WriteLine("BankingAuditLogger singleton created");
        }
        
        public static BankingAuditLogger Instance => _instance.Value;
        
        /// <summary>
        /// Log an audit event with user context
        /// </summary>
        public void LogAuditEvent(string userId, string action, AuditLevel level)
        {
            var auditEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] User:{userId} | Action:{action}";
            
            lock (_lockObject)
            {
                _logBuffer.Add(auditEntry);
                
                // Flush to file immediately for critical operations
                if (level >= AuditLevel.Warning || _logBuffer.Count >= 5)
                {
                    FlushLogs();
                }
            }
            
            // Console output for demonstration
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = GetAuditColor(level);
            Console.WriteLine($"AUDIT: {auditEntry}");
            Console.ForegroundColor = originalColor;
        }
        
        /// <summary>
        /// Log account creation
        /// </summary>
        public void LogAccountCreation(int accountNumber, string accountHolderName)
        {
            LogAuditEvent(accountHolderName, $"Account Created: #{accountNumber}", AuditLevel.Info);
        }
        
        /// <summary>
        /// Log deposit transaction
        /// </summary>
        public void LogDeposit(int accountNumber, decimal amount)
        {
            LogAuditEvent($"Account#{accountNumber}", $"Deposit: {amount:C}", AuditLevel.Info);
        }
        
        /// <summary>
        /// Log withdrawal transaction
        /// </summary>
        public void LogWithdrawal(int accountNumber, decimal amount)
        {
            LogAuditEvent($"Account#{accountNumber}", $"Withdrawal: {amount:C}", AuditLevel.Info);
        }
        
        /// <summary>
        /// Log transfer transaction
        /// </summary>
        public void LogTransfer(int fromAccount, int toAccount, decimal amount)
        {
            LogAuditEvent($"Account#{fromAccount}", $"Transfer to #{toAccount}: {amount:C}", AuditLevel.Warning);
        }
        
        /// <summary>
        /// Log failed transaction attempt
        /// </summary>
        public void LogFailedTransaction(string accountNumber, string reason)
        {
            LogAuditEvent($"Account#{accountNumber}", $"Transaction Failed: {reason}", AuditLevel.Error);
        }
        
        /// <summary>
        /// Flush buffered logs to file
        /// </summary>
        public void FlushLogs()
        {
            lock (_lockObject)
            {
                if (_logBuffer.Count == 0)
                    return;
                
                try
                {
                    File.AppendAllLines(_auditLogFilePath, _logBuffer);
                    _logBuffer.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error writing to audit log file: {ex.Message}");
                }
            }
        }
        
        private ConsoleColor GetAuditColor(AuditLevel level)
        {
            return level switch
            {
                AuditLevel.Info => ConsoleColor.Green,
                AuditLevel.Warning => ConsoleColor.Yellow,
                AuditLevel.Error => ConsoleColor.Red,
                AuditLevel.Critical => ConsoleColor.DarkRed,
                _ => ConsoleColor.White
            };
        }
        
        /// <summary>
        /// Shutdown and flush all logs
        /// </summary>
        public void Shutdown()
        {
            FlushLogs();
            LogAuditEvent("SYSTEM", "BankingAuditLogger shutting down", AuditLevel.Info);
            FlushLogs();
        }
    }
    
    /// <summary>
    /// Audit log levels for banking compliance
    /// </summary>
    public enum AuditLevel
    {
        Info,
        Warning,
        Error,
        Critical
    }
}

