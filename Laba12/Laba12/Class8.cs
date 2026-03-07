using System;
using System.Collections.Generic;
using ClassLibrary10;

namespace Laba12
{
    public class Demonstration
    {
        private NewTree<Document> collection1;
        private NewTree<Document> collection2;
        private Journal journal1;
        private Journal journal2;
        private Random rnd;

        public Demonstration()
        {
            collection1 = new NewTree<Document>("Коллекция 1");
            collection2 = new NewTree<Document>("Коллекция 2");
            journal1 = new Journal("Журнал 1");
            journal2 = new Journal("Журнал 2");
        }
        private void SubscribeJournals()
        {
            collection1.CollectionCountChanged += journal1.HandleCollectionEvent;
            collection1.CollectionReferenceChanged += journal1.HandleCollectionEvent;

            collection1.CollectionReferenceChanged += journal2.HandleCollectionEvent;
            collection2.CollectionReferenceChanged += journal2.HandleCollectionEvent;
            Console.WriteLine("Журналы подписаны на события");
        }
        private Document CreateRandomDocument()
        {
            Document doc = new Document();
            doc.RandomInit();
            return doc;
        }
        private Document CreateDocument(string number, int amount)
        {
            return new Document(number, amount);
        }
        private void AddElements()
        {
            Console.WriteLine("\n-----------ДОБАВЛЕНИЕ ЭЛЕМЕНТОВ-------");
            Console.WriteLine("\nДобавление элементов в Коллекцию 1:");
            for (int i = 0; i < 5; i++)
            {
                Document doc = CreateRandomDocument();
                Console.Write($"   Добавление {i + 1}: ");
                collection1.Add(doc);
                Console.WriteLine($"{doc}");
            }
            Console.WriteLine("\nДобавление элементов в Коллекцию2:");
            for (int i = 0; i < 3; i++)
            {
                Document doc = CreateRandomDocument();
                Console.Write($"   Добавление {i + 1}: ");
                collection2.Add(doc);
                Console.WriteLine($"{doc}");
            }
            /*Console.WriteLine("\nAddDefaults в Коллекцию 2:");
            collection2.AddDefaults();
            collection2.AddDefaults();*/
        }
        private void ReplaceElements()
        {
            Console.WriteLine("\n--------------ЗАМЕНА ЭЛЕМЕНТОВ-----------");
            if (collection1.Count >= 3)
            {
                Console.WriteLine($"\n Замена элемента в Коллекции 1:");
                Console.WriteLine($"   Было: collection1[1] = {collection1[1]}");
                Document leftNeighbor = collection1[0];
                Document rightNeighbor = collection1[2];
                int newAmount = (leftNeighbor.Amount + rightNeighbor.Amount) / 2;
                string newNumber = ((int.Parse(leftNeighbor.Number) + int.Parse(rightNeighbor.Number)) / 2).ToString();
                Document newDoc = CreateDocument(newNumber, newAmount);
                try
                {
                    Console.WriteLine($"   Ставим: collection1[1] = {newDoc}");
                    collection1[1] = newDoc;
                    Console.WriteLine($"   Стало: collection1[1] = {collection1[1]}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            if (collection2.Count >= 2)
            {
                Console.WriteLine($"\n Замена элемента в Коллекции 2:");
                Console.WriteLine($"   Было: collection2[0] = {collection2[0]}");
                Document newDoc = CreateRandomDocument();
                try
                {
                    Console.WriteLine($"   Ставим: collection2[0] = {newDoc}");
                    collection2[0] = newDoc;
                    Console.WriteLine($"   Стало: collection2[0] = {collection2[0]}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        private void RemoveElements()
        {
            Console.WriteLine("\n----------УДАЛЕНИЕ ЭЛЕМЕНТОВ --------");
            if (collection1.Count > 0)
            {
                Console.WriteLine($"\n Удаление по значению из Коллекции 1:");
                Document docToRemove = collection1[0];
                Console.WriteLine($"   Удаляем: {docToRemove}");
                bool removed = collection1.Remove(docToRemove);
                Console.WriteLine($"   Результат: {(removed ? "удалено" : "не удалено")}");
            }
            if (collection2.Count > 1)
            {
                Console.WriteLine($"\n Удаление по значению из Коллекции 2:");
                Document docToRemove = collection2[1];
                Console.WriteLine($"   Удаляем: {docToRemove}");
                bool removed = collection2.Remove(docToRemove);
                Console.WriteLine($"   Результат: {(removed ? "удалено" : "не удалено")}");
            }
            Console.WriteLine($"\nПопытка удалить несуществующий элемент:");
            Document nonExistent = CreateDocument("999999", 999999);
            bool result = collection2.Remove(nonExistent);
            Console.WriteLine($"   Удаление несуществующего элемента: {(result ? "удалено" : "не удалено")}");
        }
        public void ShowAll() //private
        {
            Console.WriteLine("\n-----------Вывод коллекции 1-------------\n");
            if (collection1.Count == 0) { Console.WriteLine("Коллекция пуста!"); return; }
            Console.WriteLine($"Элементов: {collection1.Count}");
            Console.WriteLine("------------------------");
            foreach (var data in collection1)
                Console.WriteLine(data);
            ShowTree(collection1.Root, 10);

            Console.WriteLine("\n-----------Вывод коллекции 2-------------\n");
            if (collection2.Count == 0) { Console.WriteLine("Коллекция пуста!"); return; }
            Console.WriteLine($"Элементов: {collection2.Count}");
            Console.WriteLine("------------------------");
            foreach (var data in collection2)
                Console.WriteLine(data);
            ShowTree(collection2.Root, 10);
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
        public void Run()
        {
            Console.WriteLine("----------ДЕМОНСТРАЦИЯ РАБОТЫ NewTree С СОБЫТИЯМИ-----------");
            SubscribeJournals();
            AddElements();
            ShowAll();
            RemoveElements();
            ShowAll();
            ReplaceElements();
            ShowAll();
            Console.WriteLine("\n----------ВЫВОД ДАННЫХ ЖУРНАЛОВ------------- ");
            journal1.PrintJournal();
            journal2.PrintJournal();
        }
    }
}