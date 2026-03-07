using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Collections.Generic;
using Laba12;
using ClassLibrary10;
namespace Tests
{
    [TestClass]
    public class NodeTests
    {
        [TestMethod]
        public void n1()
        {
            var node = new Node<int>(42);
            Assert.AreEqual(42, node.Data);
            Assert.IsNull(node.Left);
            Assert.IsNull(node.Right);
        }

        [TestMethod]
        public void n2()
        {
            var node = new Node<int>(10);
            var left = new Node<int>(5);
            var right = new Node<int>(15);
            node.Left = left;
            node.Right = right;
            node.Data = 20;
            Assert.AreEqual(20, node.Data);
            Assert.AreEqual(left, node.Left);
            Assert.AreEqual(right, node.Right);
        }
    }
    [TestClass]
    public class TreeTests
    {
        [TestMethod]
        public void t1()
        {
            var tree = new Tree<int>();
            Assert.AreEqual(0, tree.Count);
            Assert.IsTrue(tree.IsReadOnly == false);
            Assert.IsNull(tree.Root);
        }
        [TestMethod]
        public void t2()
        {
            var tree = new Tree<int>(100);
            Assert.AreEqual(0, tree.Count);
            Assert.IsNull(tree.Root);
        }
        [TestMethod]
        public void t3()
        {
            var original = new Tree<int>();
            original.Add(10);
            original.Add(20);
            original.Add(30);
            var copy = new Tree<int>(original);
            Assert.AreEqual(3, copy.Count);
            CollectionAssert.AreEqual(
                original.ToList(),
                copy.ToList()
            );
        }

        [TestMethod]
        public void t4()
        {
            var tree = new Tree<int>();
            tree.Add(42);
            Assert.AreEqual(1, tree.Count);
            Assert.IsNotNull(tree.Root);
            Assert.AreEqual(42, tree.Root.Data);
        }

