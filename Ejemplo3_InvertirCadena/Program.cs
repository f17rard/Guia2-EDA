using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        string[] pruebas = { "hola", "radar", "anilina", "AMOR", "Ala", "a", "" };

        Console.WriteLine("--- EVALUANDO CASOS DE PRUEBA DE LA ESEN ---");
        foreach (var texto in pruebas)
        {
            string invertida = ReverseString(texto);
            bool esPalindromo = IsPalindrome(texto);
            Console.WriteLine($"Entrada: \"{texto}\" | Invertida: \"{invertida}\" | ¿Palíndromo?: {esPalindromo}");
        }
    }

    static string ReverseString(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        Stack<char> pila = new Stack<char>();


        foreach (char c in text)
        {
            pila.Push(c);
        }

        var constructorTexto = new System.Text.StringBuilder();

        while (pila.Count > 0)
        {
            var caracter = pila.Pop();
            constructorTexto.Append(caracter);
        }

        return constructorTexto.ToString();
    }

    static bool IsPalindrome(string text)
    {
        if (text == null) 
        {
            return false;
        } else if (text.Count() == 1)
        {
            Console.WriteLine("Palabra de 1 caracter");
            return false;
        }
    
        string texto = text.ToLower();
        if (ReverseString(texto) == text)
        {
            return true;
        }
        return false;
    }
}