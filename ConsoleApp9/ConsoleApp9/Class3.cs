using lab9;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    public class UserInterface
    {
        public MoneyArray moneyArray;
        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                ShowMainMenu();
                bool isOk = false;
                int choice = 0;
                while (!isOk)
                {
                    isOk = Int32.TryParse(Console.ReadLine(), out choice);
                    if(isOk && choice <= 5 && choice >= 0)
                    {
                        isOk = true;
                    }
                    else
                    {
                        isOk = false;
                        Console.WriteLine("Введите челое число от 0 до 5");
                    }
                }
                switch (choice)
                {
                    case 1:
                        CreateArrayMenu();
                        break;
                    case 2:
                        DisplayArray();
                        break;
                    case 3:
                        TestOperations();
                        break;
                    case 4:
                        TestIndexer();
                        break;
                    case 5:
                        ShowStatistics();
                        break;
                    case 0:
                        exit = true;
                        break;
                }
            }
        }
        public void ShowMainMenu()
        {
            Console.WriteLine(@"ГЛАВНОЕ МЕНЮ
1. Создать массив
2. Показать массив
3. Тест операций
4. Тест индексатора
5. Статистика
0. Выход");
        }
        public void CreateArrayMenu()
        {
            Console.WriteLine(@"СОЗДАНИЕ МАССИВА
1. Пустой массив
2. Массив случайных значений
3. Массив с вводом с клавиатуры
4. Копия существующего массива");

            bool isOk = false;
            int choice = 0;
            while (!isOk)
            {
                isOk = Int32.TryParse(Console.ReadLine(), out choice);
                if (isOk && choice <= 5 && choice >= 0)
                {
                    isOk = true;
                }
                else
                {
                    isOk = false;
                    Console.WriteLine("Введите челое число от 0 до 4");
                }
            }
            try
            {
                switch (choice)
                {
                    case 1:
                        moneyArray = new MoneyArray();
                        Console.WriteLine("Создан пустой массив");
                        break;

                    case 2:
                        int randomSize = ReadPositiveInt("Введите размер массива: ");
                        moneyArray = new MoneyArray(randomSize);
                        Console.WriteLine("Создан массив из случайных элементов");
                        break;
                    case 3:
                        int keyboardSize = ReadPositiveInt("Введите размер массива: ");
                        moneyArray = new MoneyArray(keyboardSize, true);
                        Console.WriteLine("Создан массив (ввод с клавиатуры)");
                        break;
                    case 4:
                        if (moneyArray == null)
                        {
                            Console.WriteLine("Сначала создайте исходный массив!");
                            return;
                        }
                        MoneyArray copyArray = new MoneyArray(moneyArray);
                        moneyArray = copyArray;
                        Console.WriteLine("Создана копия массива");
                        break;
                    case 0:
                        return;
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка при создании массива: {e.Message}");
            }
        }
        public void DisplayArray()
        {
            if (CheckArrayExists())
            {
                moneyArray.Display();
            }
        }
        public void TestOperations()
        {
            if (!CheckArrayExists()) return;
            Console.WriteLine("ТЕСТ ОПЕРАЦИЙ");
            try
            {
                if (moneyArray.Size > 0)
                {
                    Money max = moneyArray.FindMax();
                    Console.WriteLine($"Максимальный элемент: {max}");
                    TestOperators();
                }
                else
                {
                    Console.WriteLine("Массив пуст");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка при выполнении операций: {e.Message}");
            }
        }
        public void TestOperators()
        {
            Console.WriteLine("Тест операторов");
            if (moneyArray.Size >= 2)
            {
                Money m1 = moneyArray[0];
                Money m2 = moneyArray[1];

                Console.WriteLine($"m1 = {m1}");
                Console.WriteLine($"m2 = {m2}");
                Money sum = m1 + m2;
                Console.WriteLine($"m1 + m2 = {sum}");

                Money increment = m1++;
                Console.WriteLine($"m1++ = {increment} (после: {m1})");

                Money decrement = m2--;
                Console.WriteLine($"m2-- = {decrement} (после: {m2})");
                int rubles = m1;
                double kopeks = (double)m1;
                Console.WriteLine($"Преобразование: m1 = {rubles} (неявное), (double)m1 = {kopeks} (явное)");
            }
            else
            {
                Console.WriteLine("В массиве должы быть хотя бы 2 элемента");
            }
        }
        public void TestIndexer()
        {
            if (!CheckArrayExists()) return;
            Console.WriteLine("ТЕСТ ИНДЕКСАТОРА");
            try
            {
                if (moneyArray.Size > 0)
                {
                    Console.WriteLine($"Элемент [0]: {moneyArray[0]}");
                    Console.WriteLine("Изменение элемента [0]...");
                    moneyArray[0] = new Money(999, 99);
                    Console.WriteLine($"После изменения: {moneyArray[0]}");
                }
                Console.WriteLine("Тест обработки ошибок");
                TestIndexError(-1);      
                TestIndexError(moneyArray.Size); 
                TestIndexError(1000);  
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
        public void TestIndexError(int index)
        {
            try
            {
                Console.WriteLine($"Элемент [{index}]");
                Money temp = moneyArray[index];
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Поймана ошибка для индекса {index}: {e.Message}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Неожиданная ошибка для индекса {index}: {e.Message}");
            }
        }
        public void ShowStatistics()
        {
            Console.WriteLine("СТАТИСТИКА");
            Console.WriteLine($"Создано объектов Money: {Money.Count}");
            Console.WriteLine($"Создано массивов MoneyArray: {MoneyArray.ArrayCount}");

            if (CheckArrayExists())
            {
                Console.WriteLine($"Текущий массив: размер = {moneyArray.Size}");

                if (moneyArray.Size > 0)
                {
                    try
                    {
                        Money max = moneyArray.FindMax();
                        Console.WriteLine($"Максимальный элемент в текущем массиве: {max}");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Ошибка при поиске максимума: {e.Message}");
                    }
                }
            }
        }
        public bool CheckArrayExists()
        {
            if (moneyArray == null)
            {
                Console.WriteLine("Массив не создан Сначала создайте массив");
                return false;
            }
            return true;
        }
        public int ReadPositiveInt(string prompt)
        {
            Console.WriteLine(prompt);
            bool isOk = false;
            int choice = 0;
            while (!isOk)
            {
                isOk = Int32.TryParse(Console.ReadLine(), out choice);
                if (!isOk)
                {
                    Console.WriteLine("Введите положительное число");
                }
            }
            return choice;
        }
    }
}
