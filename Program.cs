// See https://aka.ms/new-console-template for more information

// See https://aka.ms/new-console-template for more information
using Mission2;

class Program
{
    static void Main(string[] args)
    {
        System.Console.WriteLine("Welcome to the Dice Rolling Simulator!");
        System.Console.WriteLine("How many times do you want to roll?");
        
        string input = Console.ReadLine();
        // convert input into an integer
        int rolls = int.Parse(input);
        
        // create a dice roller object that we can use its methods
        DiceRoller roller = new DiceRoller();
        
        // Call the RollDice method and store the returned array
        // This array holds how many times each dice total occurred
        int[] results =  roller.RollDice(rolls);
        
        Console.WriteLine();
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {rolls}.");
        Console.WriteLine();

        // loop through the possible dice totals (2-12)
        for (int i = 2; i <= 12; i++)
        {
            // calculate the percentage for this dice total
            int percentage = (results[i] * 100) / rolls;
            Console.Write($"{i}: ");

            // print one * for each percentage 
            for (int j = 0; j < percentage; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");


    }
}


