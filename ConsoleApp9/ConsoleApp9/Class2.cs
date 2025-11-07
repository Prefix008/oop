using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ConsoleApp9
{
    public class MoneyArray
    {
        private Money[] arr;
        private static int arrayCount;
        private int size;
        public MoneyArray()
        {
            arr = new Money[0];
            size = 0;
            ++arrayCount;
        }
        public MoneyArray(int size)
        {
            if (size <= 0)
            {
                throw new Exception("Размер массива должен быть положительным числом");
            }
            arr = new Money[size];
            this.size = size;
            InitializeWithRandomValues();
            ++arrayCount;
        }
        public MoneyArray(int size, bool fromKeyboard)
        {
            if (size <= 0)
            {
                throw new Exception("Размер массива должен быть положительным числом");
            }
            arr = new Money[size];
            this.size = size;
            if (fromKeyboard)
            {
                InitializeFromKeyboard();
            }
            else
            {
                InitializeWithRandomValues();
            }
            ++arrayCount;
        }
        public Money this[int index]
        {
            get
            {
                if (index < 0 || index >= size)
                {
                    throw new ArgumentException("Индекс выходит за пределы массива");
                }
                    
                return arr[index];
            }
            set
            {
                if (index < 0 || index >= size)
                {
                    throw new ArgumentException("Индекс выходит за пределы массива");
                }
                arr[index] = value;
            }
        }
        public MoneyArray(MoneyArray moneyArray)
        {
            arr = new Money[moneyArray.size];
            size = moneyArray.size;
            for (int i = 0; i < moneyArray.size; i++)
            {
                arr[i] = new Money(moneyArray[i]);
            }
            arrayCount++;
        }
        public int Size
        {
            get
            {
                return size;
            }
            set
            {
                if (value < 0)
                {
                    throw new Exception("Длина должна быть больше или равна 0");
                }
                else
                {
                    size = value;
                }
                
            }
        }
        public static int ArrayCount
        {
            get
            {
                return arrayCount;
            }
            set
            {
                arrayCount = value;
            }
        }
        public void Display()
        {
            Console.WriteLine($"Массив MoneyArray ({size} элементов):");

            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"  [{i}]: {arr[i]}");
            }
        }
        public void InitializeWithRandomValues()
        {
            Random random = new Random();
            for (int i = 0; i < size; i++)
            {
                int rubles = random.Next(0, 1000);
                int kopeks = random.Next(0, 100);
                arr[i] = new Money(rubles, kopeks);
                Console.WriteLine($"  Элемент [{i}] создан успешно: {arr[i]}");
            }
        }
        public void InitializeFromKeyboard()
        {
            Console.WriteLine($"Заполнение массива из {size} элементов:");
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Элемент {i}:");
                int rubles = ReadIntFromKeyboard("Введите рубли: ");
                int kopeks = ReadIntFromKeyboard("Введите копейки: ");
                arr[i] = new Money(rubles, kopeks);
            }
        }
        public int ReadIntFromKeyboard(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (Int32.TryParse(Console.ReadLine(), out int result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Ошибка: введите целое положительное число!");
                }
            }
        }
        public Money FindMax()
        {
            Money max = arr[0];
            for (int i = 1; i < size; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                } 
            }
            return max;
        }
        
    }
}
