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
    string result = IsValidWithReport(expr) ? "Valida" : "Invalida";
    Console.WriteLine($"\"{expr}\" -> {result}");
}

Console.ReadKey();

static bool IsValidWithReport(string expression)
{
    CharStack stack = new CharStack();

    int Index = 0;
    foreach (char c in expression)
    {
        if(c == '(' || c == '{')
        {
            stack.Push(c);
            Index++;
        }
        else if(c == ')')
        {
            Char? eltope = stack.Peek();
            if (eltope == null || eltope == ')')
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
        Index++;
    }
    return stack.IsEmpty;
}