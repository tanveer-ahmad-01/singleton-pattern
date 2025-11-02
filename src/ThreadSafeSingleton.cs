using System;
using System.Threading;

namespace tt.SingletonPattern
{
    /// <summary>
    /// Thread-safe Singleton using lock (Double-check locking pattern)
    /// Safe for multi-threaded environments
    /// </summary>
    public class ThreadSafeSingleton
    {
        private static ThreadSafeSingleton? _instance;
        private static readonly object _lock = new object();
        
        private ThreadSafeSingleton()
        {
            Console.WriteLine("ThreadSafeSingleton instance created");
        }
        
        public static ThreadSafeSingleton GetInstance()
        {
            // First check (outside lock for performance)
            if (_instance == null)
            {
                lock (_lock)
                {
                    // Second check (inside lock for thread safety)
                    if (_instance == null)
                    {
                        _instance = new ThreadSafeSingleton();
                    }
                }
            }
            return _instance;
        }
        
        public void DoWork()
        {
            Console.WriteLine($"ThreadSafeSingleton is doing work. Instance Hash: {GetHashCode()}");
        }
    }
}

