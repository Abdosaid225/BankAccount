using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{

    class BankAccount
    {
        private readonly string accountNumber;

        private double balance;
        public double Balance
        {
            get => balance;
            set { if (value >= 0) balance = value; }
        }

        public string OwnerName { get; set; }

        public BankAccount(string AccNo, string name)
        {
            accountNumber = AccNo;
            OwnerName = name;

        }

        public BankAccount(string AccNo, string name, double initalBalance) : this(AccNo, name)
        {
            Balance = initalBalance;
        }

        public string AccountNumber => accountNumber;







    }

    public class Program
    {
        static void Main(string[] args)
        {

            var account1 = new BankAccount("abdelrhman", "Said", 1000);

            var account2 = new BankAccount("abdelrhmanStep2", "Said") { Balance = 500 };


            Console.WriteLine($"Account1: ({account1.AccountNumber}), Owner: ({account1.OwnerName}), Balance: ({account1.Balance})");
            Console.WriteLine($"Account1: ({account2.AccountNumber}), Owner: ({account2.OwnerName}), Balance: ({account2.Balance})");
        }
    }
}
