using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TT.SingletonPattern
{
    /// <summary>
    /// TT: Real-world application: Configuration Manager using Singleton Pattern
    /// Manages application settings and configuration throughout the application lifecycle
    /// </summary>
    public class ConfigurationManager
    {
        private static readonly Lazy<ConfigurationManager> _instance = 
            new Lazy<ConfigurationManager>(() => new ConfigurationManager(), isThreadSafe: true);
        
        private Dictionary<string, string> _settings;
        private string _configFilePath;
        
        private ConfigurationManager()
        {
            _settings = new Dictionary<string, string>();
            _configFilePath = "appsettings.json";
            LoadConfiguration();
            Console.WriteLine("ConfigurationManager initialized");
        }
        
        public static ConfigurationManager Instance => _instance.Value;
        
        /// <summary>
        /// Load configuration from file or initialize with defaults
        /// </summary>
        private void LoadConfiguration()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    var json = File.ReadAllText(_configFilePath);
                    _settings = JsonSerializer.Deserialize<Dictionary<string, string>>(json) 
                        ?? new Dictionary<string, string>();
                    Console.WriteLine($"Configuration loaded from {_configFilePath}");
                }
                else
                {
                    // Set default values
                    SetDefaultConfiguration();
                    SaveConfiguration();
                    Console.WriteLine("Default configuration created");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading configuration: {ex.Message}");
                SetDefaultConfiguration();
            }
        }
        
        private void SetDefaultConfiguration()
        {
            _settings["DatabaseConnectionString"] = "Server=localhost;Database=MyApp;Integrated Security=True;";
            _settings["ApiBaseUrl"] = "https://api.tt.com";
            _settings["LogLevel"] = "Information";
            _settings["MaxRetryAttempts"] = "3";
            _settings["CacheTimeout"] = "300"; // seconds
            _settings["Environment"] = "Development";
        }
        
        /// <summary>
        /// Get configuration value by key
        /// </summary>
        public string GetSetting(string key)
        {
            return _settings.ContainsKey(key) ? _settings[key] : string.Empty;
        }
        
        /// <summary>
        /// Set or update configuration value
        /// </summary>
        public void SetSetting(string key, string value)
        {
            _settings[key] = value;
            SaveConfiguration();
        }
        
        /// <summary>
        /// Save configuration to file
        /// </summary>
        private void SaveConfiguration()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_settings, options);
                File.WriteAllText(_configFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving configuration: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Get all settings
        /// </summary>
        public Dictionary<string, string> GetAllSettings()
        {
            return new Dictionary<string, string>(_settings);
        }
        
        /// <summary>
        /// Display all configuration settings
        /// </summary>
        public void DisplayAllSettings()
        {
            Console.WriteLine("\n=== Current Configuration ===");
            foreach (var setting in _settings)
            {
                Console.WriteLine($"  {setting.Key}: {setting.Value}");
            }
            Console.WriteLine("=============================\n");
        }
    }
}

