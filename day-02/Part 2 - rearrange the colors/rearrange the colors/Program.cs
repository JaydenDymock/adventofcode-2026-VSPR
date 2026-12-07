internal class Program
{
	static private void Main(string[] args)
	{

		if (args.Count() != 1)      // if args are not 1
		{                           // we print error and return
			Console.WriteLine("please enter a program argument\n\ne.g. \nobbvb");
			return;
		}

		string program = args[0];    // initialize and define waypoint and program

		List<Letter> letterList =	// we create the letters and order them in furthest distance from the last, starting at R
		[
			new Letter('r', 0),
			new Letter('v', 5),
			new Letter('b', 4),
			new Letter('g', 3),
			new Letter('y', 2),
			new Letter('o', 1),

		];

		int moves = 0, lastPos = 0;							// and the overall tally of moves 

		foreach (char l in program)							// for each character in the program
		{
			char readLetter = l;							// identify the letter

			for (int w = 0; w < letterList.Count; w++)		// for every letter in the program
			{
				if (letterList[w].letter == readLetter)		// if it matches our readLetter
					letterList[w].count++;					// we increase the count
			}
		}

		for (int c = 0; c < letterList.Count; c++)			// for every character in the program argument
		{
			int newPos = letterList[c].letterPos;			// set the newPos to the pos of the current letter
			for (int i = 0; i < letterList[c].count; i++)	// start counting through the count of the current letter
			{
				if (newPos > lastPos)						// if the new position is further along the list than the last position
					moves += newPos - lastPos;				// we simply find the difference and add to the total moves 
				else										// else we will do a more complex method
					moves += newPos - lastPos + 6;			// we find the differnce from the new pos to the last in the negitives, and add 6 to find the amount of moves it will take
				lastPos = letterList[c].letterPos;			// and then we set the new lastPos to the letter we just calculated the moves for
			}
		}
		Console.WriteLine($"Moves: {moves}" +
		$"\nR count {letterList[0].count}" +
		$"\nO count {letterList[1].count}" +
		$"\nY count {letterList[2].count}" +
		$"\nG count {letterList[3].count}" +
		$"\nB count {letterList[4].count}" +
		$"\nV count {letterList[5].count}"
		);                   // after all chars in the program string are checked, and the moves are tallied, we print 
	}
}

public class Letter(char letter, int letterPos)				// Public class for Letters 
{
	public char letter = letter;							// holding info we will use
	public int letterPos = letterPos;
	public int count;
}