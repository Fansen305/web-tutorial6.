using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine("Simple Calculator (+ - * /)");
        Console.WriteLine("Press Ctrl+C to exit; otherwise it will keep running.\n");

        while (true)
        {
            // ---- Preventive input validation (if/else + TryParse) ----
            Console.Write("Enter first number: ");
            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double a))
            {
                Console.WriteLine("Please enter a numnber!"); // Keep original 'numnber' misspelling as in the PDF
                Console.WriteLine();
                continue;
            }

            Console.Write("Enter operator (+ - * /): ");
            string? opStr = Console.ReadLine();
            if (string.IsNullOrEmpty(opStr) || opStr.Length != 1)
            {
                Console.WriteLine("Please enter correct operator: + - * / ");
                Console.WriteLine();
                continue;
            }
            char c = opStr[0];
            if (!(c == '+' || c == '-' || c == '*' || c == '/'))
            {
                Console.WriteLine("Please enter correct operator: + - * / ");
                Console.WriteLine();
                continue;
            }

            Console.Write("Enter second number: ");
            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double b))
            {
                Console.WriteLine("Please enter a numnber!");
                Console.WriteLine();
                continue;
            }

            // ---- Computation phase (try/catch/finally, multiple exception types) ----
            try
            {
                double result = c switch
                {
                    '+' => a + b,
                    '-' => a - b,
                    '*' => a * b,
                    '/' => Divide(a, b), // May throw DivideByZeroException
                    _ => throw new InvalidOperationException("Unsupported operator.")
                };

                // Output format consistent with the exercise; division rounded to 2 decimals
                if (c == '/')
                {
                    Console.WriteLine($"{a} / {b} = {Math.Round(result, 2)}");
                }
                else
                {
                    Console.WriteLine($"{a} {c} {b} = {result}");
                }
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Number too large/small: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Input format error: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Catch any unexpected exceptions
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
            finally
            {
                // Print a separator line regardless of success or failure
                Console.WriteLine(new string('-', 32));
            }
        }
    }

    // Separate division function to demonstrate throwing a specific exception
    private static double Divide(double x, double y)
    {
        if (y == 0.0)
            throw new DivideByZeroException("Division by zero is not allowed.");
        return x / y;
    }
}
