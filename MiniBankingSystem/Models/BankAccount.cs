namespace MiniBankingSystem.Models
{
    public class BankAccount
    {
        private decimal _balance; //hidden field

        public string AccountNumber { get; }
        public string AccountHolder { get; }

        public decimal Balance => _balance; //read-only property

        public BankAccount(string accountNumber, string accountHolder)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            _balance = 0;
        }

        public void Deposit(decimal amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Deposit must be greater than 0");
            }

            _balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount > _balance)
            {
                throw new InvalidOperationException("Insufficient balance");
            }

            if (amount <= 0) {
                throw new ArgumentException("withdraw must be greater than 0");
            }

            _balance -= amount;
        }
    }
}
