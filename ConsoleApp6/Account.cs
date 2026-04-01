using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Account
    {
        private string _ownerName;
        private double _balance;

        public readonly string AccountNumber;
        private static int AccountCounter = 2000;

        public string OwnerName
        {
            get { return _ownerName; }
            set { _ownerName = value; }
        }
        public int MyProperty { get; set; }

        public double Balance
        {
            get { return _balance; }
            set
            {
                if (value >= 0)
                {
                    _balance = value;
                }
            }
        }

        public Account(string ownerName, double Balance2)
        {
            OwnerName = ownerName;
            Balance = Balance2;
            AccountCounter++;
            AccountNumber = "ACC" + AccountCounter;
            Bank.TotalAccounts++;
        }

        public void Deposit(double amount)
        {
            if (amount >= 0)
            {
                Balance += amount;
                Console.WriteLine($" Balansiniz artirildi   Balance:{Balance}");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Emeliyyat yerine yetirildi  Balance: {Balance}");
            }
            else
            {
                Console.WriteLine($"Balansda kifayet qeder mebleg yoxdu {Balance}");
            }
        }
    }
}
