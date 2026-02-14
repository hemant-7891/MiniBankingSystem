namespace MiniBankingSystem.Models
{
    public class SavingsAccount(string accountNumber, string accountHolder, decimal interestRate) : BankAccount(accountNumber, accountHolder)
    {
        public decimal InterestRate { get; } = interestRate;

        public void ApplyInterest()
        {
            Deposit(InterestRate * Balance);
        }
    }
}
