using MiniBankingSystem.Interfaces;
using MiniBankingSystem.Models;

namespace MiniBankingSystem.Services
{
    public class AccountService : IAccountService
    {
        public void Deposit(BankAccount account, decimal amount)
        {
            account.Deposit(amount);
            Console.WriteLine($"Deposited {amount}. Current balance: {account.Balance}");
        }

        public void Withdraw(BankAccount account, decimal amount)
        {
            account.Withdraw(amount);
            Console.WriteLine($"Withdrew {amount}. Current balance: {account.Balance}");
        }
    }
}
