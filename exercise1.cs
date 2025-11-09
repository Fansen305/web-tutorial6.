using System;

class Program
{
    static void Main()
    {
        int i = 0;
        for(; i <= 10;i++)
        {
            Console.Write(i);
            if (i < 10) Console.Write(",");
            
        }
        Console.WriteLine();
    }
}
