using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ClassLibrary10
{
    public class Receipt : Document
    {
        private string payer;
        private string paymentPurpose;
        public string Payer
        {
            get => payer;
            set => payer = value;
        }
        public string PaymentPurpose
        {
            get => paymentPurpose;
            set => paymentPurpose = value;
        }
        public Receipt() : base ()
        {
            payer = "none";
            paymentPurpose = "none";
        }
        public Receipt(string number, int amount, string payer1, string paymentPurpose1) : base(number, amount)
        {
            payer = payer1;
            paymentPurpose = paymentPurpose1;
        }
        public Receipt(Receipt res) : base(res)
        {
            payer = res.payer;
            paymentPurpose = res.paymentPurpose;
        }
        public override void Show()
        {
            Console.WriteLine("КВИТАНЦИЯ");
            base.Show();
            Console.WriteLine($"Плательщик: {payer}");
            Console.WriteLine($"Цель платежа: {paymentPurpose}");
        }
        public override void Init()
        {
            base.Init();
            Console.Write("Введите платильщика: ");
            Payer = Console.ReadLine();
            Console.Write("Введите цель платежа: ");
            PaymentPurpose = Console.ReadLine();
        }
        public override void RandomInit()
        {
            base.RandomInit();
            Random rnd = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder payer1 = new StringBuilder(10);
            StringBuilder paymentPurpose1 = new StringBuilder(10);
            for (int i = 0; i < 10; i++)
            {
                payer1.Append(chars[rnd.Next(chars.Length)]);
                paymentPurpose1.Append(chars[rnd.Next(chars.Length)]);
            }
            payer = payer1.ToString();
            paymentPurpose = paymentPurpose1.ToString();
        }
        public override bool Equals(object obj)
        {
            if (obj is Receipt receipt) { 
                return base.Equals(receipt) && payer == receipt.payer && paymentPurpose == receipt.paymentPurpose;
            }
            return false;   
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), payer, paymentPurpose);
        }
        public override int CompareTo(object obj)
        {
            if (obj is Receipt receipt)
            {
                int baseComparison = base.CompareTo(obj);
                if (baseComparison != 0)
                    return baseComparison;
                int payerComparison = string.Compare(payer, receipt.payer, StringComparison.Ordinal);
                if (payerComparison != 0)
                    return payerComparison;
                return string.Compare(paymentPurpose, receipt.paymentPurpose, StringComparison.Ordinal);
            }
            if (obj is Document)
                return base.CompareTo(obj);

            throw new ArgumentException("Объект не является Квитанцией или Документом");
        }
        public override object Clone()
        {
            return new Receipt(this.Number, this.Amount, this.payer, this.paymentPurpose);
        }
        public override Receipt ShallowCopy()
        {
            return (Receipt)this.MemberwiseClone();
        }
        public Document BaseDocument
        {
            get => new Document(number, amount);
        }
        public override string ToString()
        {
            return $"{base.ToString()}, payer: {payer}, paymentPurpose: {paymentPurpose}";
        }

    }
}
