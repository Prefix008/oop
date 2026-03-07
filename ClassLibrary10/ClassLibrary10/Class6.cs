using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary10
{
    public class BankAccount : IInit
    {
        public string AccountNumber;
        public string OwnerName;
        public decimal Balance;

        public BankAccount()
        {
            AccountNumber = "0000000000";
            OwnerName = "Unknown";
            Balance = 0;
        }

        public void Show()
        {
            Console.WriteLine($"Банковский счет: {AccountNumber}");
            Console.WriteLine($"Владелец: {OwnerName}");
            Console.WriteLine($"Баланс: {Balance:C}");
        }

        public void Init()
        {
            Console.Write("Введите номер счета: ");
            AccountNumber = Console.ReadLine();
            Console.Write("Введите имя владельца: ");
            OwnerName = Console.ReadLine();
            Console.Write("Введите баланс: ");
            Balance = decimal.Parse(Console.ReadLine());
        }

        public void RandomInit()
        {
            Random rnd = new Random();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 10; i++)
                sb.Append(rnd.Next(0, 10));
            AccountNumber = sb.ToString();

            string[] names = { "Иванов", "Петров", "Сидорова" };
            OwnerName = names[rnd.Next(names.Length)];

            Balance = rnd.Next(1000, 100000);
        }
    }
}
