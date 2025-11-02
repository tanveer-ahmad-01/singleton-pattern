using System;
using System.Threading;
using BankingAppSample;

namespace BankingAppSample
{
    /// <summary>
    ///TT: Banking Application demonstrating Singleton Pattern
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Banking Application - Singleton Pattern Demo";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  Banking Application - Singleton Pattern Demonstration");
            Console.ResetColor();
            
            // PART 1: Demonstrate Singleton Banking Service
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("PART 1: Singleton Banking Service");
             Console.ResetColor();
            DemonstrateBankingService();
            
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
            
            // PART 2: Demonstrate Singleton Audit Logger
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nPART 2: Singleton Audit Logger");
            Console.ResetColor();
            DemonstrateAuditLogger();
            
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
            
            // PART 3: Thread Safety Test
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nPART 3: Thread Safety Test");
            Console.ResetColor();
            TestThreadSafety();
            
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
            
            // PART 4: Multiple Clients Accessing Banking Service
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nPART 4: Multiple Clients Scenario");
            Console.ResetColor();
            DemonstrateMultipleClients();
            
            // PART 5: Verify Singleton Instances
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nPART 5: Verify Singleton Instances");
            Console.ResetColor();
            VerifySingletonInstances();
            
            // Final summary
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  Banking Application Demonstration Completed!");
            Console.ResetColor();
            
            // Shutdown audit logger
            BankingAuditLogger.Instance.Shutdown();
            Console.WriteLine("Thanks for running...");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
        
        static void DemonstrateBankingService()
        {
            // Get banking service instance (Singleton)
            var bankingService = BankingService.Instance;
            var bankingService2 = BankingService.Instance;
            
            // Verify both variables point to the same instance
            Console.WriteLine($"BankingService instances are the same: " +
                            $"{ReferenceEquals(bankingService, bankingService2)}\n");
            
            // Create accounts
            Console.WriteLine("Creating accounts...");
            var account1 = bankingService.CreateAccount("Ajay N", 5000);
            var account2 = bankingService.CreateAccount("Sumit S", 3000);
            var account3 = bankingService.CreateAccount("Bob Johnson", 1000);
            
            Console.WriteLine("\nAll Accounts:");
            Console.WriteLine($"Account {account1.AccountNumber}: {account1.AccountHolderName} - {account1.Balance:C}");
            Console.WriteLine($"Account {account2.AccountNumber}: {account2.AccountHolderName} - {account2.Balance:C}");
            Console.WriteLine($"Account {account3.AccountNumber}: {account3.AccountHolderName} - {account3.Balance:C}");
            
            // Perform transactions
            Console.WriteLine("\nPerforming transactions...");
            bankingService.Deposit(account1.AccountNumber, 1000);
            bankingService.Withdraw(account2.AccountNumber, 500);
            bankingService.Transfer(account1.AccountNumber, account3.AccountNumber, 200);
            
            // Display updated balances
            Console.WriteLine("\nUpdated Account Balances:");
            Console.WriteLine($"Account {account1.AccountNumber}: {bankingService.GetBalance(account1.AccountNumber):C}");
            Console.WriteLine($"Account {account2.AccountNumber}: {bankingService.GetBalance(account2.AccountNumber):C}");
            Console.WriteLine($"Account {account3.AccountNumber}: {bankingService.GetBalance(account3.AccountNumber):C}");
            
            // Display statistics
            var stats = bankingService.GetBankingStatistics();
            Console.WriteLine("\nBank Statistics:");
            Console.WriteLine($"Total Accounts: {stats.TotalAccounts}");
            Console.WriteLine($"Total Balance: {stats.TotalBalance:C}");
            Console.WriteLine($"Total Transactions: {stats.TotalTransactions}");
        }
        
        static void DemonstrateAuditLogger()
        {
            var logger1 = BankingAuditLogger.Instance;
            var logger2 = BankingAuditLogger.Instance;
            
            Console.WriteLine($"AuditLogger instances are the same: " +
                            $"{ReferenceEquals(logger1, logger2)}\n");
            
            // Log various audit events
            logger1.LogAccountCreation(123456, "Ajay N");
            logger2.LogDeposit(123456, 1000);
            logger1.LogWithdrawal(123456, 500);
            logger2.LogTransfer(123456, 789012, 200);
            logger1.LogFailedTransaction("999999", "Account not found");
            
            logger2.FlushLogs();
        }
        
        static void TestThreadSafety()
        {
            Console.WriteLine("Testing thread safety with 5 concurrent threads...\n");
            
            var bankingService = BankingService.Instance;
            
            // Create a shared account for testing
            var testAccount = bankingService.CreateAccount("Thread Test User", 10000);
            
            Thread[] threads = new Thread[5];
            bool[] completed = new bool[5];
            
            for (int i = 0; i < 5; i++)
            {
                int threadIndex = i;
                threads[i] = new Thread(() =>
                {
                    // Each thread performs multiple transactions
                    for (int j = 0; j < 3; j++)
                    {
                        bankingService.Deposit(testAccount.AccountNumber, 100);
                        Thread.Sleep(10);
                        bankingService.Withdraw(testAccount.AccountNumber, 50);
                    }
                    completed[threadIndex] = true;
                });
            }
            
            // Start all threads
            foreach (var thread in threads)
            {
                thread.Start();
            }
            
            // Wait for all threads to complete
            foreach (var thread in threads)
            {
                thread.Join();
            }
            
            Console.WriteLine($"\nFinal balance: {bankingService.GetBalance(testAccount.AccountNumber):C}");
            Console.WriteLine("Expected: 10,000 + (3 deposits × 5 threads × 100) - (3 withdrawals × 5 threads × 50)");
            Console.WriteLine("Expected: 10,000 + 1,500 - 750 = 10,750");
        }
        
        static void DemonstrateMultipleClients()
        {
            Console.WriteLine("Simulating multiple banking clients accessing the same singleton service...\n");
            
            // Get singleton instances from different parts of the application
            var atmClient = BankingService.Instance;
            var onlineBankingClient = BankingService.Instance;
            var mobileBankingClient = BankingService.Instance;
            
            Console.WriteLine($"ATM Client and Online Banking Client use same instance: " +
                            $"{ReferenceEquals(atmClient, onlineBankingClient)}");
            Console.WriteLine($"Mobile Client and ATM Client use same instance: " +
                            $"{ReferenceEquals(mobileBankingClient, atmClient)}");
            
            // Create accounts from different clients
            var accountA = atmClient.CreateAccount("ATM User", 2000);
            var accountB = onlineBankingClient.CreateAccount("Online User", 1500);
            
            // Perform transactions from different clients
            atmClient.Deposit(accountA.AccountNumber, 300);
            onlineBankingClient.Withdraw(accountB.AccountNumber, 200);
            mobileBankingClient.Transfer(accountA.AccountNumber, accountB.AccountNumber, 100);
            
            Console.WriteLine("\nFinal balances from different clients:");
            Console.WriteLine($"ATM: Account {accountA.AccountNumber} balance: " +
                            $"{atmClient.GetBalance(accountA.AccountNumber):C}");
            Console.WriteLine($"Online: Account {accountB.AccountNumber} balance: " +
                            $"{onlineBankingClient.GetBalance(accountB.AccountNumber):C}");
            
            var stats = mobileBankingClient.GetBankingStatistics();
            Console.WriteLine($"\nTotal banking statistics: {stats.TotalAccounts} accounts, " +
                            $"{stats.TotalTransactions} transactions");
        }
        
        static void VerifySingletonInstances()
        {
            Console.WriteLine("Verifying all singleton instances are truly single:\n");
            
            var banking1 = BankingService.Instance;
            var banking2 = BankingService.Instance;
            
            var audit1 = BankingAuditLogger.Instance;
            var audit2 = BankingAuditLogger.Instance;
            
            Console.WriteLine($"BankingService:   Instance1={banking1.GetHashCode()}, " +
                            $"Instance2={banking2.GetHashCode()}, " +
                            $"Same={ReferenceEquals(banking1, banking2)}");
            Console.WriteLine($"AuditLogger:      Instance1={audit1.GetHashCode()}, " +
                            $"Instance2={audit2.GetHashCode()}, " +
                            $"Same={ReferenceEquals(audit1, audit2)}");
        }
    }
}

