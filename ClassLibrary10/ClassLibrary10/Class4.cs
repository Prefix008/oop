using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary10
{
    public class Check : Document
    {
        private string cashierName;
        private string storeName;
        private int checkNumber;

        public string CashierName
        {
            get => cashierName;
            set => cashierName = value;
        }

        public string StoreName
        {
            get => storeName;
            set => storeName = value;
        }

        public int CheckNumber
        {
            get => checkNumber;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Номер чека не может быть отрицательным");
                checkNumber = value;
            }
        }

        public Check() : base()
        {
            cashierName = "none";
            storeName = "none";
            checkNumber = 0;
        }

        public Check(string number, int amount, string cashierName1, string storeName1, int checkNumber1)
            : base(number, amount)
        {
            cashierName = cashierName1;
            storeName = storeName1;
            CheckNumber = checkNumber1;
        }

        public Check(Check chk) : base(chk)
        {
            cashierName = chk.cashierName;
            storeName = chk.storeName;
            checkNumber = chk.checkNumber;
        }

        public override void Show()
        {
            Console.WriteLine("ЧЕК");
            base.Show();
            Console.WriteLine($"Магазин: {storeName}");
            Console.WriteLine($"Кассир: {cashierName}");
            Console.WriteLine($"Номер чека: {checkNumber}");
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Введите имя кассира: ");
            CashierName = Console.ReadLine();
            Console.Write("Введите название магазина: ");
            StoreName = Console.ReadLine();
            Console.Write("Введите номер чека: ");
            if (Int32.TryParse(Console.ReadLine(), out int checkNum))
                CheckNumber = checkNum;
            else
                throw new ArgumentException("Нужно ввести целое число");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Random rnd = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            StringBuilder cashier1 = new StringBuilder(6);
            StringBuilder store1 = new StringBuilder(6);

            for (int i = 0; i < 6; i++)
            {
                cashier1.Append(chars[rnd.Next(chars.Length)]);
                store1.Append(chars[rnd.Next(chars.Length)]);
            }

            cashierName = cashier1.ToString();
            storeName = store1.ToString();
            checkNumber = rnd.Next(1000, 9999);
        }

        public override bool Equals(object obj)
        {
            if (obj is Check check)
            {
                return base.Equals(check) &&
                       cashierName == check.cashierName &&
                       storeName == check.storeName &&
                       checkNumber == check.checkNumber;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), cashierName, storeName, checkNumber);
        }
        public override int CompareTo(object obj)
        {
            if (obj is Check check)
            {
                int baseComparison = base.CompareTo(obj);
                if (baseComparison != 0)
                    return baseComparison;
                int storeComparison = string.Compare(storeName, check.storeName, StringComparison.Ordinal);
                if (storeComparison != 0)
                    return storeComparison;
                int cashierComparison = string.Compare(cashierName, check.cashierName, StringComparison.Ordinal);
                if (cashierComparison != 0)
                    return cashierComparison;
                return checkNumber.CompareTo(check.checkNumber);
            }
            if (obj is Document)
                return base.CompareTo(obj);

            throw new ArgumentException("Объект не является Чеком или Документом");
        }
        public override object Clone()
        {
            return new Check(this.Number, this.Amount, this.cashierName, this.storeName, this.checkNumber);
        }
        public override Check ShallowCopy()
        {
            return (Check)this.MemberwiseClone();
        }
    }
}
