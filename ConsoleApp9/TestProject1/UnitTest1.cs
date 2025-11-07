using ConsoleApp9;
using System.IO;

namespace TestProject1
{

    [TestClass]
    public class MoneyTests
    {
        [TestMethod]
        public void a1()
        {
            var money = new Money(10, 0);
            Assert.AreEqual(10, money.Rubles);
            Assert.AreEqual(0, money.Kopeks);
        }

        [TestMethod]
        public void a2()
        {
            var money1 = new Money(0, 75);
            var money2 = new Money(0, 50);
            var result = money1 + money2;
            Assert.AreEqual(1, result.Rubles);
            Assert.AreEqual(25, result.Kopeks);
        }
        [TestMethod]
        public void a3()
        {
            var money = new Money(10, 50);
            Assert.AreEqual(10, money.Rubles);
            Assert.AreEqual(50, money.Kopeks);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a4()
        {
            var money = new Money(-10, 50);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a5()
        {
            var money = new Money(10, -50);
        }

        [TestMethod]
        public void a6()
        {
            var money = new Money();
            Assert.AreEqual(0, money.Rubles);
            Assert.AreEqual(0, money.Kopeks);
        }

        [TestMethod]
        public void a7()
        {
            var original = new Money(15, 75);
            var copy = new Money(original);
            Assert.AreEqual(15, copy.Rubles);
            Assert.AreEqual(75, copy.Kopeks);
            Assert.AreNotSame(original, copy);
        }
        [TestMethod]
        public void a8()
        {
            var money = new Money(5, 150);
            Assert.AreEqual(6, money.Rubles);
            Assert.AreEqual(50, money.Kopeks);
        }

        [TestMethod]
        public void a9()
        {
            var money = new Money(10, 50);
            money.Rubles = 15;
            Assert.AreEqual(15, money.Rubles);
            Assert.AreEqual(50, money.Kopeks);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a10()
        {
            var money = new Money(10, 50);
            money.Rubles = -5;
        }

        [TestMethod]
        public void a11()
        {
            var money = new Money(10, 50);
            money.Kopeks = 75;
            Assert.AreEqual(10, money.Rubles);
            Assert.AreEqual(75, money.Kopeks);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a12()
        {
            var money = new Money(10, 50);
            money.Kopeks = -5;
        }

        [TestMethod]
        public void a13()
        {
            var money1 = new Money(10, 50);
            var money2 = new Money(3, 25);
            var result = money1.Subtract(money2);
            Assert.AreEqual(7, result.Rubles);
            Assert.AreEqual(25, result.Kopeks);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a14()
        {
            var money1 = new Money(2, 0);
            var money2 = new Money(5, 0);
            money1.Subtract(money2);
        }

        [TestMethod]
        public void a15()
        {
            var money1 = new Money(15, 75);
            var money2 = new Money(5, 25);
            var result = Money.Subtract(money1, money2);
            Assert.AreEqual(10, result.Rubles);
            Assert.AreEqual(50, result.Kopeks);
        }
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a16()
        {
            var money1 = new Money(4, 75);
            var money2 = new Money(5, 25);
            var result = Money.Subtract(money1, money2);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a17()
        {
            var money1 = new Money(-4, 75);
            money1.Normalize();
        }
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a18()
        {
            var money1 = new Money(4, 75);
            var money2 = new Money(5, 25);
            var result = money1.Subtract(money2);
        }

        [TestMethod]
        public void a19()
        {
            var money = new Money(10, 50);
            var result = money.ToString();
            Assert.AreEqual("10 рублей, 50 копеек", result);
        }

        [TestMethod]
        public void a20()
        {
            var money = new Money(10, 50);
            var result = money++;
            Assert.AreEqual(10, result.Rubles);
            Assert.AreEqual(50, result.Kopeks);
        }

        [TestMethod]
        public void a21()
        {
            var money = new Money(10, 50);
            var result = money--;
            Assert.AreEqual(10, result.Rubles);
            Assert.AreEqual(50, result.Kopeks);
        }

        [TestMethod]
        public void a22()
        {
            var money = new Money(10, 50);
            var result = money + 25;
            Assert.AreEqual(10, result.Rubles);
            Assert.AreEqual(75, result.Kopeks);
        }

        [TestMethod]
        public void a23()
        {
            var money = new Money(10, 50);
            var result = 25 + money;
            Assert.AreEqual(10, result.Rubles);
            Assert.AreEqual(75, result.Kopeks);
        }

        [TestMethod]
        public void a24()
        {
            var money1 = new Money(10, 50);
            var money2 = new Money(5, 75);
            var result = money1 + money2;
            Assert.AreEqual(16, result.Rubles);
            Assert.AreEqual(25, result.Kopeks);
        }

        [TestMethod]
        public void a25()
        {
            var money = new Money(10, 50);
            int rubles = money;
            Assert.AreEqual(10, rubles);
        }

        [TestMethod]
        public void a26()
        {
            var money = new Money(10, 50);
            double kopeks = (double)money;
            Assert.AreEqual(0.5, kopeks, 0.001);
        }

        [TestMethod]
        public void a27()
        {
            var money1 = new Money(10, 50);
            var money2 = new Money(5, 75);
            Assert.IsTrue(money1 > money2);
            Assert.IsFalse(money2 > money1);
        }

        [TestMethod]
        public void a28()
        {
            var money1 = new Money(5, 75);
            var money2 = new Money(10, 50);
            Assert.IsTrue(money1 < money2);
            Assert.IsFalse(money2 < money1);
        }


        [TestMethod]
        public void a29()
        {
            var money = new Money(10, 50);
            try
            {
                money.Show(); 
            }
            catch
            {
                Assert.Fail("Метод Show выбросил исключение");
            }
        }
    }
    [TestClass]
    public class MoneyArrayTest
    {
        [TestMethod]
        public void a30()
        {
            var array = new MoneyArray(3);
            Assert.AreEqual(3, array.Size);
            Assert.IsNotNull(array);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void a31()
        {
            var array = new MoneyArray(3);
            array[-1]= new Money();
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void a32()
        {
            var array = new MoneyArray(3);
            Console.WriteLine(array[10]);
        }
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a33()
        {
            var array = new MoneyArray(0);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a34()
        {
            var array = new MoneyArray(-5);
        }
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void a35()
        {
            var array = new MoneyArray(-5,true);
        }
        [TestMethod]
        public void a36()
        {
            var array = new MoneyArray(2, false);
        }
        [TestMethod]
        public void a37()
        {
            var array = new MoneyArray();
            Assert.AreEqual(0, array.Size);
        }

        [TestMethod]
        public void a38()
        {
            var array = new MoneyArray(2, false); 
            Assert.AreEqual(2, array.Size);
        }

        [TestMethod]
        public void a39()
        {
            var original = new MoneyArray(2);
            original[0] = new Money(10, 50);
            original[1] = new Money(5, 25);
            var copy = new MoneyArray(original);
            Assert.AreEqual(original.Size, copy.Size);
            Assert.AreNotSame(original, copy);
            Assert.AreEqual(10, copy[0].Rubles);
            Assert.AreEqual(5, copy[1].Rubles);
        }

        [TestMethod]
        public void a40()
        {
            var array = new MoneyArray(2);
            array[0] = new Money(10, 50);
            array[1] = new Money(5, 25);
            var money = array[0];
            Assert.IsNotNull(money);
            Assert.AreEqual(10, money.Rubles);
        }

        [TestMethod]
        public void a41()
        {
            var array = new MoneyArray(2);
            var newMoney = new Money(15, 75);
            array[1] = newMoney;
            Assert.AreEqual(15, array[1].Rubles);
            Assert.AreEqual(75, array[1].Kopeks);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void a42()
        {
            var array = new MoneyArray(2);
            var money = array[5];
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void a43()
        {
            var array = new MoneyArray(2);
            array[5] = new Money(10, 50);
        }

        [TestMethod]
        public void a44()
        {
            var array = new MoneyArray(3);
            array[0] = new Money(5, 0);
            array[1] = new Money(10, 50);
            array[2] = new Money(7, 25);
            var max = array.FindMax();
            Assert.AreEqual(10, max.Rubles);
            Assert.AreEqual(50, max.Kopeks);
        }


        [TestMethod]
        public void a45()
        {
            var array = new MoneyArray(2);
            array[0] = new Money(10, 50);
            array[1] = new Money(5, 25);
            try
            {
                array.Display();
            }
            catch
            {
                Assert.Fail("Метод Display выбросил исключение");
            }
        }

        [TestMethod]
        public void a46()
        {
            var initialCount = MoneyArray.ArrayCount;
            var array1 = new MoneyArray(2);
            var array2 = new MoneyArray();
            var array3 = new MoneyArray(3, false);
            Assert.AreEqual(initialCount + 3, MoneyArray.ArrayCount);
        }
        [TestMethod]
        public void a47()
        {
            StringWriter sW;
            StringReader sR;
            sW = new StringWriter();
            Console.SetOut(sW);
            var array = new MoneyArray();
            sR = new StringReader("-1\n5");
            Console.SetIn(sR);
            array.ReadIntFromKeyboard("prompt");
            
            
            var output = sW.ToString();
            Assert.IsTrue(output.Contains("prompt"));
            sW?.Dispose();
            sR?.Dispose();
            var standardOutput = new StreamWriter(Console.OpenStandardOutput());
            var standardInput = new StreamReader(Console.OpenStandardInput());
            Console.SetOut(standardOutput);
            Console.SetIn(standardInput);

        }

    }
    [TestClass]
    public class UserInterfaceTests
    {
        private StringWriter stringWriter;
        private StringReader stringReader;
        private UserInterface ui;

        [TestInitialize]
        public void TestInitialize()
        {
            stringWriter = new StringWriter();
            Console.SetOut(stringWriter);
            ui = new UserInterface();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            stringWriter?.Dispose();
            stringReader?.Dispose();
            var standardOutput = new StreamWriter(Console.OpenStandardOutput());
            var standardInput = new StreamReader(Console.OpenStandardInput());
            Console.SetOut(standardOutput);
            Console.SetIn(standardInput);
        }

        private void SetInput(string input)
        {
            stringReader = new StringReader(input);
            Console.SetIn(stringReader);
        }

        [TestMethod]
        public void a48()
        {
            ui.ShowMainMenu();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("ГЛАВНОЕ МЕНЮ"));
            Assert.IsTrue(output.Contains("1. Создать массив"));
            Assert.IsTrue(output.Contains("2. Показать массив"));
            Assert.IsTrue(output.Contains("3. Тест операций"));
            Assert.IsTrue(output.Contains("4. Тест индексатора"));
            Assert.IsTrue(output.Contains("5. Статистика"));
            Assert.IsTrue(output.Contains("0. Выход"));
        }
        [TestMethod]
        public void a49()
        {
            SetInput("1\n");
            ui.CreateArrayMenu();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("СОЗДАНИЕ МАССИВА"));
            Assert.IsTrue(output.Contains("Создан пустой массив"));
        }
        [TestMethod]
        public void a50()
        {
            SetInput("2\n3\n"); 
            ui.CreateArrayMenu();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Создан массив из случайных элементов"));
        }
        [TestMethod]
        public void a51()
        {
            SetInput("3\n2\n100\n50\n200\n75\n");
            ui.CreateArrayMenu();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Создан массив (ввод с клавиатуры)"));
        }
        [TestMethod]
        public void a52()
        {
            SetInput("2\n2\n"); 
            ui.CreateArrayMenu();
            SetInput("4\n");
            stringWriter.GetStringBuilder().Clear();
            ui.CreateArrayMenu();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Создана копия массива"));
        }
        [TestMethod]
        public void a53()
        {
            SetInput("4\n");
            ui.CreateArrayMenu();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Сначала создайте исходный массив"));
        }
        [TestMethod]
        public void a54()
        {
            SetInput("2\n2\n");
            ui.CreateArrayMenu();
            stringWriter.GetStringBuilder().Clear();
            ui.DisplayArray();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Массив MoneyArray"));
        }
        [TestMethod]
        public void a55()
        {
            ui.DisplayArray();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Массив не создан"));
        }
        [TestMethod]
        public void a56()
        {
            var array = new MoneyArray(3);
            array[0] = new Money(5, 0);
            array[1] = new Money(10, 50);
            array[2] = new Money(7, 25);
            ui.moneyArray = array;
            ui.TestOperations();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("ТЕСТ ОПЕРАЦИЙ"));
            Assert.IsTrue(output.Contains("Максимальный элемент: 10 рублей, 50 копеек"));
        }
        [TestMethod]
        public void a57()
        {
            var array = new MoneyArray(); 
            ui.moneyArray = array;
            ui.TestOperations();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Массив пуст"));
        }
        [TestMethod]
        public void a58()
        {
            var array = new MoneyArray(2);
            array[0] = new Money(10, 50);
            array[1] = new Money(5, 25);
            ui.moneyArray = array;
            ui.TestOperators();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Тест операторов"));
            Assert.IsTrue(output.Contains("m1 = 10 рублей, 50 копеек"));
            Assert.IsTrue(output.Contains("m2 = 5 рублей, 25 копеек"));
            Assert.IsTrue(output.Contains("m1 + m2 = 15 рублей, 75 копеек"));
        }

        
        [TestMethod]
        public void a59()
        {
            var array = new MoneyArray(1);
            ui.moneyArray = array;
            var result = ui.CheckArrayExists();
            Assert.IsTrue(result);
        }
        [TestMethod]
        public void a60()
        {
            SetInput("abc\n10\n");
            var result = ui.ReadPositiveInt("Test prompt");
            
            
            Assert.AreEqual(10, result);
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Test prompt"));
            Assert.IsTrue(output.Contains("Введите положительное число"));
        }
        [TestMethod]
        public void a61()
        {
            var array = new MoneyArray(2);
            array[0] = new Money(10, 50);
            array[1] = new Money(5, 25);
            ui.moneyArray = array;
            ui.ShowStatistics();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("СТАТИСТИКА"));
            Assert.IsTrue(output.Contains("Создано объектов Money:"));
            Assert.IsTrue(output.Contains("Создано массивов MoneyArray:"));
            Assert.IsTrue(output.Contains("Текущий массив: размер = 2"));
            Assert.IsTrue(output.Contains("Максимальный элемент в текущем массиве:"));
        }
        [TestMethod]
        public void a62()
        {
            var array = new MoneyArray(); 
            ui.moneyArray = array;
            ui.ShowStatistics();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("СТАТИСТИКА"));
            Assert.IsTrue(output.Contains("Текущий массив: размер = 0"));
        }
        [TestMethod]
        public void a63()
        {
            SetInput("999\n1\n1\n0\n"); 
            ui.Run();
            var output = stringWriter.ToString();
            Assert.IsTrue(output.Contains("Введите челое число от 0 до 5"));
            Assert.IsTrue(output.Contains("Создан пустой массив"));
        }
    }
}