using System;
using System.Collections.Generic;

class Program
{
    static double? lastResult = null;
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Enhanced Calculator!");

        while (true)
        {
            Console.WriteLine("\nAvailable operations:");
            Console.WriteLine("1. Addition (+)");
            Console.WriteLine("2. Subtraction (-)");
            Console.WriteLine("3. Multiplication (*)");
            Console.WriteLine("4. Division (/)");
            Console.WriteLine("5. Exit");

            Console.Write("Choose operation (1-5): ");
            string choice = Console.ReadLine();

            if (choice == "5") break;

            try
            {
                List<double> numbers = GetNumbers();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Result: {string.Join(" + ", numbers)} = {Add(numbers)}");
                        break;
                    case "2":
                        Console.WriteLine($"Result: {string.Join(" - ", numbers)} = {Subtract(numbers)}");
                        break;
                    case "3":
                        Console.WriteLine($"Result: {string.Join(" * ", numbers)} = {Multiply(numbers)}");
                        break;
                    case "4":
                        Console.WriteLine($"Result: {string.Join(" / ", numbers)} = {Divide(numbers)}");
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please select 1-5.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter valid numbers!");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Cannot divide by zero!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        Console.WriteLine("Thank you for using the calculator!");
    }

    static List<double> GetNumbers()
    {
        List<double> numbers = new List<double>();
        Console.WriteLine("Enter numbers (type 'done' when finished):");
        
        while (true)
        {
            Console.Write("Enter a number or 'done': ");
            string input = Console.ReadLine();
            
            if (input.ToLower() == "done")
            {
                if (numbers.Count < 2)
                {
                    Console.WriteLine("Please enter at least 2 numbers.");
                    continue;
                }
                break;
            }
            
            if (double.TryParse(input, out double number))
            {
                numbers.Add(number);
            }
            else
            {
                Console.WriteLine("Invalid number, please try again.");
            }
        }
        
        return numbers;
    }

    static double Add(List<double> numbers)
    {
        double result = 0;
        foreach (double num in numbers) result += num;
        return result;
    }

    static double Subtract(List<double> numbers)
    {
        double result = numbers[0];
        for (int i = 1; i < numbers.Count; i++) result -= numbers[i];
        return result;
    }

    static double Multiply(List<double> numbers)
    {
        double result = 1;
        foreach (double num in numbers) result *= num;
        return result;
    }

    static double Divide(List<double> numbers)
    {
        double result = numbers[0];
        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] == 0) throw new DivideByZeroException();
            result /= numbers[i];
        }
        return result;
    }
}
