using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var list = new List<int>();
        for (int n = 0; n <= 100; n++)
        {
            if (n % 12 == 0) list.Add(n);
        }
        Console.WriteLine(string.Join(",", list));
    }
}
;

