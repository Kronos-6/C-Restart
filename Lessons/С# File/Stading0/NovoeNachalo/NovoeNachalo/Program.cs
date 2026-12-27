using System;
using System.Collections.Generic;
namespace MyApp;

class Program
{

    static void Main(string[] args)
    {
        List<string> tasks = new List<string>()
        {
            "Открыть проект",
            "Сделать зарядку",
            "Прочитать главу"
        };
        tasks.Add("Повторить List<T>");
        tasks.Insert(1, "Проверить сборку");
        tasks.Remove("Сделать зарядку");
        Console.WriteLine(tasks.Count);
        for(int i  = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i+1}. {tasks[i]}");
        }
        if(tasks.Contains("Повторить List<T>"))
        {
            Console.WriteLine("Элемент Повторить List<T>, в списке есть");
        }
        else
        {
            Console.WriteLine("Элемента Повторить List<T> в списке нет");
        }
    }
}



