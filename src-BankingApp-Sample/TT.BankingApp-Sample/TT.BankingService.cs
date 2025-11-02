using System;
using System.Collections.Generic;
using System.Threading;

namespace BankingAppSample
{
    /// <summary>
    /// TT: Banking Service using Singleton Pattern - Manages all banking operations
    /// Thread-safe implementation using Lazy<T> for banking applications
    /// </summary>
    public class BankingService
    {
        private static readonly Lazy<BankingService> _instance = 
            new Lazy<BankingService>(() => new BankingService(), isThreadSafe: true);
        
        private readonly object _lockObject = new object();
        private Dictionary<int, Account> _accounts;
        private int _totalTransactions;
        private decimal _bankBalance;
        
        private BankingService()
        {
            _accounts = new Dictionary<int, Account>();
            _totalTransactions = 0;
            _bankBalance = 0;
            Console.WriteLine("BankingService singleton instance created");
        }
        
        public static BankingService Instance => _instance.Value;
        
        /// <summary>
        /// Create a new bank account
        /// </summary>
        public Account CreateAccount(string accountHolderName, decimal initialBalance = 0)
        {
            lock (_lockObject)
            {
                int accountNumber = GenerateAccountNumber();
                var account = new Account
                {
                    AccountNumber = accountNumber,
                    AccountHolderName = accountHolderName,
                    Balance = initialBalance,
                    CreatedDate = DateTime.Now
                };
                
                _accounts[accountNumber] = account;
                _bankBalance += initialBalance;
                _totalTransactions++;
                
                Console.WriteLine($"Account created: {accountNumber} for {accountHolderName} with balance {initialBalance:C}");
                return account;
            }
        }
        
        /// <summary>
        /// Deposit money into an account
        /// </summary>
        public bool Deposit(int accountNumber, decimal amount)
        {
            lock (_lockObject)
            {
                if (!_accounts.ContainsKey(accountNumber))
                {
                    Console.WriteLine($"Account {accountNumber} not found");
                    return false;
                }
                
                if (amount <= 0)
                {
                    Console.WriteLine("Deposit amount must be positive");
                    return false;
                }
                
                var account = _accounts[accountNumber];
                account.Balance += amount;
                account.TransactionHistory.Add(new Transaction
                {
                    AccountNumber = accountNumber,
                    TransactionType = "Deposit",
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    BalanceAfter = account.Balance
                });
                
                _bankBalance += amount;
                _totalTransactions++;
                
                Console.WriteLine($"Deposited {amount:C} to account {accountNumber}. New balance: {account.Balance:C}");
                return true;
            }
        }
        
        /// <summary>
        /// Withdraw money from an account
        /// </summary>
        public bool Withdraw(int accountNumber, decimal amount)
        {
            lock (_lockObject)
            {
                if (!_accounts.ContainsKey(accountNumber))
                {
                    Console.WriteLine($"Account {accountNumber} not found");
                    return false;
                }
                
                if (amount <= 0)
                {
                    Console.WriteLine("Withdrawal amount must be positive");
                    return false;
                }
                
                var account = _accounts[accountNumber];
                
                if (account.Balance < amount)
                {
                    Console.WriteLine($"Insufficient balance. Available: {account.Balance:C}");
                    return false;
                }
                
                account.Balance -= amount;
                account.TransactionHistory.Add(new Transaction
                {
                    AccountNumber = accountNumber,
                    TransactionType = "Withdrawal",
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    BalanceAfter = account.Balance
                });
                
                _bankBalance -= amount;
                _totalTransactions++;
                
                Console.WriteLine($"Withdrew {amount:C} from account {accountNumber}. New balance: {account.Balance:C}");
                return true;
            }
        }
        
