using System;
using System.Collections.Generic;
using System.Text;

namespace Ejemplo1_ValidadorExpresiones
{
    internal class StackNode
    {
        public char Value { get; set; }
        public StackNode? Below { get; set; }
        public int Index { get; set; }

        public StackNode(char data, int index)
        {
            this.Value = data;
            this.Index = index;
            Below = null;
        }
    }
}
