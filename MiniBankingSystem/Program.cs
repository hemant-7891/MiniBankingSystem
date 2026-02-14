using MiniBankingSystem.Models;
using MiniBankingSystem.Services;

var savings = new SavingsAccount("8075", "Hemant", 0.08m);

var accountService = new AccountService();

accountService.Deposit(savings, 1000);
savings.ApplyInterest();
accountService.Withdraw(savings, 200);

Console.ReadLine();