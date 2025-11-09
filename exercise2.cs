using System;

class Program
{
    static void Main()
    {
        int i = 0;
        while (i <= 10)
        {
            Console.Write(i);
            if (i < 10) Console.Write(",");
            i++;
        }
        Console.WriteLine();
    }
}
