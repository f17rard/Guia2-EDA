using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Text;

namespace Ejemplo1_ValidadorExpresiones
{
    internal class CharStack
    {
        private StackNode? top;
        private int size;

        public CharStack()
        {
            top = null;
            size = 0;
        }

        public int Size { get { return size; } }
        public bool IsEmpty { get { return top == null; } }

        public void Push(Char c, int index)
        {
            StackNode newNode = new StackNode(c, index);
            newNode.Below = top;
            top = newNode;
            size++;
        }

        public char? Pop()
        {
            if (IsEmpty)
            {
                Console.WriteLine("La listá está vacia");
                return null;
            }
            char removed = top.Value;
            top = top.Below;
            size--;
            return removed;
        }

        public StackNode? Peek()
        {
            if (IsEmpty) return null;
            return top;
        }
    }
}
