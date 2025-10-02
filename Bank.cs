using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankomatUppgift
{
    internal class Bank
    {
        public string Name { get; set; } = "Din Bank";
        public List<Account> accounts = new List<Account>();
        private Atm atm;

        public Bank(string name)
        {
            CreateAccounts();
            this.Name = name;
            this.atm = new Atm(this);
            this.atm.ShowMainMenu();
        }
        public void CreateAccounts() 
        {
            for (int i = 1; i <= 10; i++) 
            {
                string accountNumber = i.ToString();
                var account = new Account(accountNumber, 10000);
                accounts.Add(account);
            }
        }

        public Account GetAccount(string accountNumber) 
        {
            foreach (var account in accounts) 
            {
                if (account.AccountNumber == accountNumber)
                    return account;
            }
            return null;
        }
        public void Deposit(string accountNumber, int amount) 
        {
            var account = GetAccount(accountNumber);
            if (account != null)
            {
                account.Deposit(amount);
            }
            else 
            {
                Console.WriteLine("Ogiltig inmatning, försök igen.");
            }
        }
        public void Withdrawal(string accountNumber, int amount) 
        {
            var account = GetAccount(accountNumber);
            if (account != null)
            {
                account.Withdraw(amount);
            }
            else 
            {
                Console.WriteLine("Ogiltig inmatning, försök igen.");
            }
        }
        public List<Account> GetAllAccounts()
        {
            return accounts;
        }
    }
}
