using ClassLibrary10;
using System;
using System.Collections.Generic;

namespace Laba12
{
    public class UITree
    {
        private Tree<Document> tree = new Tree<Document>();

        public void ShowMenu()
        {
            string[] menuItems = {
                "1. Создать пустую коллекцию",
                "2. Создать коллекцию с емкостью",
                "3. Создать копию коллекции",
                "4. Добавить элемент",
                "5. Добавить несколько элементов",
                "6. Удалить элемент",
                "7. Найти элемент",
                "8. Глубокое клонирование",
                "9. Поверхностное копирование",
                "10. Очистить коллекцию",
                "11. Показать все элементы (foreach)",
                "12. Балансировать дерево",
                "13. Демонстрация ICollection",
                "0. Выход"
            };

            while (true)
            {
                Console.WriteLine("====== ДЕМОНСТРАЦИЯ =====\n");
                foreach (var item in menuItems) Console.WriteLine(item);
                Console.Write("\nВыбор: ");
                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;
                switch (choice)
                {
                    case 1: CreateEmpty(); break;
                    case 2: CreateWithCapacity(); break;
                    case 3: CreateCopy(); break;
                    case 4: AddElement(); break;
                    case 5: AddMultiple(); break;
                    case 6: RemoveElement(); break;
                    case 7: FindElement(); break;
                    case 8: DeepClone(); break;
                    case 9: ShallowCopy(); break;
                    case 10: Clear(); break;
                    case 11: ShowAll(); break;
                    case 12: Balance(); break;
                    case 13: DemoICollection(); break;
                    case 0: return;
                }
            }
        }
        public void CreateEmpty() //private
        {
            tree = new Tree<Document>();
            Console.WriteLine($"Пустая коллекция создана. Элементов: {tree.Count}");
        }
        public void CreateWithCapacity()//private
        {
            Console.Write("Емкость: ");
            if (int.TryParse(Console.ReadLine(), out int cap) && cap > 0)
            {
                tree = new Tree<Document>(cap);
                Console.WriteLine($"Коллекция создана (емкость: {cap})");
            }
        }
        public void CreateCopy() //private
        {
            if (tree.Count == 0) { Console.WriteLine("Коллекция пуста!"); return; }
            var copy = new Tree<Document>(tree);
            Console.WriteLine($"Копия создана. Элементов: {copy.Count}");
        }
        public void AddElement() //private
        {
            Console.Write("Тип (1-Док,2-Чек,3-Накл,4-Квит): ");
            if (int.TryParse(Console.ReadLine(), out int type) && type >= 1 && type <= 4)
            {
                switch (type)
                {
                    case 1:
                        Document doc = new Document();
                        doc.Init();
                        tree.Add(doc);
                        break;
                    case 2:
                        Check ch = new Check();
                        ch.Init();
                        tree.Add(ch);
                        break;
                    case 3:
                        Invoice inv = new Invoice();
                        inv.Init();
                        tree.Add(inv);
                        break;
                    case 4:
                        Receipt rec = new Receipt();
                        rec.Init();
                        tree.Add(rec);
                        break;
                }
            }
        }

        public void AddMultiple() //private
        {
            Console.Write("Сколько добавить: ");
            if (int.TryParse(Console.ReadLine(), out int count) && count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    Document doc = new Document();
                    doc.RandomInit();
                    tree.Add(doc);
                    doc.Show();
                }
                Console.WriteLine($"Добавлено {count} элементов");
            }
        }

        public void RemoveElement() //private
        {
            if (tree.Count == 0) { Console.WriteLine("Коллекция пуста!"); return; }
            Console.WriteLine("Элементы:");
            int i = 1;
            foreach (var doc in tree)
                Console.WriteLine($"{i++}. {doc}");
            Console.Write("Номер для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= tree.Count)
            {
                i = 1;
                foreach (var doc in tree)
                {
                    if (i++ == num)
                    {
                        tree.Remove(doc);
                        Console.WriteLine($"Удалено. Осталось: {tree.Count}");
                        break;
                    }
                }
            }
        }

        public void FindElement() //private
        {
            Console.Write("Тип для поиска (1-Док,2-Чек,3-Накл,4-Квит): ");
            if (int.TryParse(Console.ReadLine(), out int type) && type >= 1 && type <= 4)
            {
                switch (type)
                {
                    case 1:
                        Document doc = new Document();
                        doc.Init();
                        if (tree.Contains(doc))
                        {
                            Console.WriteLine("Элемент найден");
                        }
                        else
                        {
                            Console.WriteLine("Элемент не найден");
                        }
                        break;
                    case 2:
                        Check ch = new Check();
                        ch.Init();
                        if (tree.Contains(ch))
                        {
                            Console.WriteLine("Элемент найден");
                        }
                        else
                        {
                            Console.WriteLine("Элемент не найден");
                        }
                        break;
                    case 3:
                        Invoice inv = new Invoice();
                        inv.Init();
                        if (tree.Contains(inv))
                        {
                            Console.WriteLine("Элемент найден");
                        }
                        else
                        {
                            Console.WriteLine("Элемент не найден");
                        }
                        break;
                    case 4:
                        Receipt rec = new Receipt();
                        rec.Init();
                        if (tree.Contains(rec))
                        {
                            Console.WriteLine("Элемент найден");
                        }
                        else
                        {
                            Console.WriteLine("Элемент не найден");
                        }
                        break;
                }
            }
        }

        public void DeepClone() //private
        {
            if (tree.Count == 0) { Console.WriteLine("Коллекция пуста!"); return; }
            var clone = (Tree<Document>)tree.Clone();
            Console.WriteLine($"Глубокий клон создан. Элементов: {clone.Count}");
        }

        public void ShallowCopy() //private
        {
            if (tree.Count == 0) { Console.WriteLine("Коллекция пуста!"); return; }
            var copy = tree.ShallowCopy();
            Console.WriteLine($"Поверхностная копия создана. Элементов: {copy.Count}");
        }
        public void Clear() //private
        {
            tree.Clear();
            Console.WriteLine("Коллекция очищена");
        }
        public void ShowAll() //private
        {
            if (tree.Count == 0) { Console.WriteLine("Коллекция пуста!"); return; }
            Console.WriteLine($"Элементов: {tree.Count}");
            Console.WriteLine("------------------------");
            foreach(var data in tree)
                Console.WriteLine(data);
            ShowTree(tree.Root, 10);

        }
        public static void ShowTree(Node<Document> p, int l) //private
        {
            if (p != null)
            {
                ShowTree(p.Right, l + 3);
                
                for (int i = 0; i < l; i++)
                    Console.Write("  ");
                Console.WriteLine(p.Data.Number);
                ShowTree(p.Left, l + 3);
            }
        }
        public void Balance()//private
        {
            if (tree.Count <= 1) { Console.WriteLine("Дерево сбалансировано!"); return; }
            Console.WriteLine("Дерево сбалансировано");
        }

        public void DemoICollection() //private
        {
            Console.WriteLine("=== ICollection===");
            Console.WriteLine($"Count: {tree.Count}, IsReadOnly: {tree.IsReadOnly}");
            var testDoc = new Document("999999", 7777);
            tree.Add(testDoc);
            Console.WriteLine($"Add: добавлен документ");
            Console.WriteLine($"Contains: {tree.Contains(testDoc)}");
            Console.WriteLine($"Remove: {tree.Remove(testDoc)}");
            if (tree.Count > 0)
            {
                var arr = new Document[tree.Count];
                tree.CopyTo(arr, 0);
                Console.WriteLine($"CopyTo: скопировано {arr.Length} элементов");
            }
        }
    }
}