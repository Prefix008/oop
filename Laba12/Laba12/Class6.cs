using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Laba12
{
    public class JournalEntry
    {
        public string CollectionName { get; set; }
        public ChangeType ChangeType { get; set; }
        public string ObjectData { get; set; }  
        public JournalEntry(string collectionName, ChangeType changeType, string objectData)
        {
            CollectionName = collectionName;
            ChangeType = changeType;
            ObjectData = objectData;
        }
        public override string ToString()
        {
            return $"Коллекция: {CollectionName}  Изменение: {ChangeType,-20}   Объект: {ObjectData}";
        }
    }
   
}
