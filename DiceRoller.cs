namespace Mission2;


public class DiceRoller
{
    // method simulates rolling two dice 
    public int[] RollDice(int rolls)
    {
        // create an array to store counts for dice totals 
        int[] counts = new int[13];
        
        Random rand = new Random();

        // loop for the number of rolls
        for (int i = 0; i < rolls; i++)
        {
            int die1 = rand.Next(1, 7);
            int die2 = rand.Next(1, 7);
            // calculate total for both dice
            int total = die1 + die2;
            
            // increment the count for this dice total
            counts[total]++;
        }
        // returns count results back to the main
        return counts;
    }
}