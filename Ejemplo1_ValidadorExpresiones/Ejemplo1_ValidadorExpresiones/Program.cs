using Ejemplo1_ValidadorExpresiones;

string[] expressions =
{
    "(a + b) * {c - d}",
    "(a + { b })",
    "(a + { b )",
    "{ { ( ) } }",
    ")",
    ""
};

foreach(string expr in expressions)
{
    string result = IsValid(expr) ? "Valida" : "Invalida";
    Console.WriteLine($"\"{expr}\" -> {result}");
}

Console.ReadKey();

static bool IsValid(string expression)
{
    CharStack stack = new CharStack();

    foreach (char c in expression)
    {
        if(c == '(' || c == '{')
        {
            stack.Push(c);
        }
        else if(c == ')')
        {
            Char? eltope = stack.Peek();
            if(eltope == null || eltope == ')')
            {
                return false;
            } else if(eltope == '(')
            {
                stack.Pop();
            }
        }
        else if(c == '}')
        {
            Char? eltope = stack.Peek();
            if (eltope == '{')
            {
                stack.Pop();
            }
            else if (eltope == null || eltope == '}')
            {
                return false;
            }
        }
    }
    return stack.IsEmpty;
}