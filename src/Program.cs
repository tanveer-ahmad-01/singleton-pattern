using System;
using System.Threading;
using System.Threading.Tasks;
using tt.SingletonPattern;
using TT.SingletonPattern;

namespace TT.SingletonPattern
{
    /// <summary>
    /// TT
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Singleton Programming Demo";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Singleton Pattern Demonstration in C#");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkBlue;

            Console.WriteLine("PART 1: Basic Singleton Implementations");
            Console.WriteLine("Press enter to Continue");
            Console.ReadLine();
            // Basic Singleton
            Console.WriteLine("1. Basic Singleton (NOT Thread-Safe):");
            var basic1 = BasicSingleton.GetInstance();
            var basic2 = BasicSingleton.GetInstance();
            basic1.DoWork();
            basic2.DoWork();
            Console.WriteLine($"   Same instance? {ReferenceEquals(basic1, basic2)}\n");
            Console.ResetColor();
            // Thread-Safe Singleton
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("2. Thread-Safe Singleton (Double Check Locking):");
            Console.WriteLine("Press enter to Continue");
            Console.ReadLine();

            var safe1 = ThreadSafeSingleton.GetInstance();
            var safe2 = ThreadSafeSingleton.GetInstance();
            safe1.DoWork();
            safe2.DoWork();
            Console.WriteLine($"   Same instance? {ReferenceEquals(safe1, safe2)}\n");
            Console.ResetColor();
            // Lazy Singleton (Recommended)
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("3. Lazy Singleton (Recommended: Using Lazy<T>):");
            Console.WriteLine("Press enter to Continue");
            Console.ReadLine();

            var lazy1 = LazySingleton.GetInstance();
            var lazy2 = LazySingleton.GetInstance();
            lazy1.DoWork();
            lazy2.DoWork();
            Console.WriteLine($"   Same instance? {ReferenceEquals(lazy1, lazy2)}\n");
           
            // PART 2: Thread Safety Test
            Console.WriteLine("PART 2: Thread Safety Demonstration");
            Console.WriteLine("Press enter to Continue");
            Console.ReadLine();
            TestThreadSafety();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            // PART 3: Real-World Application Examples
            Console.WriteLine("PART 3: Real-World Application - Configuration Manager");
            Console.WriteLine("Press enter to Continue");
            Console.ReadLine();
            DemonstrateConfigurationManager();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            // PART 4: Real-World Application - Logger
            Console.WriteLine("PART 4: Real-World Application - Logger");
            
            DemonstrateLogger();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            // PART 5: Integrated Application Service
            Console.WriteLine("PART 5: Integrated Application Service");
            Console.WriteLine("Press enter to Continue");
            Console.ReadLine();
            DemonstrateApplicationService();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.ResetColor();
            // PART 6: Verify Singleton Across Different Contexts
            Console.WriteLine("PART 6: Verifying Singleton Pattern Across Contexts");
            Console.WriteLine("Press enter to Continue");
            Console.ReadLine();
            VerifySingletonInstances();
            Console.WriteLine("Press enter to Continue");
            Console.ReadLine();
             Console.WriteLine("Demonstration Completed Successfully!");
            Console.ResetColor();
            Console.ForegroundColor= ConsoleColor.Yellow;
            Console.WriteLine("Thanks for running program...");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
        
        static void TestThreadSafety()
        {
            Console.WriteLine("Testing thread safety with 10 concurrent threads...\n");
            
            ThreadSafeSingleton[] instances = new ThreadSafeSingleton[10];
            var threads = new Thread[10];
            
            for (int i = 0; i < 10; i++)
            {
                int index = i;
                threads[i] = new Thread(() =>
                {
                    instances[index] = ThreadSafeSingleton.GetInstance();
                });
            }
            
            foreach (var thread in threads)
            {
                thread.Start();
            }
            
            foreach (var thread in threads)
            {
                thread.Join();
            }
            
            bool allSame = true;
            for (int i = 1; i < instances.Length; i++)
            {
                if (!ReferenceEquals(instances[0], instances[i]))
                {
                    allSame = false;
                    break;
                }
            }
            
            Console.WriteLine($"All threads got the same instance: {allSame}");
            Console.WriteLine($"Instance hash codes:");
            for (int i = 0; i < instances.Length; i++)
            {
                Console.WriteLine($"  Thread {i}: {instances[i].GetHashCode()}");
            }
        }
        
        static void DemonstrateConfigurationManager()
        {
            // Get configuration manager instance
            var config1 = ConfigurationManager.Instance;
            var config2 = ConfigurationManager.Instance;
            
            Console.WriteLine($"Config instances are same: {ReferenceEquals(config1, config2)}");
            Console.WriteLine($"Config instance hash: {config1.GetHashCode()}\n");
            
            // Display current settings
            config1.DisplayAllSettings();
            
            // Update a setting
            Console.WriteLine("Updating configuration...");
            config1.SetSetting("LogLevel", "Debug");
            config1.SetSetting("Environment", "Production");
            
            // Verify change is reflected in second instance (same instance)
            Console.WriteLine($"LogLevel from config2: {config2.GetSetting("LogLevel")}");
            Console.WriteLine($"Environment from config2: {config2.GetSetting("Environment")}\n");
        }
        
        static void DemonstrateLogger()
        {
            var logger1 = ApplicationLogger.Instance;
            var logger2 = ApplicationLogger.Instance;
            
            Console.WriteLine($"Logger instances are same: {ReferenceEquals(logger1, logger2)}");
            Console.WriteLine($"Logger instance hash: {logger1.GetHashCode()}\n");
            
            // Log messages from different "parts" of the application
            logger1.Info("Application started");
            logger2.Debug("Debugging some process");
            logger1.Warning("This is a warning message");
            logger2.Error("An error occurred in module X");
            logger1.Info("Processing user request");
            logger2.Critical("Critical system failure!");
            
            // Flush remaining logs
            logger1.FlushLogs();
            
            Console.WriteLine("\nAll logs written to file: logs/app_*.log");
        }
        
        static void DemonstrateApplicationService()
        {
            var service = new ApplicationService();
            service.Start();
            
            Console.WriteLine("\nCreating another service instance (to show Singleton works)...");
            var service2 = new ApplicationService();
            
            // Both services use the same Singleton instances
            Console.WriteLine($"Service 1 and Service 2 use same logger: " +
                            $"{ReferenceEquals(ApplicationLogger.Instance, ApplicationLogger.Instance)}");
            Console.WriteLine($"Service 1 and Service 2 use same config: " +
                            $"{ReferenceEquals(ConfigurationManager.Instance, ConfigurationManager.Instance)}");
            
            service.Stop();
        }
        
        static void VerifySingletonInstances()
        {
            Console.WriteLine("Verifying all Singleton instances are truly single:\n");
            
            var logger1 = ApplicationLogger.Instance;
            var logger2 = ApplicationLogger.Instance;
            
            var config1 = ConfigurationManager.Instance;
            var config2 = ConfigurationManager.Instance;
            
            var db1 = DatabaseConnectionManager.Instance;
            var db2 = DatabaseConnectionManager.Instance;
            
            Console.WriteLine($"Logger:   Instance1={logger1.GetHashCode()}, Instance2={logger2.GetHashCode()}, Same={ReferenceEquals(logger1, logger2)}");
            Console.WriteLine($"Config:   Instance1={config1.GetHashCode()}, Instance2={config2.GetHashCode()}, Same={ReferenceEquals(config1, config2)}");
            Console.WriteLine($"DB Mgr:   Instance1={db1.GetHashCode()}, Instance2={db2.GetHashCode()}, Same={ReferenceEquals(db1, db2)}");
        }
    }
}