        [TestMethod]
        public void t5()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            tree.Add(20);
            Assert.AreEqual(2, tree.Count);
            Assert.IsNotNull(tree.Root?.Right);
            Assert.AreEqual(20, tree.Root.Right.Data);
        }
        [TestMethod]
        public void t6()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            tree.Add(20);
            tree.Add(30);
            bool found = tree.Search(20);
            Assert.IsTrue(found);
        }

        [TestMethod]
        public void t7()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            bool found = tree.Search(99);
            Assert.IsFalse(found);
        }

        [TestMethod]
        public void t8()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            tree.Add(20);
            Assert.IsTrue(tree.Contains(10));
            Assert.IsFalse(tree.Contains(99));
        }

        [TestMethod]
        public void t9()
        {
            var tree = new Tree<int>();
            tree.Add(20);
            tree.Add(10);
            tree.Add(30);
            bool removed = tree.Remove(10);
            Assert.IsTrue(removed);
            Assert.AreEqual(2, tree.Count);
            Assert.IsFalse(tree.Contains(10));
        }
        [TestMethod]
        public void t10()
        {
            var tree = new Tree<int>();
            tree.Add(20);
            tree.Add(10);
            tree.Add(5); 
            bool removed = tree.Remove(10);
            Assert.IsTrue(removed);
            Assert.AreEqual(2, tree.Count);
            Assert.IsFalse(tree.Contains(10));
            Assert.IsTrue(tree.Contains(5));
        }

        [TestMethod]
        public void t11()
        {
            var tree = new Tree<int>();
            tree.Add(20);
            tree.Add(10);
            tree.Add(30);
            tree.Add(5);
            tree.Add(15);
            bool removed = tree.Remove(10);
            Assert.IsTrue(removed);
            Assert.AreEqual(4, tree.Count);
            Assert.IsFalse(tree.Contains(10));
        }

        [TestMethod]
        public void t12()
        {
            var tree = new Tree<int>();
            bool removed = tree.Remove(10);
            Assert.IsFalse(removed);
            Assert.AreEqual(0, tree.Count);
        }

        [TestMethod]
        public void t13()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            tree.Add(20);
            tree.Clear();
            Assert.AreEqual(0, tree.Count);
            Assert.IsNull(tree.Root);
        }

        [TestMethod]
        public void t14()
        {
            var tree = new Tree<int>();
            tree.Add(50);
            tree.Add(30);
            tree.Add(70);
            tree.Add(20);
            tree.Add(40);
            tree.Add(60);
            tree.Add(80);
            var result = tree.ToList();
            CollectionAssert.AreEqual(
                new List<int> { 20, 30, 40, 50, 60, 70, 80 },
                result
            );
        }
        [TestMethod]
        public void t15()
        {
            var original = new Tree<int>();
            original.Add(10);
            original.Add(20);
            var clone = (Tree<int>)original.Clone();
            original.Add(30);
            Assert.AreEqual(3, original.Count);
            Assert.AreEqual(2, clone.Count);
            Assert.IsFalse(clone.Contains(30));
        }
        [TestMethod]
        public void t16()
        {
            var original = new Tree<int>();
            original.Add(10);
            var shallow = original.ShallowCopy();
            original.Clear();
            Assert.AreEqual(0, original.Count);
        }

        [TestMethod]
        public void t17()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            tree.Add(20);
            tree.Add(30);
            tree.Add(40);
            tree.Add(50); 
            Assert.AreEqual(5, tree.Count);
            Assert.IsTrue(tree.Contains(10));
            Assert.IsTrue(tree.Contains(20));
            Assert.IsTrue(tree.Contains(30));
            Assert.IsTrue(tree.Contains(40));
            Assert.IsTrue(tree.Contains(50));
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void t18()
        {
            var tree = new Tree<int>();
            tree.CopyTo(null, 0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void t19()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            var array = new int[1];
            tree.CopyTo(array, -1);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void t20()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            tree.Add(20);
            var array = new int[1];
            tree.CopyTo(array, 0);
        }

        [TestMethod]
        public void t21()
        {
            var tree = new Tree<int>();
            tree.Add(42);
            Assert.AreEqual(1, tree.Count);
            Assert.IsTrue(tree.Contains(42));
        }

        [TestMethod]
        public void t22()
        {
            var tree = new Tree<int>();
            tree.Add(10);
            tree.Add(20);
            tree.Add(30);
            var list = new List<int>();
            foreach (var item in tree)
                list.Add(item);
            Assert.AreEqual(3, list.Count);
            CollectionAssert.Contains(list, 10);
            CollectionAssert.Contains(list, 20);
            CollectionAssert.Contains(list, 30);
        }
    }

    [TestClass]
    public class UITreeTests
    {
        private UITree uiTree;
        private StringWriter consoleOutput;
        private StringReader consoleInput;
        private TextWriter originalOutput;
        private TextReader originalInput;

        [TestInitialize]
        public void TestInitialize()
        {
            uiTree = new UITree();
            originalOutput = Console.Out;
            originalInput = Console.In;
        }

        [TestCleanup]
        public void TestCleanup()
        {
            Console.SetOut(originalOutput);
            Console.SetIn(originalInput);
        }

        private void SetConsoleInput(string input)
        {
            consoleInput = new StringReader(input);
            Console.SetIn(consoleInput);
        }

        private void SetConsoleOutput()
        {
            consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);
        }

        private string GetConsoleOutput()
        {
            return consoleOutput.ToString();
        }

        [TestMethod]
        public void u1()
        {
            var uiTree = new UITree();
            Assert.IsNotNull(uiTree);
        }
        [TestMethod]
        public void u2()
        {
            SetConsoleOutput();
            SetConsoleInput("0\n");
            uiTree.ShowMenu();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "ДЕМОНСТРАЦИЯ");
            StringAssert.Contains(output, "1. Создать пустую коллекцию");
        }

        [TestMethod]
        public void u3()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Пустая коллекция создана");
            StringAssert.Contains(output, "Элементов: 0");
        }
        [TestMethod]
        public void u5()
        {
            SetConsoleOutput();
            uiTree.CreateCopy();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Коллекция пуста!");
        }
        public void u6()
        {
            SetConsoleOutput();
            SetConsoleInput("5\n5\n0\n");
            uiTree.CreateCopy();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Копия создана. Элементов: ");
        }
        [TestMethod]
        public void u7()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n111111\n1000\n");
            uiTree.AddElement();
            SetConsoleOutput(); 
            uiTree.CreateCopy();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Копия создана");
            StringAssert.Contains(output, "Элементов:");
        }

        [TestMethod]
        public void u8()
        {
            SetConsoleOutput();
            SetConsoleInput("1\n123456\n1000\n");
            uiTree.AddElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип (1-Док,2-Чек,3-Накл,4-Квит)");
        }

        [TestMethod]
        public void u9()
        {
            SetConsoleOutput();
            SetConsoleInput("2\n654321\n5000\nКассир\nМагазин\n1234\n");
            uiTree.AddElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип (1-Док,2-Чек,3-Накл,4-Квит)");
        }

        [TestMethod]
        public void u10()
        {
            SetConsoleOutput();
            SetConsoleInput("3\n987654\n15000\nПоставщик\nПолучатель\n25\n");
            uiTree.AddElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип (1-Док,2-Чек,3-Накл,4-Квит)");
        }

        [TestMethod]
        public void u11()
        {
            SetConsoleOutput();
            SetConsoleInput("4\n456789\n3000\nПетров\nОплата услуг\n");
            uiTree.AddElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип (1-Док,2-Чек,3-Накл,4-Квит)");
        }

        [TestMethod]
        public void u12()
        {
            SetConsoleOutput();
            SetConsoleInput("5\n99\n0\n");
            uiTree.AddElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип (1-Док,2-Чек,3-Накл,4-Квит)");
        }

        [TestMethod]
        public void u13()
        {
            SetConsoleOutput();
            SetConsoleInput("5\n");
            uiTree.AddMultiple();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Сколько добавить");
            StringAssert.Contains(output, "Добавлено 5 элементов");
        }
        [TestMethod]
        public void u14()
        {
            SetConsoleOutput();
            SetConsoleInput("0\n");
            uiTree.AddMultiple();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Сколько добавить");
        }
        [TestMethod]
        public void u15()
        {
            SetConsoleOutput();
            uiTree.RemoveElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Коллекция пуста!");
        }

        [TestMethod]
        public void u16()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n111111\n1000\n");
            uiTree.AddElement();

            SetConsoleOutput();
            SetConsoleInput("1\n"); 
            uiTree.RemoveElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Элементы:");
            StringAssert.Contains(output, "Номер для удаления:");
            StringAssert.Contains(output, "Удалено");
            StringAssert.Contains(output, "Осталось: 0");
        }

        [TestMethod]
        public void u17()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n111111\n1000\n");
            uiTree.AddElement();
            SetConsoleOutput(); 
            SetConsoleInput("999\n2\n0\n-1\n");
            uiTree.RemoveElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Элементы:");
            StringAssert.Contains(output, "Номер для удаления:");
        }

        [TestMethod]
        public void u18()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n123456\n1000\n");
            uiTree.AddElement();
            SetConsoleOutput(); 
            SetConsoleInput("1\n123456\n1000\n");
            uiTree.FindElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип для поиска");
            StringAssert.Contains(output, "Элемент найден");
        }

        [TestMethod]
        public void u19()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleOutput();
            SetConsoleInput("1\n999999\n5000\n");
            uiTree.FindElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип для поиска");
            StringAssert.Contains(output, "Элемент не найден");
        }
        [TestMethod]
        public void u20()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleOutput();
            SetConsoleInput("2\n654321\n5000\nКассир\nМагазин\n1234\n");
            uiTree.FindElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип для поиска");
            StringAssert.Contains(output, "Элемент не найден");
        }
        [TestMethod]
        public void u21()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleOutput();
            SetConsoleInput("3\n987654\n15000\nПоставщик\nПолучатель\n25\n");
            uiTree.FindElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип для поиска");
            StringAssert.Contains(output, "Элемент не найден");
        }
        [TestMethod]
        public void u22()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleOutput();
            SetConsoleInput("4\n456789\n3000\nПетров\nОплата услуг\n");
            uiTree.FindElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Тип для поиска");
            StringAssert.Contains(output, "Элемент не найден");
        }
        public void u23()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n111111\n1000\n");
            uiTree.RemoveElement();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Коллекция пуста!");
        }

        [TestMethod]
        public void u24()
        {
            SetConsoleOutput();
            uiTree.DeepClone();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Коллекция пуста!");
        }

        [TestMethod]
        public void u25()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n111111\n1000\n");
            uiTree.AddElement();
            SetConsoleOutput(); 
            uiTree.DeepClone();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Глубокий клон создан");
            StringAssert.Contains(output, "Элементов:");
        }

        [TestMethod]
        public void u26()
        {
            SetConsoleOutput();
            uiTree.ShallowCopy();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Коллекция пуста!");
        }

        [TestMethod]
        public void u27()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n111111\n1000\n");
            uiTree.AddElement();
            SetConsoleOutput(); 
            uiTree.ShallowCopy();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Поверхностная копия создана");
            StringAssert.Contains(output, "Элементов:");
        }

        [TestMethod]
        public void u28()
        {
            SetConsoleOutput();
            uiTree.Clear();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Коллекция очищена");
        }
        [TestMethod]
        public void u29()
        {
            SetConsoleOutput();
            uiTree.ShowAll();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Коллекция пуста!");
        }
        [TestMethod]
        public void u30()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n111111\n1000\n");
            uiTree.AddElement();
            SetConsoleInput("1\n222222\n2000\n");
            uiTree.AddElement();
            SetConsoleInput("1\n333333\n3000\n");
            uiTree.AddElement();
            SetConsoleOutput();
            uiTree.ShowAll();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Элементов:");
            StringAssert.Contains(output, "111111");
            StringAssert.Contains(output, "222222");
            StringAssert.Contains(output, "333333");
        }

        [TestMethod]
        public void u31()
        {
            SetConsoleOutput();
            uiTree.Balance();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Дерево сбалансировано!");
        }

        [TestMethod]
        public void u32()
        {
            SetConsoleOutput();
            uiTree.CreateEmpty();
            SetConsoleInput("1\n111111\n1000\n");
            uiTree.AddElement();
            SetConsoleOutput(); 
            uiTree.Balance();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "Дерево сбалансировано!");
        }
        [TestMethod]
        public void u33()
        {
            SetConsoleOutput();
            uiTree.DemoICollection();
            string output = GetConsoleOutput();
            StringAssert.Contains(output, "=== ICollection===");
            StringAssert.Contains(output, "Count:");
            StringAssert.Contains(output, "IsReadOnly:");
            StringAssert.Contains(output, "Add:");
            StringAssert.Contains(output, "Contains:");
            StringAssert.Contains(output, "Remove:");
        }
    }
}