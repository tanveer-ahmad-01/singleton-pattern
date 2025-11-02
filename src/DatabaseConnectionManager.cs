using System;
using System.Data;
using TT.SingletonPattern;

namespace TT.SingletonPattern
{
    /// <summary>
    /// TT: Real-world application: Database Connection Manager using Singleton Pattern
    /// Manages database connections efficiently with connection pooling
    /// </summary>
    public class DatabaseConnectionManager
    {
        private static readonly Lazy<DatabaseConnectionManager> _instance = 
            new Lazy<DatabaseConnectionManager>(() => new DatabaseConnectionManager(), isThreadSafe: true);
        
        private string _connectionString;
        private int _connectionCount;
        private readonly object _lockObject = new object();
        
        private DatabaseConnectionManager()
        {
            // Get connection string from ConfigurationManager
            var config = ConfigurationManager.Instance;
            _connectionString = config.GetSetting("DatabaseConnectionString");
            
            if (string.IsNullOrEmpty(_connectionString))
            {
                _connectionString = "Server=localhost;Database=MyApp;Integrated Security=True;";
            }
            
            _connectionCount = 0;
            Console.WriteLine("DatabaseConnectionManager initialized");
        }
        
        public static DatabaseConnectionManager Instance => _instance.Value;
        
        /// <summary>
        /// Get a database connection
        /// </summary>
        public IDbConnection GetConnection()
        {
            lock (_lockObject)
            {
                _connectionCount++;
                Console.WriteLine($"Creating database connection #{_connectionCount}");
                
                return new MockConnection(_connectionString);
            }
        }
        
        /// <summary>
        /// Execute a query using the connection
        /// </summary>
        public void ExecuteQuery(string query)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    Console.WriteLine($"Executing query: {query}");
                    // In a real application, you would execute the command here
                    // command.ExecuteNonQuery() or command.ExecuteReader()
                }
            }
        }
        
        /// <summary>
        /// Get connection statistics
        /// </summary>
        public int GetTotalConnectionsCreated()
        {
            return _connectionCount;
        }
        
        /// <summary>
        /// Update connection string
        /// </summary>
        public void UpdateConnectionString(string connectionString)
        {
            lock (_lockObject)
            {
                _connectionString = connectionString;
                Console.WriteLine("Connection string updated");
            }
        }
    }
    
    /// <summary>
    /// Mock connection for demonstration purposes
    /// In real application, use actual database connection
    /// </summary>
    public class MockConnection : IDbConnection
    {
        private string _connectionString;
        
        public MockConnection(string connectionString)
        {
            _connectionString = connectionString;
        }
        
        public string ConnectionString 
        { 
            get => _connectionString; 
            set => _connectionString = value!; 
        }
        
        public int ConnectionTimeout => 30;
        public string Database => "MyApp";
        public ConnectionState State => ConnectionState.Open;
        
        public IDbTransaction BeginTransaction() => throw new NotImplementedException();
        public IDbTransaction BeginTransaction(IsolationLevel il) => throw new NotImplementedException();
        public void ChangeDatabase(string databaseName) => throw new NotImplementedException();
        public void Close() { }
        public IDbCommand CreateCommand() => new MockCommand();
        public void Open() => Console.WriteLine($"Mock connection opened: {_connectionString}");
        public void Dispose() { }
    }
    
    public class MockCommand : IDbCommand
    {
        public string CommandText { get; set; } = string.Empty;
        public int CommandTimeout { get; set; }
        public CommandType CommandType { get; set; }
        public IDbConnection? Connection { get; set; }
        public IDataParameterCollection Parameters => throw new NotImplementedException();
        public IDbTransaction? Transaction { get; set; }
        public UpdateRowSource UpdatedRowSource { get; set; }
        
        public void Cancel() { }
        public IDbDataParameter CreateParameter() => throw new NotImplementedException();
        public void Dispose() { }
        public int ExecuteNonQuery() => 0;
        public IDataReader ExecuteReader() => throw new NotImplementedException();
        public IDataReader ExecuteReader(CommandBehavior behavior) => throw new NotImplementedException();
        public object? ExecuteScalar() => null;
        public void Prepare() { }
    }
}

