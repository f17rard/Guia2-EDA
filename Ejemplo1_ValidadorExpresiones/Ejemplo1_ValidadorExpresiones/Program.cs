using Ejemplo1_ValidadorExpresiones;

string[] expressions =
{
    "(a + b) * {c - d}",
    "(a + { b })",
    "(a + { b )",
    "{ { ( ) } }",
    ")",
    "",
    "( { a + b"
};

foreach(string expr in expressions)
{
    var aux = IsValidWithReport(expr);
    string result = aux.res ? "Valido" : "Invalido";
    Console.WriteLine($"\"{expr}\" -> {result}{aux.msg}");
}

Console.ReadKey();

static (bool res, string msg) IsValidWithReport(string expression)
{
    CharStack stack = new CharStack();
    int index = 0;

    foreach (char c in expression)
    {
        if (c == '(' || c == '{')
        {
            stack.Push(c, index);
            index++;
        }
        else if(c == ')')
        {
            StackNode? eltope = stack.Peek();
            index++;
            if(eltope == null)
            {
                return (false, $": Se colocó un '{c}' sin abrir");
            }
            else if (eltope.Value != '(')
            {
                return (false, $": Cierre '{c}' no coincide con apertura '{eltope.Value}' en posición {eltope.Index}.");
            } 
            else if(eltope.Value == '(')
            {
                stack.Pop();
            }
        }
        else if(c == '}')
        {
            StackNode? eltope = stack.Peek();
            index++;
            if (eltope == null)
            {
                return (false, $": Se colocó un '{c}' sin abrir");
            }
            else if (eltope.Value == '{')
            {
                stack.Pop();
            }
            else if (eltope.Value != '{')
            {
                return (false, $": Cierre '{c}' no coincide con apertura '{eltope.Value}' en posición {eltope.Index} ");
            }
        }
        else if(expression.Length == index)
        {
            return (false, $": se llego al final con {stack.Size} apertura(s) abiertas.");
        }
        index++;
    }
    return (stack.IsEmpty, "");
}