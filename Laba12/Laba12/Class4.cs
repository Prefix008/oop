using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary10;
namespace Laba12
{
    public enum ChangeType
    {
        ADD,
        REMOVE,
        REFERENCE_CHANGED
    }
    public delegate void CollectionHandler(object source, CollectionHandlerEventArgs args);
    public class NewTree<T>:Tree<T>
    {
        private string collectionName;
        public string CollectionName
        {
            get { return collectionName; }
            set { collectionName = value; }
        }
        public event CollectionHandler? CollectionCountChanged;
        public event CollectionHandler? CollectionReferenceChanged;
        public NewTree() : base()
        {
            collectionName = "None";
        }
        public NewTree(string name) : base()
        {
            collectionName = name;
        }
        public NewTree(string name, int capacity) : base(capacity)
        {
            collectionName = name;
        }
        public NewTree(NewTree<T> other) : base(other)
        {
            collectionName = other.collectionName;
        }
        public void OnCollectionCountChanged(object source, CollectionHandlerEventArgs e)
        {
            CollectionCountChanged?.Invoke(this, e);
        }
        public void OnCollectionReferenceChanged(object source, CollectionHandlerEventArgs e)
        {
            CollectionReferenceChanged?.Invoke(this, e);
        }
        /*public void AddDefaults()
        {
            if (typeof(T) == typeof(Document)){
                Document doc = new Document();
                doc.RandomInit();
                Add((T)(object)doc);
            }
        }*/
        public override void Add(T? item)
        {
            root = AddElement(root, item);
            OnCollectionCountChanged(this, new CollectionHandlerEventArgs(CollectionName,ChangeType.ADD, item !=null ? item.ToString() : "null"));
        }
        public override bool Remove(T? item)
        {
            bool removed = false;
            root = RemoveNode(root, item, ref removed);
            if (removed) { 
                count--; 
                OnCollectionCountChanged(this, new CollectionHandlerEventArgs(CollectionName, ChangeType.REMOVE, item != null ? item.ToString() : "null")); 
            }
            return removed;
        }
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new Exception($"Индекс {index} вне диапазона");

                int currentIndex = 0;
                foreach (T item in this)
                {
                    if (currentIndex == index)
                        return item;
                    currentIndex++;
                }
                throw new Exception("Элемент не найден");
            }
            set
            {
                if (index < 0 || index >= Count)
                    throw new Exception($"Индекс {index} вне диапазона");

                if (value == null)
                    throw new Exception(nameof(value));

                T oldValue = this[index];
                if (EqualityComparer<T>.Default.Equals(oldValue, value))
                    return;
                if (Contains(value))
                    throw new Exception($"Элемент {value} уже существует");
                T? leftNeighbor = index > 0 ? this[index - 1] : default;
                T? rightNeighbor = index < Count - 1 ? this[index + 1] : default;
                if (leftNeighbor != null)
                {
                    int leftCompare = Comparer<T>.Default.Compare(value, leftNeighbor);
                    if (leftCompare <= 0)
                        throw new Exception($"Значение {value} должно быть больше {leftNeighbor} (левого соседа)");
                }
                if (rightNeighbor != null)
                {
                    int rightCompare = Comparer<T>.Default.Compare(value, rightNeighbor);
                    if (rightCompare >= 0)
                        throw new InvalidOperationException($"Значение {value} должно быть меньше {rightNeighbor} (правого соседа)");
                }
                string oldValueStr = oldValue?.ToString() ?? "null";
                Remove(oldValue);
                Add(value);
                OnCollectionReferenceChanged(this,new CollectionHandlerEventArgs(CollectionName, ChangeType.REFERENCE_CHANGED, value));
            }
        }
    }
}
