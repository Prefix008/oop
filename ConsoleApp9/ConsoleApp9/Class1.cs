using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    public class Money
    {
        private static int count = 0;
        private int rubles;
        private int kopeks;
        public Money(int initRubles, int initKopeks)
        { 
            rubles = initRubles;
            kopeks = initKopeks;
            Normalize();
            ++count;
        }
        public Money() : this(0, 0)
        { 
            ++count; 
        }
        public Money(Money moneyCopy)
        {
            rubles = moneyCopy.rubles;
            kopeks = moneyCopy.kopeks;
            ++count;
        }
        public int Rubles
        {
            get { return rubles; }
            set
            {
                rubles = value;
                Normalize();
            }
        }
        public static int Count
        {
            get
            {
                return count;
            }
        }
        public int Kopeks
        {
            get { return kopeks; }
            set
            {
                kopeks = value;
                Normalize();
            }
        }
        public void Show()
        {
            Console.WriteLine($"{Rubles} рублей, {Kopeks} копеек");
        }
        public void Normalize()
        {
            if (kopeks >= 0 && kopeks >= 0)
            {
                rubles += kopeks / 100;
                kopeks %= 100;
            }

            if (kopeks < 0 || rubles < 0)
            {
                throw new Exception("Значения должны быть больше 0");
            }
        }
        public Money Subtract(Money other)
        {
            int totalKopeksThis = rubles * 100 + kopeks;
            int totalKopeksOther = other.rubles * 100 + other.kopeks;
            int resultKopeks = totalKopeksThis - totalKopeksOther;
            if (resultKopeks < 0)
            {
                throw new Exception("Полученное значение меньше 0");
            }

            return new Money(resultKopeks / 100, resultKopeks % 100);
        }
        public static Money Subtract(Money m1, Money m2)
        {
            int totalKopeks1 = m1.rubles * 100 + m1.kopeks;
            int totalKopeks2 = m2.rubles * 100 + m2.kopeks;
            int resultKopeks = totalKopeks1 - totalKopeks2;
            if (resultKopeks < 0)
            {
                throw new Exception("Значение атрибутов(а) меньше 0");
            }
            return new Money(resultKopeks / 100, resultKopeks % 100);
        }
        public override string ToString()
        {
            return $"{Rubles} рублей, {Kopeks} копеек";
        }
        public static Money operator ++(Money money)
        {
            return new Money(money.rubles,money.kopeks + 1);  
        }
        public static Money operator --(Money money)
        {
            return new Money(money.rubles, money.kopeks - 1);
        }
        public static Money operator +(Money money, int number)
        {
            return new Money(money.rubles, money.kopeks + number);
        }
        public static Money operator +(int number, Money money)
        {
            return new Money(money.rubles, money.kopeks + number);
        }
        public static Money operator +(Money money1, Money money2)
        {
            return new Money(money1.rubles + money2.rubles , money1.kopeks + money2.kopeks);
        }
        public static implicit operator int(Money money) 
        {
            return money.rubles;
        }
        public static explicit operator double(Money money)
        {
            return (double)(money.kopeks)/100;
        }
        public static bool operator >(Money m1, Money m2)
        {
            int total1 = m1.Rubles * 100 + m1.Kopeks;
            int total2 = m2.Rubles * 100 + m2.Kopeks;
            return total1 > total2;
        }
        public static bool operator <(Money m1, Money m2)
        {
            int total1 = m1.Rubles * 100 + m1.Kopeks;
            int total2 = m2.Rubles * 100 + m2.Kopeks;
            return total1 < total2;
        }
    }
}
