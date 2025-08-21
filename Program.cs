//Mariano, Careen Joana


// 1.01 if Statement
//-------------------------------------------------
    while (true)
    {
            
        
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number % 2 == 0)
        {
            Console.WriteLine($"The {number} you enter is an even number.");
        }
        else
        {
            Console.WriteLine($"The {number} you enter is an odd");
        }
    }




//  1.02 if else Statement
// --------------------------------------------------

     while(true)
     {
         
        
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number > 0)
        {
            Console.WriteLine("The number is positve");
        }
        else
        {
            Console.WriteLine("The number is negative");
        }
     }




// 1.03 else if Ladder
// ----------------------------------------------------

        while(true)
        {
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter your monthly income: ");
            double income = Convert.ToSingle(Console.ReadLine());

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



// 1.04 Ternary operator
// ---------------------------------------------------
// while (true)
// {
//	Console.Write("Enter your score: ");
// 	int score = Convert.ToInt32(Console.ReadLine());

// 	string result = (score >= 50) ? "Passed" : "failed";
// 	Console.WriteLine(result);
// }





// 1.05 Switch Statement
// ------------------------------------------------------
    while(true)
    {
    

        Console.WriteLine("Choose an option ");
        Console.WriteLine("------------------------ ");
        Console.WriteLine("1. A (area)" + Environment.NewLine + "2. P (perimeter)" + Environment.NewLine + "3. X (exit)" );
        Console.Write("Enter your choice: ");

    
        string choice = Console.ReadLine();
        double radius = 0;

        switch (choice)
        {
            case "A": 
                Console.Write("Enter the radius of the circle: ");
                radius = Convert.ToSingle(Console.ReadLine());
        
                double Area = Math.PI * radius * radius; 
                Console.WriteLine("The Area of the circle is {0:f2}", Area);
            
                break;
        
            case "P": 
                Console.Write("Enter the radius of the circle: ");
                radius = Convert.ToSingle(Console.ReadLine());
        
                double Perimeter = 2 * Math.PI * radius;
                Console.WriteLine("The Circumference of the circle is {0:f2}", Perimeter);
            
                break;
            case "X": 
            Console.WriteLine("Exit");
            return;
            
            break;
    
        }

    }










