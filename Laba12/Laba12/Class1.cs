using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba12
{
    public class Node<T>
    {
        private T data;
        private Node<T>? left = null;
        private Node<T>? right = null;
        private int height = 1;
        public Node(T data)
        { 
            this.data = data;
        }
        public T Data
        {
            get
            {
                return data;
            }
            set
            { 
                data = value;
            }
        }
        public Node<T> Left
        {
            get
            {
                return left;
            }
            set
            {
                left = value;
            }
        }
        public Node<T> Right
        {
            get
            {
                return right;
            }
            set
            {
                right = value;
            }
        }
        public int Height
        {
            get { return height; }
            set { height = value; }
        }
    }
}
