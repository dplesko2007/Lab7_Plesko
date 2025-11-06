using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_Plesko
{
    public class BankAccount
    {
        private decimal balance = 0m;
        public string AccountNumber;

        public BankAccount(string accountNumber)
        {
            this.AccountNumber = accountNumber;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Пополнение: {amount}. Текущий баланс: {balance}");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Снятие: {amount}. Остаток: {balance}");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }

        public void PrintBalance()
        {
            Console.WriteLine($"Текущий баланс: {balance} руб.");
        }
    }
}
