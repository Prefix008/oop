using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Collections;

namespace Laba12
{
    public class Tree<T> : IEnumerable<T>, ICloneable, ICollection<T>
    {
        protected Node<T>? root;
        protected int count;
        public Tree() 
        {
            count = 0;
            root = null;
        }
        public Tree(int capacity)
        {
            count = 0;
            root = null;
        }
        public Tree(Tree<T> tree)
        {
            if (tree.root != null)
            {
                root = DeepCopyNode(tree.root);
                count = tree.count;
            }
            else
            {
                count = 0;
                root = null;
            }
        }
        public int Count => count;
        public bool IsReadOnly => false;
        public Node<T>? Root => root;
        public virtual void Add(T item)
        {
            root = AddElement(root, item);

        }
        public bool Contains(T el)
        {
            return Search(el);
        }
        public void Clear()
        {
            root = null;
            count = 0;
        }
        public void CopyTo(T[] array, int arrayIndex)
        {
            if (array == null)
                throw new ArgumentNullException();
            if (arrayIndex < 0)
                throw new ArgumentOutOfRangeException();
            if (array.Length - arrayIndex < count)
                throw new ArgumentException();
            int index = arrayIndex;
            foreach (T item in this)
            {
                array[index++] = item;
            }
        }
        public IEnumerator<T> GetEnumerator()
        {
            return InOrder(root).GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        private IEnumerable<T> InOrder(Node<T> node)
        {
            if (node != null)
            {
                foreach (T item in InOrder(node.Left))
                    yield return item;
                yield return node.Data;
                foreach (T item in InOrder(node.Right))
                    yield return item;
            }
        }
        protected Node<T> AddElement(Node<T> node, T el)
        {
            if (node == null)
            {
                count++;
                return new Node<T>(el);
            }
            int comparison = Comparer<T>.Default.Compare(el, node.Data);
            if (comparison < 0)
                node.Left = AddElement(node.Left, el);
            else if (comparison > 0)
                node.Right = AddElement(node.Right, el);
            else
                return node;
            return BalanceNode(node);
        }
        public Tree<T> ShallowCopy()
        {
            return (Tree<T>)this.MemberwiseClone();
        }
        public object Clone()
        {
            Tree<T> newTree = new Tree<T>();
            if (root != null)
            {
                newTree.root = DeepCopyNode(root);
                newTree.count = this.count;
            }
            return (Tree<T>)newTree;
        }
        private Node<T> DeepCopyNode(Node<T> node)
        {
            if (node == null)
                return null;
            Node<T> newNode = new Node<T>(node.Data);
            newNode.Left = DeepCopyNode(node.Left);
            newNode.Right = DeepCopyNode(node.Right);
            return newNode;
        }
        public bool Search(T el)
        {
            Node<T> current = root;

            while (current != null)
            {
                int comparison = Comparer<T>.Default.Compare(el, current.Data);
                if (comparison == 0) 
                {
                    return true;
                }
                else if (comparison > 0) 
                {
                    current = current.Right;
                }
                else
                {
                    current = current.Left;
                }
            }
            return false; 
        }
        public virtual bool Remove(T item)
        {
            bool removed = false;
            root = RemoveNode(root, item, ref removed);
            if (removed) count--;
            return removed;
        }
        protected Node<T> RemoveNode(Node<T> node, T el, ref bool removed)
        {
            if (node == null)
                return null;

            int comparison = Comparer<T>.Default.Compare(el, node.Data);

            if (comparison < 0)
            {
                node.Left = RemoveNode(node.Left, el, ref removed);
            }
            else if (comparison > 0)
            {
                node.Right = RemoveNode(node.Right, el, ref removed);
            }
            else
            {
                removed = true;
                if (node.Left == null)
                    node = node.Right;
                else if (node.Right == null)
                    node = node.Left;
                else
                {
                    node.Data = FindMinValue(node.Right);
                    node.Right = RemoveNode(node.Right, node.Data, ref removed);
                }
            }
            UpdateHeight(node);
            return BalanceNode(node);
        }
        private T FindMinValue(Node<T> node)
        {
            T minValue = node.Data;

            while (node.Left != null)
            {
                node = node.Left;
                minValue = node.Data;
            }

            return minValue;
        }
        /*public void Balance()
        {
            if (root == null || count <= 1)
                return;
            List<T> elements = new List<T>();
            foreach (T item in this) 
            {
                elements.Add(item);
            }
            root = null;
            root = BuildBalancedTree(elements, 0, elements.Count - 1);
        }*/

        /*private Node<T> BuildBalancedTree(List<T> elements, int start, int end)
        {
            if (start > end)
                return null;
            int mid = (start + end) / 2;
            Node<T> node = new Node<T>(elements[mid]);
            node.Left = BuildBalancedTree(elements, start, mid - 1);
            node.Right = BuildBalancedTree(elements, mid + 1, end);
            return node;
        }
        private T FindMinValue(Node<T> node)
        {
            while (node.Left != null)
                node = node.Left;
            return node.Data;
        }*/
        private int GetHeight(Node<T> node)
        {
            return node?.Height ?? 0;
        }
        private void UpdateHeight(Node<T> node)
        {
            if (node != null)
            {
                node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
            }
        }
        private int GetBalance(Node<T> node)
        {
            return node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
        }
        private Node<T> RotateRight(Node<T> y)
        {
            Node<T> x = y.Left;
            Node<T> T2 = x.Right;
            x.Right = y;
            y.Left = T2;
            UpdateHeight(y);
            UpdateHeight(x);
            return x;
        }
        private Node<T> RotateLeft(Node<T> x)
        {
            Node<T> y = x.Right;
            Node<T> T2 = y.Left;
            y.Left = x;
            x.Right = T2;
            UpdateHeight(x);
            UpdateHeight(y);
            return y;
        }
        private Node<T> BalanceNode(Node<T> node)
        {
            if (node == null)
                return null;
            UpdateHeight(node);
            int balance = GetBalance(node);
            // LL случай
            if (balance > 1 && GetBalance(node.Left) >= 0)
                return RotateRight(node);
            // RR случай
            if (balance < -1 && GetBalance(node.Right) <= 0)
                return RotateLeft(node);
            // LR случай
            if (balance > 1 && GetBalance(node.Left) < 0)
            {
                node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }
            // RL случай
            if (balance < -1 && GetBalance(node.Right) > 0)
            {
                node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }
            return node;
        }
    }
}
