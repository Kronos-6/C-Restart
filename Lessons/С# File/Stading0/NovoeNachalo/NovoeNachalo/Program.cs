using System;

namespace MyApp;

class Program
{
    enum Operation
    {
        Add,
        Subtract,
        Multiply,
        Divide
    }
    static void Main(string[] args)
    {
        int a = 10;
        int b = 3;
        int conclusion = 0;
        Operation op = Operation.Multiply;
        switch (op)
        {
            case Operation.Add: conclusion = a + b; break;
            case Operation.Subtract: conclusion = a - b; break;
            case Operation.Multiply: conclusion = a * b; break;
            case Operation.Divide: conclusion = a / b; break;
            default: Console.WriteLine("Неизвестная операция"); break; //не просил отключать вывод ниже если окажется неизвестное действие
        }
        Console.WriteLine($"Значение вычесления: {conclusion}");
        Console.WriteLine(Operation.Multiply);
        Console.WriteLine((int)op);
    }
}



