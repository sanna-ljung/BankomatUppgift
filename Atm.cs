using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankomatUppgift
{
    internal class Atm
    {
        private Bank bank;

        public Atm(Bank bank)
        {
            this.bank = bank;
        }

        public void ShowMainMenu()
        {
            Console.WriteLine("Välkommen till Din Bank. \nVälj vad du vill göra:");
            Console.WriteLine("*************************");
            Console.WriteLine("1. Insättning");
            Console.WriteLine("2. Uttag");
            Console.WriteLine("3. Visa saldo");
            Console.WriteLine("4. Lista alla kontonummer och saldon");
            Console.WriteLine("5. Avsluta programmet");
            Console.WriteLine("*************************");
            Console.WriteLine("Ange val:");
            while (true)
            {
                HandleMainMenuInput();
            }
        }
        public void HandleMainMenuInput()
        {
            string? userInput = Console.ReadLine();

            if (string.IsNullOrEmpty(userInput) || !int.TryParse(userInput, out int userChoice))
            {
                Console.WriteLine("Endast siffror tillåtna. Försök igen.");
            }
            else
            {
                switch (userChoice)
                {
                    case 1:
                        ShowDepositMenu();
                        break;
                    case 2:
                        ShowWithdrawalMenu();
                        break;
                    case 3:
                        ShowBalanceMenu();
                        break;
                    case 4:
                        List<Account> accounts = bank.GetAllAccounts();
                        ShowAllAccounts(accounts);
                        break;
                    case 5:
                        Console.WriteLine("Tack och välkommen åter.");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Ogiltigt val. Försök igen");
                        ShowMainMenu();
                        break;
                }
            }
            ShowMainMenu();
        }
        public void ShowDepositMenu()
        {
            Console.WriteLine("Ange kontonummer 1-10:");
            string? accountNumber = Console.ReadLine();
            Console.WriteLine("Ange belopp för insättning: ");
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int deposit))
            {
                bank.Deposit(accountNumber, deposit);
            }
            else
            {
                Console.WriteLine("Ogiltigt belopp. Försök igen.");
            }
        }
        public void ShowWithdrawalMenu()
        {
            Console.WriteLine("Ange kontonummer 1-10:");
            string? accountNumber = Console.ReadLine();
            Console.WriteLine("Ange belopp för uttag: ");
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int withdrawal))
            {
                bank.Withdrawal(accountNumber, withdrawal);
            }
            else
            {
                Console.WriteLine("Ogiltigt belopp. Försök igen.");
            }
        }
        public void ShowBalanceMenu()
        {
            Console.WriteLine("Ange kontonummer: ");
            string? accountNumber = Console.ReadLine();
            if (string.IsNullOrEmpty(accountNumber))
            {
                Console.WriteLine("Endast siffror tillåtna. Försök igen.");
            }
            else
            {
                var account = bank.GetAccount(accountNumber);
                Console.WriteLine($"Konto nr {account.AccountNumber} har saldo : {account.Balance}");
            }
        }
        public void ShowAllAccounts(List<Account> accounts)
        {
            Console.WriteLine("Följande konton finns:");
            foreach (Account account in accounts)
            {
                Console.WriteLine(account.AccountNumber + ", " + account.Balance);
            }
            ShowMainMenu();
        }
    }
}
