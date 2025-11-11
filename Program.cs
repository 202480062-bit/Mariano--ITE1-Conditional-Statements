using System;

internal static class Program
{
    private const string MenuDivider = "----------------------------------------";

    private static void Main()
    {
        while (true)
        {
            Console.WriteLine(MenuDivider);
            Console.WriteLine("Select an exercise to run:");
            Console.WriteLine("1. Even or Odd (if)");
            Console.WriteLine("2. Positive or Negative (if/else)");
            Console.WriteLine("3. Category by Age and Income (else-if ladder)");
            Console.WriteLine("4. Pass or Fail (ternary)");
            Console.WriteLine("5. Circle Calculator (switch)");
            Console.WriteLine("X. Exit application");
            Console.Write("Enter your choice: ");

            var choice = Console.ReadLine()?.Trim().ToUpperInvariant();

            if (string.Equals(choice, "X", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Goodbye!");
                return;
            }

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    RunEvenOddExample();
                    break;
                case "2":
                    RunPositiveNegativeExample();
                    break;
                case "3":
                    RunElseIfLadderExample();
                    break;
                case "4":
                    RunTernaryExample();
                    break;
                case "5":
                    RunSwitchExample();
                    break;
                default:
                    Console.WriteLine("Unrecognized option. Please choose a valid entry.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void RunEvenOddExample()
    {
        Console.WriteLine(MenuDivider);
        Console.WriteLine("1.01 if Statement – Even or Odd");

        var number = PromptForInt("Enter a number: ");

        if (number % 2 == 0)
        {
            Console.WriteLine($"The number {number} is even.");
        }
        else
        {
            Console.WriteLine($"The number {number} is odd.");
        }
    }

    private static void RunPositiveNegativeExample()
    {
        Console.WriteLine(MenuDivider);
        Console.WriteLine("1.02 if/else Statement – Positive or Negative");

        var number = PromptForInt("Enter a number: ");

        if (number > 0)
        {
            Console.WriteLine("The number is positive.");
        }
        else if (number < 0)
        {
            Console.WriteLine("The number is negative.");
        }
        else
        {
            Console.WriteLine("The number is zero.");
        }
    }

    private static void RunElseIfLadderExample()
    {
        Console.WriteLine(MenuDivider);
        Console.WriteLine("1.03 else-if Ladder – Category by Age and Income");

        var age = PromptForInt("Enter your age: ");
        var income = PromptForDouble("Enter your monthly income: ");

        if (age is >= 25 and <= 35 && income >= 50_000)
        {
            Console.WriteLine("You're a young professional.");
        }
        else if (age is >= 36 and <= 55 && income >= 70_000)
        {
            Console.WriteLine("You're a middle-aged professional.");
        }
        else if (age >= 56 && income <= 30_000)
        {
            Console.WriteLine("You're a senior citizen.");
        }
        else
        {
            Console.WriteLine("Category: Other.");
        }
    }

    private static void RunTernaryExample()
    {
        Console.WriteLine(MenuDivider);
        Console.WriteLine("1.04 Ternary Operator – Pass or Fail");

        var score = PromptForInt("Enter your score: ");
        var result = score >= 50 ? "Passed" : "Failed";
        Console.WriteLine($"Result: {result}");
    }

    private static void RunSwitchExample()
    {
        Console.WriteLine(MenuDivider);
        Console.WriteLine("1.05 Switch Statement – Circle Calculator");

        while (true)
        {
            Console.WriteLine("A. Area of a circle");
            Console.WriteLine("P. Perimeter of a circle");
            Console.WriteLine("X. Return to main menu");
            Console.Write("Enter your choice: ");

            var choice = Console.ReadLine()?.Trim().ToUpperInvariant();

            switch (choice)
            {
                case "A":
                    CalculateCircleArea();
                    break;
                case "P":
                    CalculateCirclePerimeter();
                    break;
                case "X":
                    return;
                default:
                    Console.WriteLine("Invalid option. Please choose A, P, or X.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void CalculateCircleArea()
    {
        var radius = PromptForDouble("Enter the radius of the circle: ");
        var area = Math.PI * radius * radius;
        Console.WriteLine($"The area of the circle is {area:F2}.");
    }

    private static void CalculateCirclePerimeter()
    {
        var radius = PromptForDouble("Enter the radius of the circle: ");
        var perimeter = 2 * Math.PI * radius;
        Console.WriteLine($"The circumference of the circle is {perimeter:F2}.");
    }

    private static int PromptForInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (int.TryParse(input, out var number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    private static double PromptForDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (double.TryParse(input, out var number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid numeric value.");
        }
    }
}
