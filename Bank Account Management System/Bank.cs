using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account_Management_System
{
    // Bank class managing accounts 
    public class Bank
    {
        private List<BankAccount> accounts = new List<BankAccount>();
        public void CreateAccount(string type, string accountNumber, string ownerName)
        {
            BankAccount account;
            if (type.ToLower() == "savings")
                account = new SavingsAccount(accountNumber, ownerName);
            else if (type.ToLower() == "current")
                account = new CurrentAccount(accountNumber, ownerName);
            else
            {
                Console.WriteLine("Invalid account type.");
                return;
            }
            accounts.Add(account);
            Console.WriteLine($"{type} account created for {ownerName}.");
        }

        public BankAccount FindAccount(string accountNumber)
        {
            foreach (BankAccount acc in accounts)
            {
                if (acc.AccountNumber == accountNumber)
                {
                    return acc;
                }
            }
            return null;
        }
    }
}
