using System;

namespace Bank_Account_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();

            bank.CreateAccount("savings", "001", "Alice");
            bank.CreateAccount("current", "002", "Bob");

            BankAccount aliceAccount = bank.FindAccount("001");
            BankAccount bobAccount = bank.FindAccount("002");

            if (aliceAccount != null)
            {
                aliceAccount.Deposit(1500);
                aliceAccount.Withdraw(500);
                aliceAccount.DisplayBalance();
            }

            if (bobAccount != null)
            {
                bobAccount.Deposit(2000);
                bobAccount.Withdraw(1500);
                bobAccount.DisplayBalance();
            }
        }
    }
}
