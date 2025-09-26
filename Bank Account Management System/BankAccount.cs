using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account_Management_System
{
    // Abstract class representing a Bank Account (Abstraction)
    public abstract class BankAccount
    {
        // Encapsulation: Private fields with public properties/methods
        private string accountNumber;
        private string ownerName;
        protected decimal balance;

        public string AccountNumber => accountNumber;
        public string OwnerName => ownerName;

        public BankAccount(string accountNumber, string ownerName)
        {
            this.accountNumber = accountNumber;
            this.ownerName = ownerName;
            balance = 0;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}. New Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive.");
            }
        }

        public virtual void DisplayBalance()
        {
            Console.WriteLine($"Balance for {OwnerName} (#{AccountNumber}): {balance}");
        }
        // Abstract method to be overridden by subclasses (Polymorphism)
        public abstract void Withdraw(decimal amount);
    }
}
