using MiniBankingSystem.Models;

namespace MiniBankingSystem.Interfaces
{
    public interface IAccountService
    {
        void Deposit(BankAccount account, decimal amount);
        void Withdraw(BankAccount account, decimal amount);
    }
}
