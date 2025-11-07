using ConsoleApp9;
using System;
namespace lab9
{
    class Program
    {
        static void Main(string[] args)
        {
            /*Console.WriteLine("Тест отрицательных значений рублей при создании: ");
            try
            {
                Money test = new Money(-1, 0);
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест отрицательных значений копеек при создании: ");
            try
            {
                Money test = new Money(10, -10);
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест нормальных значений при создании: ");
            try
            {
                Money test = new Money(10, 50);
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест нормальных значений при создании(копеек больше 100): ");
            try
            {
                Money test = new Money(0, 250);
                Console.WriteLine("0 руб. 250 коп. -> ");
                test.Show();
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест вычитание объектов класса(нормальные значения): ");
            try
            {
                Money m1 = new Money(10, 50);
                Money m2 = new Money(3, 25);
                Money test = m1.Subtract(m2);
                m1.Show();
                m2.Show();
                test.Show();
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест вычитание объектов класса(отрицательные значения): ");
            try
            {
                Money m1 = new Money(2, 0);
                Money m2 = new Money(5, 0);
                Money test = m1.Subtract(m2);
                m1.Show();
                m2.Show();
                test.Show();
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест вычитание объектов класса через статическую функцию(нормальные значения): ");
            try
            {
                Money m1 = new Money(10, 50);
                Money m2 = new Money(3, 25);
                Money test = Money.Subtract(m1, m2);
                m1.Show();
                m2.Show();
                test.Show();
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест вычитание объектов класса через статическую функцию(отрицательные значения): ");
            try
            {
                Money m1 = new Money(2, 0);
                Money m2 = new Money(5, 0);
                Money test = Money.Subtract(m1, m2);
                m1.Show();
                m2.Show();
                test.Show();
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест изменение объектов класса(отрицательные значения): ");
            try
            {
                Money money = new Money(10, 50);
                Console.WriteLine("Создан объект: ");
                money.Show();
                money.Rubles = -5;
                Console.Write("Рубли установлены: ");
                money.Show();
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест изменение объектов класса(отрицательные значения): ");
            try
            {
                Money money = new Money(10, 50);
                Console.WriteLine("Создан объект: ");
                money.Show();
                money.Kopeks = -5;
                Console.Write(" Копейки установлены: ");
                money.Show();
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("Тест изменение объектов класса(нормальные значения): ");
            try
            {
                Money money = new Money(10, 50);
                Console.WriteLine("Создан объект: ");
                money.Show();
                money.Rubles = 0;
                money.Rubles = 30;
                Console.Write(" Рубли и копейки установлены: ");
                money.Show();
                Console.WriteLine($"Объектов создано: {Money.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }*/
            /*Money m = new Money (10, 5);
            Money m1 = new Money(10, 0);
            int a = (int) m;
            Console.WriteLine($"oper ++: {a}");*/
            UserInterface ui = new UserInterface();
            ui.Run();

        }
    }
}