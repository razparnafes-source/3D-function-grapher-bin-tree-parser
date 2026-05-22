using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array1
{
    class BinTreeNode<T>
    {
        private BinTreeNode<T> right;
        private BinTreeNode<T> left;
        private T info;
        public BinTreeNode(BinTreeNode<T> i,T x, BinTreeNode<T> j)
        {
            left = i;
            info = x;
            right = j;
        }
        public BinTreeNode(T x)
        {
            left = null;
            info = x;
            right = null;
        }
        public T GetInfo()
        {
            return info;
        }
        public void SetInfo(T x)
        {
            info = x;
        }
        public BinTreeNode<T> GetRight()
        {
            return right;
        }
        public BinTreeNode<T> GetLeft()
        {
            return left;
        }
        public void SetRight(BinTreeNode<T> i)
        {
            right = i;
        }
        public void SetLeft(BinTreeNode<T> i)
        {
            left = i;
        }
        public override string ToString()
        {
            return this.info.ToString();
        }
    }
}
