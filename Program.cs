//Mariano, Careen Joana
//ITE1 - Conditional Statements

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===========================================");
            Console.WriteLine("   CONDITIONAL STATEMENTS DEMONSTRATION");
            Console.WriteLine("===========================================");
            Console.WriteLine("1. if Statement - Even/Odd Checker");
            Console.WriteLine("2. if-else Statement - Positive/Negative");
            Console.WriteLine("3. else-if Ladder - Professional Category");
            Console.WriteLine("4. Ternary Operator - Pass/Fail");
            Console.WriteLine("5. Switch Statement - Circle Calculator");
            Console.WriteLine("6. Exit");
            Console.WriteLine("===========================================");
            Console.Write("Enter your choice (1-6): ");

            string? mainChoice = Console.ReadLine();

            switch (mainChoice)
            {
                case "1":
                    IfStatementDemo();
                    break;
                case "2":
                    IfElseStatementDemo();
                    break;
                case "3":
                    ElseIfLadderDemo();
                    break;
                case "4":
                    TernaryOperatorDemo();
                    break;
                case "5":
                    SwitchStatementDemo();
                    break;
                case "6":
                    Console.WriteLine("Thank you! Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    // 1.01 if Statement
    static void IfStatementDemo()
    {
        Console.Clear();
        Console.WriteLine("=== if Statement - Even/Odd Checker ===\n");

        while (true)
        {
            Console.Write("Enter a number (or 'q' to quit): ");
            string? input = Console.ReadLine();

            if (input?.ToLower() == "q")
                break;

            if (int.TryParse(input, out int number))
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine($"The {number} you entered is an even number.");
                }
                else
                {
                    Console.WriteLine($"The {number} you entered is an odd number.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
            Console.WriteLine();
        }
    }

    // 1.02 if else Statement
    static void IfElseStatementDemo()
    {
        Console.Clear();
        Console.WriteLine("=== if-else Statement - Positive/Negative ===\n");

        while (true)
        {
            Console.Write("Enter a number (or 'q' to quit): ");
            string? input = Console.ReadLine();

            if (input?.ToLower() == "q")
                break;

            if (int.TryParse(input, out int number))
            {
                if (number > 0)
                {
                    Console.WriteLine("The number is positive");
                }
                else if (number < 0)
                {
                    Console.WriteLine("The number is negative");
                }
                else
                {
                    Console.WriteLine("The number is zero");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
            Console.WriteLine();
        }
    }

    // 1.03 else if Ladder
    static void ElseIfLadderDemo()
    {
        Console.Clear();
        Console.WriteLine("=== else-if Ladder - Professional Category ===\n");

        while (true)
        {
            Console.Write("Enter your age (or 'q' to quit): ");
            string? ageInput = Console.ReadLine();

            if (ageInput?.ToLower() == "q")
                break;

            Console.Write("Enter your monthly income: ");
            string? incomeInput = Console.ReadLine();

            if (int.TryParse(ageInput, out int age) && double.TryParse(incomeInput, out double income))
            {
                if (age >= 25 && age <= 35 && income >= 50000)
                {
                    Console.WriteLine("You're a young professional");
                }
                else if (age >= 36 && age <= 55 && income >= 70000)
                {
                    Console.WriteLine("You're a Middle-aged Professional");
                }
                else if (age >= 56 && income <= 30000)
                {
                    Console.WriteLine("You're a senior citizen");
                }
                else
                {
                    Console.WriteLine("other");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter valid numbers.");
            }
            Console.WriteLine();
        }
    }

    // 1.04 Ternary operator
    static void TernaryOperatorDemo()
    {
        Console.Clear();
        Console.WriteLine("=== Ternary Operator - Pass/Fail ===\n");

        while (true)
        {
            Console.Write("Enter your score (or 'q' to quit): ");
            string? input = Console.ReadLine();

            if (input?.ToLower() == "q")
                break;

            if (int.TryParse(input, out int score))
            {
                string result = (score >= 50) ? "Passed" : "Failed";
                Console.WriteLine($"Result: {result}");
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
            Console.WriteLine();
        }
    }

    // 1.05 Switch Statement
    static void SwitchStatementDemo()
    {
        Console.Clear();
        Console.WriteLine("=== Switch Statement - Circle Calculator ===\n");

        while (true)
        {
            Console.WriteLine("Choose an option:");
            Console.WriteLine("------------------------");
            Console.WriteLine("1. A (area)");
            Console.WriteLine("2. P (perimeter)");
            Console.WriteLine("3. X (exit)");
            Console.Write("Enter your choice: ");

            string? choice = Console.ReadLine()?.ToUpper();

            switch (choice)
            {
                case "A":
                case "1":
                    Console.Write("Enter the radius of the circle: ");
                    if (double.TryParse(Console.ReadLine(), out double areaRadius))
                    {
                        double area = Math.PI * areaRadius * areaRadius;
                        Console.WriteLine($"The Area of the circle is {area:F2}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!");
                    }
                    break;

                case "P":
                case "2":
                    Console.Write("Enter the radius of the circle: ");
                    if (double.TryParse(Console.ReadLine(), out double perimeterRadius))
                    {
                        double perimeter = 2 * Math.PI * perimeterRadius;
                        Console.WriteLine($"The Circumference of the circle is {perimeter:F2}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!");
                    }
                    break;

                case "X":
                case "3":
                    Console.WriteLine("Returning to main menu...");
                    return;

                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
            Console.WriteLine();
        }
    }
}
