using System;
using System.Collections.Generic;
namespace MyApp;

class Program
{

    static void Main(string[] args)
    {
        HashSet<int> unique = new HashSet<int> { 1, 2, 2, 3 };

        Console.WriteLine(unique.Count);     // 3 – дубликат 2 не добавился
        Console.WriteLine(unique.Add(2));    // False – уже есть
        Console.WriteLine(unique.Add(4));    // True – добавлен
        Console.WriteLine(unique.Contains(3)); // True
    }
}



