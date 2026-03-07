using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba12
{
    public class CollectionHandlerEventArgs : EventArgs
    {
        public string? CollectionName { get; set; }
        public ChangeType ChangeType { get; set; }
        public object? ChangedObject { get; set; }
        public CollectionHandlerEventArgs(string? collectionName, ChangeType changeType, object? changedObject)
        {
            CollectionName = collectionName;
            ChangeType = changeType;
            ChangedObject = changedObject;
        }
        public override string ToString()
        {
            return $"Коллекция: {CollectionName} Изменение: {ChangeType} Объект: {ChangedObject}";
        }
    }
}
