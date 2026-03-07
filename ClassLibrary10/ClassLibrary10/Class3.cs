using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary10
{
    public class Invoice : Document
    {
        private string supplier;
        private string recipient;
        private int itemCount;

        public string Supplier
        {
            get => supplier;
            set => supplier = value;
        }

        public string Recipient
        {
            get => recipient;
            set => recipient = value;
        }

        public int ItemCount
        {
            get => itemCount;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество товаров не может быть отрицательным");
                itemCount = value;
            }
        }

        public Invoice() : base()
        {
            supplier = "none";
            recipient = "none";
            itemCount = 0;
        }

        public Invoice(string number, int amount, string supplier1, string recipient1, int itemCount1)
            : base(number, amount)
        {
            supplier = supplier1;
            recipient = recipient1;
            ItemCount = itemCount1;
        }

        public Invoice(Invoice inv) : base(inv)
        {
            supplier = inv.supplier;
            recipient = inv.recipient;
            itemCount = inv.itemCount;
        }

        public override void Show()
        {
            Console.WriteLine("НАКЛАДНАЯ");
            base.Show();
            Console.WriteLine($"Поставщик: {supplier}");
            Console.WriteLine($"Получатель: {recipient}");
            Console.WriteLine($"Количество товаров: {itemCount}");
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Введите поставщика: ");
            Supplier = Console.ReadLine();
            Console.Write("Введите получателя: ");
            Recipient = Console.ReadLine();
            Console.Write("Введите количество товаров: ");
            if (Int32.TryParse(Console.ReadLine(), out int count))
                ItemCount = count;
            else
                throw new ArgumentException("Нужно ввести целое число");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Random rnd = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            StringBuilder supplier1 = new StringBuilder(8);
            StringBuilder recipient1 = new StringBuilder(8);

            for (int i = 0; i < 8; i++)
            {
                supplier1.Append(chars[rnd.Next(chars.Length)]);
                recipient1.Append(chars[rnd.Next(chars.Length)]);
            }

            supplier = supplier1.ToString();
            recipient = recipient1.ToString();
            itemCount = rnd.Next(1, 1000);
        }

        public override bool Equals(object obj)
        {
            if (obj is Invoice invoice)
            {
                return base.Equals(invoice) &&
                       supplier == invoice.supplier &&
                       recipient == invoice.recipient &&
                       itemCount == invoice.itemCount;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), supplier, recipient, itemCount);
        }
        public override int CompareTo(object obj)
        {
            if (obj is Invoice invoice)
            {
                int baseComparison = base.CompareTo(obj);
                if (baseComparison != 0)
                    return baseComparison;
                int supplierComparison = string.Compare(supplier, invoice.supplier);
                if (supplierComparison != 0)
                    return supplierComparison;
                int recipientComparison = string.Compare(recipient, invoice.recipient, StringComparison.Ordinal);
                if (recipientComparison != 0)
                    return recipientComparison;
                return itemCount.CompareTo(invoice.itemCount);
            }
            if (obj is Document)
                return base.CompareTo(obj);
            throw new ArgumentException("Объект не является Накладной или Документом");
        }
        public override object Clone()
        {
            return new Invoice(this.Number, this.Amount, this.supplier, this.recipient, this.itemCount);
        }
        public override Invoice ShallowCopy()
        {
            return (Invoice)this.MemberwiseClone();
        }
    }
}
