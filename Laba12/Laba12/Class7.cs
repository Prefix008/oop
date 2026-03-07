using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba12
{
    public class Journal
    {
        private List<JournalEntry> entries;
        public string JournalName { get; set; }
        public Journal(string name = "Журнал")
        {
            JournalName = name;
            entries = new List<JournalEntry>();
        }
        public void HandleCollectionEvent(object source, CollectionHandlerEventArgs args)
        {
            JournalEntry entry = new JournalEntry(args.CollectionName ?? "null", args.ChangeType, args.ChangedObject?.ToString() ?? "null");
            entries.Add(entry);
        }
        public void PrintJournal()
        {
            Console.WriteLine($"\n--------------------ЖУРНАЛ: {JournalName} ---------------");
            if (entries.Count == 0)
            {
                Console.WriteLine("Журнал пуст");
                return;
            }
            Console.WriteLine($"Всего записей: {entries.Count}");
            Console.WriteLine(new string('-', 80));
            for (int i = 0; i < entries.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {entries[i]}");
            }
            Console.WriteLine(new string('-', 80));
        }
        public void Clear()
        {
            entries.Clear();
        }
    }
}
