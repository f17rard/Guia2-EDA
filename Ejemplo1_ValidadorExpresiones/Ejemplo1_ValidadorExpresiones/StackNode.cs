using System;
using System.Collections.Generic;
using System.Text;

namespace Ejemplo1_ValidadorExpresiones
{
    internal class StackNode
    {
        public char Value { get; set; }
        public StackNode? Below { get; set; }

        public StackNode(char data)
        {
            this.Value = data;
            Below = null;
        }
    }
}
