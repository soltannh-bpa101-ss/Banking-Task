
using ConsoleApp6;

Account account1 = new Account("Salam Salamov", 700);
Account account2 = new Account("Sagol Sagollu", 700);
Account account3 = new Account("Ehmed Hardadi", 700);
Account account4 = new Account("Mehrab Ehedov", 700);
Account account5 = new Account("Desl Ehedov", 700);


Console.WriteLine($"Hesab 1: {account1.AccountNumber}, Sahibi: {account1.OwnerName}, Balans: {account1.Balance}");
Console.WriteLine($"Hesab 2: {account2.AccountNumber}, Sahibi: {account2.OwnerName}, Balans: {account2.Balance}");
Console.WriteLine($"Hesab 3: {account3.AccountNumber}, Sahibi: {account3.OwnerName}, Balans: {account3.Balance}");
Console.WriteLine($"Hesab 4: {account4.AccountNumber}, Sahibi: {account4.OwnerName}, Balans: {account4.Balance}");
Console.WriteLine($"Hesab 5: {account5.AccountNumber}, Sahibi: {account5.OwnerName}, Balans: {account5.Balance}");

account1.Deposit(200);
account3.Deposit(500);
account4.Withdraw(100);
account5.Withdraw(10);
account2.Withdraw(300);
account2.Withdraw(2000);

Console.WriteLine($"Hesab 1: {account1.AccountNumber}, Sahibi: {account1.OwnerName}, Balans: {account1.Balance}");
Console.WriteLine($"Hesab 2: {account2.AccountNumber}, Sahibi: {account2.OwnerName}, Balans: {account2.Balance}");
Console.WriteLine($"Hesab 3: {account3.AccountNumber}, Sahibi: {account3.OwnerName}, Balans: {account3.Balance}");
Console.WriteLine($"Hesab 4: {account4.AccountNumber}, Sahibi: {account4.OwnerName}, Balans: {account4.Balance}");
Console.WriteLine($"Hesab 5: {account5.AccountNumber}, Sahibi: {account5.OwnerName}, Balans: {account5.Balance}");


Console.WriteLine("\n Umimu melumat");
Bank.ShowBankInfo();