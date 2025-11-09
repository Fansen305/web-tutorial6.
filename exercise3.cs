using System;

class Program
{
    static void Main()
    {
        int i = 0;
        do
        {
            Console.Write(i);
            if (i < 10) Console.Write(",");
            i++;
        } while (i <= 10);
        Console.WriteLine();
    }
}