        /// <summary>
        /// Transfer money between two accounts
        /// </summary>
        public bool Transfer(int fromAccountNumber, int toAccountNumber, decimal amount)
        {
            lock (_lockObject)
            {
                if (!_accounts.ContainsKey(fromAccountNumber))
                {
                    Console.WriteLine($"From account {fromAccountNumber} not found");
                    return false;
                }
                
                if (!_accounts.ContainsKey(toAccountNumber))
                {
                    Console.WriteLine($"To account {toAccountNumber} not found");
                    return false;
                }
                
                if (amount <= 0)
                {
                    Console.WriteLine("Transfer amount must be positive");
                    return false;
                }
                
                var fromAccount = _accounts[fromAccountNumber];
                
                if (fromAccount.Balance < amount)
                {
                    Console.WriteLine($"Insufficient balance for transfer. Available: {fromAccount.Balance:C}");
                    return false;
                }
                
                // Perform transfer
                fromAccount.Balance -= amount;
                fromAccount.TransactionHistory.Add(new Transaction
                {
                    AccountNumber = fromAccountNumber,
                    TransactionType = "Transfer Out",
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    BalanceAfter = fromAccount.Balance
                });
                
                var toAccount = _accounts[toAccountNumber];
                toAccount.Balance += amount;
                toAccount.TransactionHistory.Add(new Transaction
                {
                    AccountNumber = toAccountNumber,
                    TransactionType = "Transfer In",
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    BalanceAfter = toAccount.Balance
                });
                
                _totalTransactions++;
                
                Console.WriteLine($"Transferred {amount:C} from account {fromAccountNumber} to {toAccountNumber}");
                return true;
            }
        }
        
        /// <summary>
        /// Get account balance
        /// </summary>
        public decimal GetBalance(int accountNumber)
        {
            if (_accounts.ContainsKey(accountNumber))
            {
                return _accounts[accountNumber].Balance;
            }
            return -1;
        }
        
        /// <summary>
        /// Get account details
        /// </summary>
        public Account? GetAccount(int accountNumber)
        {
            if (_accounts.ContainsKey(accountNumber))
            {
                return _accounts[accountNumber];
            }
            return null;
        }
        
        /// <summary>
        /// Get all accounts
        /// </summary>
        public Dictionary<int, Account> GetAllAccounts()
        {
            return new Dictionary<int, Account>(_accounts);
        }
        
        /// <summary>
        /// Get transaction history for an account
        /// </summary>
        public List<Transaction> GetTransactionHistory(int accountNumber)
        {
            if (_accounts.ContainsKey(accountNumber))
            {
                return new List<Transaction>(_accounts[accountNumber].TransactionHistory);
            }
            return new List<Transaction>();
        }
        
        /// <summary>
        /// Get bank statistics
        /// </summary>
        public BankingStatistics GetBankingStatistics()
        {
            lock (_lockObject)
            {
                return new BankingStatistics
                {
                    TotalAccounts = _accounts.Count,
                    TotalBalance = _bankBalance,
                    TotalTransactions = _totalTransactions
                };
            }
        }
        
        /// <summary>
        /// Generate unique account number
        /// </summary>
        private int GenerateAccountNumber()
        {
            Random random = new Random();
            int accountNumber;
            do
            {
                accountNumber = random.Next(100000, 999999);
            } while (_accounts.ContainsKey(accountNumber));
            
            return accountNumber;
        }
    }
    
    /// <summary>
    /// Bank Account model
    /// </summary>
    public class Account
    {
        public int AccountNumber { get; set; }
        public string AccountHolderName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<Transaction> TransactionHistory { get; set; } = new List<Transaction>();
    }
    
    /// <summary>
    /// Transaction model
    /// </summary>
    public class Transaction
    {
        public int AccountNumber { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal BalanceAfter { get; set; }
    }
    
    /// <summary>
    /// Banking statistics model
    /// </summary>
    public class BankingStatistics
    {
        public int TotalAccounts { get; set; }
        public decimal TotalBalance { get; set; }
        public int TotalTransactions { get; set; }
    }
}

