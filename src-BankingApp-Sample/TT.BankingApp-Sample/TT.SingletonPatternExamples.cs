using System;
using System.Threading.Tasks;

namespace BankingAppSample
{
    /// <summary>
    /// TT: Code examples demonstrating Singleton Pattern usage in banking
    /// This file contains practical usage examples - not meant to be run directly
    /// </summary>
    public class SingletonPatternExamples
    {
        #region Example 1: Basic Singleton Usage
        
        /// <summary>
        /// Example 1: Basic usage of BankingService singleton
        /// All clients access the same instance throughout application lifetime
        /// </summary>
        public void Example1_BasicUsage()
        {
            // Get the singleton instance
            var bankingService = BankingService.Instance;
            
            // Create an account
            var account = bankingService.CreateAccount("Ajay N", 10000);
            
            // Perform transactions
            bankingService.Deposit(account.AccountNumber, 500);
            bankingService.Withdraw(account.AccountNumber, 200);
            
            // Get balance
            decimal balance = bankingService.GetBalance(account.AccountNumber);
            Console.WriteLine($"Current balance: {balance:C}");
            
            // All references to BankingService.Instance return the SAME instance
            var sameInstance = BankingService.Instance;
            Console.WriteLine($"Same instance? {ReferenceEquals(bankingService, sameInstance)}"); // True
        }
        
        #endregion
        
        #region Example 2: Audit Logging with Singleton
        
        /// <summary>
        /// Example 2: Using AuditLogger singleton for centralized logging
        /// All banking operations are logged through a single logger instance
        /// </summary>
        public void Example2_AuditLogging()
        {
            var bankingService = BankingService.Instance;
            var auditLogger = BankingAuditLogger.Instance;
            
            var account = bankingService.CreateAccount("Sumit S", 5000);
            
            // Log account creation
            auditLogger.LogAccountCreation(account.AccountNumber, account.AccountHolderName);
            
            // Perform and log transactions
            bankingService.Deposit(account.AccountNumber, 1000);
            auditLogger.LogDeposit(account.AccountNumber, 1000);
            
            bankingService.Withdraw(account.AccountNumber, 500);
            auditLogger.LogWithdrawal(account.AccountNumber, 500);
            
            // Logs are written to a single audit file
            auditLogger.FlushLogs();
        }
        
        #endregion
        
        #region Example 3: Thread-Safe Operations
        
        /// <summary>
        /// Example 3: Thread-safe concurrent banking operations
        /// Multiple threads can safely access the singleton simultaneously
        /// </summary>
        public void Example3_ThreadSafeOperations()
        {
            var bankingService = BankingService.Instance;
            var account = bankingService.CreateAccount("Concurrent User", 10000);
            
            // Simulate multiple concurrent transactions
            Parallel.Invoke(
                () => bankingService.Deposit(account.AccountNumber, 100),
                () => bankingService.Deposit(account.AccountNumber, 200),
                () => bankingService.Withdraw(account.AccountNumber, 150),
                () => bankingService.Deposit(account.AccountNumber, 300)
            );
            
            // All threads safely access the same singleton instance
            decimal finalBalance = bankingService.GetBalance(account.AccountNumber);
            Console.WriteLine($"Final balance after concurrent transactions: {finalBalance:C}");
        }
        
        #endregion
        
        #region Example 4: Multiple Clients Same Instance
        
        /// <summary>
        /// Example 4: Multiple application clients sharing single instance
        /// ATM, Online Banking, and Mobile App all use the same banking service
        /// </summary>
        public void Example4_MultipleClients()
        {
            // Simulate different clients
            var atmClient = BankingService.Instance;
            var onlineBankingClient = BankingService.Instance;
            var mobileBankingClient = BankingService.Instance;
            
            // Verify they're all the same instance
            Console.WriteLine($"ATM and Online are same: {ReferenceEquals(atmClient, onlineBankingClient)}");
            Console.WriteLine($"Mobile and ATM are same: {ReferenceEquals(mobileBankingClient, atmClient)}");
            
            var account = atmClient.CreateAccount("Multi-Channel User", 5000);
            
            // Different clients operating on the same account
            atmClient.Deposit(account.AccountNumber, 500);
            onlineBankingClient.Withdraw(account.AccountNumber, 200);
            mobileBankingClient.Transfer(account.AccountNumber, 123456, 100);
            
            // Balance is consistent across all clients
            decimal atmBalance = atmClient.GetBalance(account.AccountNumber);
            decimal onlineBalance = onlineBankingClient.GetBalance(account.AccountNumber);
            decimal mobileBalance = mobileBankingClient.GetBalance(account.AccountNumber);
            
            Console.WriteLine($"ATM Balance: {atmBalance:C}");
            Console.WriteLine($"Online Balance: {onlineBalance:C}");
            Console.WriteLine($"Mobile Balance: {mobileBalance:C}");
            Console.WriteLine($"All balances match: {atmBalance == onlineBalance && onlineBalance == mobileBalance}");
        }
        
