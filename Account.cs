using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankomatUppgift
{
    internal class Account
    {
        public string AccountNumber { get; set; }
        public int Balance { get; set; }
        
        public Account(string accountNumber, int balance)
        {
            this.AccountNumber = accountNumber;
            this.Balance = balance;
        }

        public void Deposit(int amount) 
        {
            if (amount > 0)
            {
                this.Balance += amount;
                Console.WriteLine($"Insättning lyckades. Nytt saldo: {Balance}");
            }
            else 
            {
                Console.WriteLine("Ej giltig summa, insättning misslyckades. Försök igen.");
            }
        }
        public void Withdraw(int amount) 
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Uttag lyckades. Nytt saldo: {Balance}");
            }
            else if (amount >= Balance) 
            {
                Console.WriteLine("Otillräckligt saldo. Försök igen.");
            }
            else
            {
                Console.WriteLine("Ej giltig summa, uttag misslyckades. Försök igen.");
            }
        }
    }
}
