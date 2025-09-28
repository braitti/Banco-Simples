using System;
using System.Collections.Generic;

namespace Prova2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<char, char> x = new Dictionary<char, char>();
    
            x.Add('@', 'a');
            x.Add('3', 'e');
            x.Add('1', 'i');
            x.Add('0', 'o');
            x.Add('%', 'u');
            Console.Write("Digite a frase: ");
            string z = Console.ReadLine();
            string y = z;
            foreach (KeyValuePair<char, char> item in x)
            {
                y = y.Replace(item.Key, item.Value);
            }
            Console.WriteLine("Resultado: {0}", z);
            Console.ReadLine();
        }
    }
}