        #endregion
        
        #region Example 5: Statistics and Reporting
        
        /// <summary>
        /// Example 5: Banking statistics from singleton
        /// Centralized statistics tracking across all banking operations
        /// </summary>
        public void Example5_BankingStatistics()
        {
            var bankingService = BankingService.Instance;
            
            // Create multiple accounts
            var account1 = bankingService.CreateAccount("Customer A", 10000);
            var account2 = bankingService.CreateAccount("Customer B", 5000);
            var account3 = bankingService.CreateAccount("Customer C", 8000);
            
            // Perform various transactions
            bankingService.Deposit(account1.AccountNumber, 1000);
            bankingService.Withdraw(account2.AccountNumber, 500);
            bankingService.Transfer(account1.AccountNumber, account3.AccountNumber, 200);
            bankingService.Deposit(account3.AccountNumber, 1500);
            
            // Get consolidated statistics
            var stats = bankingService.GetBankingStatistics();
            
            Console.WriteLine("=== Banking Statistics ===");
            Console.WriteLine($"Total Accounts: {stats.TotalAccounts}");
            Console.WriteLine($"Total Bank Balance: {stats.TotalBalance:C}");
            Console.WriteLine($"Total Transactions: {stats.TotalTransactions}");
        }
        
        #endregion
        
        #region Example 6: Failure Handling with Audit Logger
        
        /// <summary>
        /// Example 6: Logging failed transactions for audit compliance
        /// All failed attempts are logged for regulatory compliance
        /// </summary>
        public void Example6_FailureHandling()
        {
            var bankingService = BankingService.Instance;
            var auditLogger = BankingAuditLogger.Instance;
            
            var account = bankingService.CreateAccount("Security User", 1000);
            
            // Attempt valid withdrawal
            bool success1 = bankingService.Withdraw(account.AccountNumber, 500);
            if (success1)
                auditLogger.LogWithdrawal(account.AccountNumber, 500);
            else
                auditLogger.LogFailedTransaction(account.AccountNumber.ToString(), "Insufficient balance");
            
            // Attempt invalid withdrawal (should fail)
            bool success2 = bankingService.Withdraw(account.AccountNumber, 1000);
            if (success2)
                auditLogger.LogWithdrawal(account.AccountNumber, 1000);
            else
                auditLogger.LogFailedTransaction(account.AccountNumber.ToString(), "Insufficient balance");
            
            // Attempt invalid deposit (negative amount)
            bool success3 = bankingService.Deposit(account.AccountNumber, -100);
            if (success3)
                auditLogger.LogDeposit(account.AccountNumber, -100);
            else
                auditLogger.LogFailedTransaction(account.AccountNumber.ToString(), "Invalid amount");
            
            auditLogger.FlushLogs();
        }
        
        #endregion
        
        #region Example 7: Singleton Pattern Verification
        
        /// <summary>
        /// Example 7: Verify singleton instance is truly single
        /// Demonstrates that only one instance exists despite multiple access attempts
        /// </summary>
        public void Example7_VerifySingleton()
        {
            // Get multiple references
            var service1 = BankingService.Instance;
            var service2 = BankingService.Instance;
            var service3 = BankingService.Instance;
            
            var logger1 = BankingAuditLogger.Instance;
            var logger2 = BankingAuditLogger.Instance;
            var logger3 = BankingAuditLogger.Instance;
            
            // Check hash codes and references
            Console.WriteLine("BankingService Verification");
            Console.WriteLine($"Service1 Hash: {service1.GetHashCode()}");
            Console.WriteLine($"Service2 Hash: {service2.GetHashCode()}");
            Console.WriteLine($"Service3 Hash: {service3.GetHashCode()}");
            Console.WriteLine($"All same reference? " +
                            $"{ReferenceEquals(service1, service2) && ReferenceEquals(service2, service3)}");
            
            Console.WriteLine("\nAuditLogger Verification");
            Console.WriteLine($"Logger1 Hash: {logger1.GetHashCode()}");
            Console.WriteLine($"Logger2 Hash: {logger2.GetHashCode()}");
            Console.WriteLine($"Logger3 Hash: {logger3.GetHashCode()}");
            Console.WriteLine($"All same reference? " +
                            $"{ReferenceEquals(logger1, logger2) && ReferenceEquals(logger2, logger3)}");
        }
        
        #endregion
    }
}

