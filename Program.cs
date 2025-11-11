//Mariano, Careen Joana

Console.WriteLine("===========================================");
Console.WriteLine("  ITE1 - Conditional Statements Examples");
Console.WriteLine("===========================================\n");

while (true)
{
    Console.WriteLine("\nMain Menu:");
    Console.WriteLine("1. if Statement (Even/Odd Checker)");
    Console.WriteLine("2. if-else Statement (Positive/Negative Checker)");
    Console.WriteLine("3. else-if Ladder (Professional Classification)");
    Console.WriteLine("4. Ternary Operator (Pass/Fail)");
    Console.WriteLine("5. Switch Statement (Circle Calculator)");
    Console.WriteLine("6. Exit");
    Console.Write("\nEnter your choice (1-6): ");
    
    string mainChoice = Console.ReadLine() ?? "";

    switch (mainChoice)
    {
        case "1":
            EvenOddChecker();
            break;
        case "2":
            PositiveNegativeChecker();
            break;
        case "3":
            ProfessionalClassification();
            break;
        case "4":
            PassFailChecker();
            break;
        case "5":
            CircleCalculator();
            break;
        case "6":
            Console.WriteLine("\nThank you for using the program. Goodbye!");
            return;
        default:
            Console.WriteLine("\nInvalid choice. Please enter a number between 1 and 6.");
            break;
    }
}

// 1.01 if Statement
void EvenOddChecker()
{
    Console.WriteLine("\n--- Even/Odd Checker ---");
    while (true)
    {
        Console.Write("Enter a number (or 'back' to return to menu): ");
        string input = Console.ReadLine() ?? "";
        
        if (input.ToLower() == "back")
            break;
            
        if (int.TryParse(input, out int number))
        {
            if (number % 2 == 0)
            {
                Console.WriteLine($"The {number} you enter is an even number.");
            }
            else
            {
                Console.WriteLine($"The {number} you enter is an odd number.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }
}

// 1.02 if-else Statement
void PositiveNegativeChecker()
{
    Console.WriteLine("\n--- Positive/Negative Checker ---");
    while (true)
    {
        Console.Write("Enter a number (or 'back' to return to menu): ");
        string input = Console.ReadLine() ?? "";
        
        if (input.ToLower() == "back")
            break;
            
        if (int.TryParse(input, out int number))
        {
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
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }
}

// 1.03 else-if Ladder
void ProfessionalClassification()
{
    Console.WriteLine("\n--- Professional Classification ---");
    while (true)
    {
        Console.Write("Enter your age (or 'back' to return to menu): ");
        string ageInput = Console.ReadLine() ?? "";
        
        if (ageInput.ToLower() == "back")
            break;
            
        if (!int.TryParse(ageInput, out int age))
        {
            Console.WriteLine("Invalid input. Please enter a valid age.");
            continue;
        }

        Console.Write("Enter your monthly income: ");
        string incomeInput = Console.ReadLine() ?? "";
        
        if (!double.TryParse(incomeInput, out double income))
        {
            Console.WriteLine("Invalid input. Please enter a valid income.");
            continue;
        }

        if (age >= 25 && age <= 35 && income >= 50000)
        {
            Console.WriteLine("You're a young professional.");
        }
        else if (age >= 36 && age <= 55 && income >= 70000)
        {
            Console.WriteLine("You're a Middle-aged Professional.");
        }
        else if (age >= 56 && income >= 30000)
        {
            Console.WriteLine("You're a senior citizen.");
        }
        else
        {
            Console.WriteLine("Other category.");
        }
    }
}

// 1.04 Ternary Operator
void PassFailChecker()
{
    Console.WriteLine("\n--- Pass/Fail Checker ---");
    while (true)
    {
        Console.Write("Enter your score (or 'back' to return to menu): ");
        string input = Console.ReadLine() ?? "";
        
        if (input.ToLower() == "back")
            break;
            
        if (int.TryParse(input, out int score))
        {
            string result = (score >= 50) ? "Passed" : "Failed";
            Console.WriteLine($"Result: {result}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid score.");
        }
    }
}

// 1.05 Switch Statement
void CircleCalculator()
{
    Console.WriteLine("\n--- Circle Calculator ---");
    while (true)
    {
        Console.WriteLine("\nChoose an option:");
        Console.WriteLine("------------------------");
        Console.WriteLine("A - Calculate Area");
        Console.WriteLine("P - Calculate Perimeter");
        Console.WriteLine("B - Back to main menu");
        Console.Write("Enter your choice: ");

        string choice = (Console.ReadLine() ?? "").ToUpper();

        switch (choice)
        {
            case "A":
                Console.Write("Enter the radius of the circle: ");
                if (double.TryParse(Console.ReadLine(), out double radiusA))
                {
                    double area = Math.PI * radiusA * radiusA;
                    Console.WriteLine($"The Area of the circle is {area:F2}");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
                break;

            case "P":
                Console.Write("Enter the radius of the circle: ");
                if (double.TryParse(Console.ReadLine(), out double radiusP))
                {
                    double perimeter = 2 * Math.PI * radiusP;
                    Console.WriteLine($"The Circumference of the circle is {perimeter:F2}");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
                break;

            case "B":
                return;

            default:
                Console.WriteLine("Invalid choice. Please enter A, P, or B.");
                break;
        }
    }
}
