using System;

internal class Program
{
    private static void Main()
    {
        Console.Write("Input the first number: ");
        if (!double.TryParse(Console.ReadLine(), out double num1))
        {
            Console.WriteLine("Invalid number format.");
            return;
        }

        Console.Write("Enter an operator (+, -, *, /): ");
        string option = Console.ReadLine().Trim();

        Console.Write("Input the second number: ");
        if (!double.TryParse(Console.ReadLine(), out double num2))
        {
            Console.WriteLine("Invalid number format.");
            return;
        }

        double result;
        switch (option)
        {
            case "+":
                result = num1 + num2;
                break;
            case "-":
                result = num1 - num2;
                break;
            case "*":
                result = num1 * num2;
                break;
            case "/":
                if (num2 == 0)
                {
                    Console.WriteLine("Cannot divide by zero!");
                    return;
                }
                result = num1 / num2;
                break;
            default:
                Console.WriteLine("Invalid operator. Use +, -, *, or /.");
                return;
        }

        Console.WriteLine($"Result: {result}");
    }
}