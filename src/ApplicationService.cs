using System;
using System.Threading.Tasks;

namespace TT.SingletonPattern
{
    /// <summary>
    /// TT: Application Service demonstrating use of multiple Singleton instances
    /// This simulates a real application with various services
    /// </summary>
    public class ApplicationService
    {
        private readonly ApplicationLogger _logger;
        private readonly ConfigurationManager _config;
        private readonly DatabaseConnectionManager _dbManager;
        
        public ApplicationService()
        {
            // All services use Singleton pattern - same instance across application
            _logger = ApplicationLogger.Instance;
            _config = ConfigurationManager.Instance;
            _dbManager = DatabaseConnectionManager.Instance;
            
            _logger.Info("ApplicationService initialized");
        }
        
        public void Start()
        {
            _logger.Info("Application Starting");
            
            // Display configuration
            _logger.Info("Loading application configuration...");
            _config.DisplayAllSettings();
            
            // Simulate application operations
            ProcessUserRequest("User123", "GetProductDetails");
            ProcessUserRequest("User456", "UpdateInventory");
            ProcessUserRequest("User789", "GenerateReport");
            
            // Demonstrate database operations
            _logger.Info("Performing database operations...");
            _dbManager.ExecuteQuery("SELECT * FROM Products WHERE Active = 1");
            _dbManager.ExecuteQuery("UPDATE Inventory SET Quantity = Quantity - 1 WHERE ProductId = 123");
            
            _logger.Info($"Total database connections created: {_dbManager.GetTotalConnectionsCreated()}");
        }
        
        private void ProcessUserRequest(string userId, string action)
        {
            _logger.Info($"Processing request from {userId} for action: {action}");
            
            // Simulate processing time
            System.Threading.Thread.Sleep(100);
            
            _logger.Info($"Request completed successfully for {userId}");
        }
        
        public void Stop()
        {
            _logger.Info("Application Shutting Down");
            _logger.Shutdown();
        }
    }
}

