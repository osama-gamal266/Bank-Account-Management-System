using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account_Management_System
{
    // Inherited class (Inheritance + Polymorphism)
    public class SavingsAccount : BankAccount
    {
        private decimal withdrawalLimit = 1000;
        public SavingsAccount(string accountNumber, string ownerName)
        : base(accountNumber, ownerName) { }
        public override void Withdraw(decimal amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance.");
            }
            else if (amount > withdrawalLimit)
            {
                Console.WriteLine($"Cannot withdraw more than {withdrawalLimit} at a time.");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}. New Balance: {balance}");
            }
        }
    }
}
