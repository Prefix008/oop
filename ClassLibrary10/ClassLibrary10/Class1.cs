using System.Collections;
namespace ClassLibrary10
{
    public class Document : IComparable, IInit, ICloneable
    {
        protected string number;
        protected int amount;

        public Document()
        {
            number = "000000";
            amount = 0;
        }

        public Document(string number, int amount)
        {
            Number = number;
            Amount = amount;
        }

        public Document(Document doc)
        {
            number = doc.number;
            amount = doc.amount;
        }

        public string Number
        {
            get => number;
            set
            {
                if (value.Length != 6)
                    throw new ArgumentException("Номер документа должен содержать 6 символов");
                number = value;
            }
        }

        public int Amount
        {
            get => amount;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Сумма не может быть отрицательной");
                amount = value;
            }
        }

        public virtual void Show()
        {
            Console.WriteLine($"Документ: {number}");
            Console.WriteLine($"Сумма: {amount}");
        }

        public virtual void Init()
        {
            Console.Write("Введите номер документа (6 символов): ");
            Number = Console.ReadLine();
            Console.Write("Введите сумму: ");
            if (Int32.TryParse(Console.ReadLine(), out int inputAmount))
                Amount = inputAmount;
            else
                throw new ArgumentException("Нужно ввести целое число");

        }

        public virtual void RandomInit()
        {
            Random rnd = new Random();
            number = rnd.Next(100000, 999999).ToString();
            amount = rnd.Next(10000, 100000);
        }

        public override bool Equals(object obj)
        {
            if (obj is Document document)
            {
                return number == document.number && amount == document.amount;
            }
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(number, amount);
        }
        public static int CountChecksAboveAmount(Document[] documents, int minAmount)
        {
            int count = 0;
            foreach (var doc in documents)
            {
                if (doc is Check check && check.Amount > minAmount)
                {
                    count++;
                }
            }
            return count;
        }

        public static decimal GetTotalChecksAmount(Document[] documents)
        {
            decimal total = 0;
            foreach (var doc in documents)
            {
                if (doc is Check check)
                {
                    total += check.Amount;
                }
            }
            return total;
        }
        public static int CountDocumentsInAmountRange(Document[] documents, int minAmount, int maxAmount)
        {
            int count = 0;
            foreach (var doc in documents)
            {
                if (doc.Amount >= minAmount && doc.Amount <= maxAmount)
                {
                    count++;
                }
            }
            return count;
        }
        public virtual int CompareTo(object obj)
        {
            if (obj is Document document)
            {
                int numberComparison = string.Compare(number, document.number);
                if (numberComparison != 0)
                    return numberComparison;
                return amount.CompareTo(document.amount);
            }
            throw new ArgumentException("Объект не является Документом");
        }
        public static int BinarySearch(Document[] array, Document target)
        {
            if (array == null || target == null)
                return -1;
            Array.Sort(array);
            int left = 0;
            int right = array.Length - 1;
            while (left <= right)
            {
                int middle = (left + right) / 2;
                int comparison = array[middle].CompareTo(target);

                if (comparison == 0)
                    return middle; 
                else if (comparison < 0)
                    left = middle + 1;
                else
                    right = middle - 1; 
            }
            return -1; 
        }
        public virtual object Clone()
        {
            return new Document(this.number, this.amount);
        }
        public virtual Document ShallowCopy()
        {
            return (Document)this.MemberwiseClone();
        }
        public override string ToString()
        {
            return $"number: {number}, amount: {amount}";
        }
    }
}
