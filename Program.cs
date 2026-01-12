// See https://aka.ms/new-console-template for more information

using Mission2;

Console.WriteLine("Welcome to the dice throwing simulator!");

Console.Write("How many dice rolls would you like to simulate? ");
int numRolls = int.Parse(Console.ReadLine());

DiceRoller dr = new DiceRoller();
// get results into an array
int[] rollResults = dr.SimulateRolls(numRolls);

Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
Console.WriteLine("Total number of rolls = " + numRolls + ".\n");

// loop through the possible options
for (int i = 2; i <= 12; i++)
{
    double percentage = ((double)rollResults[i] / numRolls) * 100;

    Console.Write(i + ": ");

    for (int j = 0; j < Math.Round(percentage); j++)
    {
        Console.Write("*");
    }

    Console.WriteLine();
}

Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");