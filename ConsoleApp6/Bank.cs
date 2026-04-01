using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Bank
    {
        public const string BankName = "CodeBank";
        public static int TotalAccounts;
        public static readonly DateTime CreatedDate;
        static Bank()
        {
            CreatedDate = DateTime.Now;
        }

        public static void ShowBankInfo()
        {
            Console.WriteLine(BankName);
            Console.WriteLine(TotalAccounts);
            Console.WriteLine(CreatedDate);
        }
    }
}
