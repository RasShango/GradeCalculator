using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter your numerical grade (0 - 100): ");
        int grade = Convert.ToInt32(Console.ReadLine());

        if (grade >= 90)
        {
            Console.WriteLine("Your letter grade is: A");
        }
        else if (grade >= 80)
        {
            Console.WriteLine("Your letter grade is: B");
        }
        else if (grade >= 70)
        {
            Console.WriteLine("Your letter grade is: C");
        }
        else if (grade >= 60)
        {
            Console.WriteLine("Your letter grade is: D");
        }
        else
        {
            Console.WriteLine("Your letter grade is: F");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
