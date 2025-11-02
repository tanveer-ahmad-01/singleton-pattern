using System;
using System.Collections.Generic;
using System.IO;

namespace TT.SingletonPattern
{
    /// <summary>
    /// TT: Real-world application: Logger using Singleton Pattern
    /// Provides centralized logging throughout the application
    /// </summary>
    public enum LogLevel
    {
        Debug,
        Information,
        Warning,
        Error,
        Critical
    }
    
    public class ApplicationLogger
    {
        private static readonly Lazy<ApplicationLogger> _instance = 
            new Lazy<ApplicationLogger>(() => new ApplicationLogger(), isThreadSafe: true);
        
        private readonly object _lockObject = new object();
        private string _logFilePath;
        private List<string> _logBuffer;
        private LogLevel _minimumLogLevel;
        
        private ApplicationLogger()
        {
            _logFilePath = $"logs/app_{DateTime.Now:yyyyMMdd}.log";
            _logBuffer = new List<string>();
            _minimumLogLevel = LogLevel.Information;
            
            // Ensure log directory exists
            var logDir = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrEmpty(logDir) && !Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
            }
            
            Log(LogLevel.Information, "ApplicationLogger initialized");
            Console.WriteLine("ApplicationLogger singleton created");
        }
        
        public static ApplicationLogger Instance => _instance.Value;
        
        /// <summary>
        /// Set minimum log level to filter logs
        /// </summary>
        public void SetMinimumLogLevel(LogLevel level)
        {
            _minimumLogLevel = level;
            Log(LogLevel.Information, $"Minimum log level changed to: {level}");
        }
        
        /// <summary>
        /// Log a message with specified level
        /// </summary>
        public void Log(LogLevel level, string message)
        {
            if (level < _minimumLogLevel)
                return;
            
            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}";
            
            lock (_lockObject)
            {
                _logBuffer.Add(logEntry);
                
                // Flush to file immediately for important messages
                if (level >= LogLevel.Warning)
                {
                    FlushLogs();
                }
                // Or flush every 10 entries for performance
                else if (_logBuffer.Count >= 10)
                {
                    FlushLogs();
                }
            }
            
            // Also output to console with color coding
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = GetLogColor(level);
            Console.WriteLine($"LOG: {logEntry}");
            Console.ForegroundColor = originalColor;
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
                    File.AppendAllLines(_logFilePath, _logBuffer);
                    _logBuffer.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error writing to log file: {ex.Message}");
                }
            }
        }
        
        /// <summary>
        /// Convenience methods for different log levels
        /// </summary>
        public void Debug(string message) => Log(LogLevel.Debug, message);
        public void Info(string message) => Log(LogLevel.Information, message);
        public void Warning(string message) => Log(LogLevel.Warning, message);
        public void Error(string message) => Log(LogLevel.Error, message);
        public void Critical(string message) => Log(LogLevel.Critical, message);
        
        private ConsoleColor GetLogColor(LogLevel level)
        {
            return level switch
            {
                LogLevel.Debug => ConsoleColor.Gray,
                LogLevel.Information => ConsoleColor.White,
                LogLevel.Warning => ConsoleColor.Yellow,
                LogLevel.Error => ConsoleColor.Red,
                LogLevel.Critical => ConsoleColor.DarkRed,
                _ => ConsoleColor.White
            };
        }
        
        /// <summary>
        /// Ensure all logs are written before application exit
        /// </summary>
        public void Shutdown()
        {
            FlushLogs();
            Log(LogLevel.Information, "ApplicationLogger shutting down");
            FlushLogs();
        }
    }
}

