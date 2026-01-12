namespace Mission2;

public class DiceRoller
{
    // this method does the dice rolling
    public int[] SimulateRolls(int totalRolls)
    {
        int[] results = new int[13];
        // Set up the random number generator
        Random rnd = new Random();

        for (int i = 0; i < totalRolls; i++)
        {
            int die1 = rnd.Next(1, 7); 
            int die2 = rnd.Next(1, 7);
            int sum = die1 + die2;

            results[sum]++;
        }

        return results;
    }
}