using System;

namespace TT.SingletonPattern
{
    /// <summary>
    /// TT: Basic Singleton implementation (NOT thread-safe)
    /// This is a simple demonstration - use with caution in multi-threaded environments
    /// </summary>
    public class BasicSingleton
    {
        private static BasicSingleton? _instance;
        
        // Private constructor prevents instantiation from outside
        private BasicSingleton()
        {
            Console.WriteLine("BasicSingleton instance created");
        }
        
        // Public static method to get the instance
        public static BasicSingleton GetInstance()
        {
            if (_instance == null)
            {
                _instance = new BasicSingleton();
            }
            return _instance;
        }
        
        public void DoWork()
        {
            Console.WriteLine($"BasicSingleton is doing work. Instance Hash: {GetHashCode()}");
        }
    }
}

