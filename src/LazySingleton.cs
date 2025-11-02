using System;

namespace TT.SingletonPattern
{
    /// <summary>
    /// TT: Thread-safe Singleton using Lazy<T> - Recommended approach in C#
    /// Lazy<T> provides thread-safe, on-demand initialization
    /// This is the most elegant and recommended way in modern C#
    /// </summary>
    public class LazySingleton
    {
        // Lazy initialization ensures thread-safety and lazy instantiation
        private static readonly Lazy<LazySingleton> _lazyInstance = 
            new Lazy<LazySingleton>(() => new LazySingleton(), isThreadSafe: true);
        
        private LazySingleton()
        {
            Console.WriteLine("LazySingleton instance created");
        }
        
        public static LazySingleton GetInstance()
        {
            return _lazyInstance.Value;
        }
        
        public void DoWork()
        {
            Console.WriteLine($"LazySingleton is doing work. Instance Hash: {GetHashCode()}");
        }
    }
}

