using System.Security;

internal class Program
{
	static private void Main(string[] args)
	{
		int argsCount = 0;			// Initialize argument counter

		foreach (string i in args)	// loop through all args
			argsCount++;			// add to counter

		if (argsCount < 2)			// if counter is less than two 
		{							// we print error and return
			Console.WriteLine("please enter a program and starting indicator arguments\n\ne.g. \nvvvvvv\nr");
			return;
		}

		if (!char.TryParse(args[1], out char startingPoint))	// we try parse argument two into a char
		{														// if failed, we print error and return
			Console.WriteLine("please enter a program and starting indicator arguments\n\ne.g. \nvvvvvv\nr");
			return;
		}

		string waypoint = "roygbvroygbv", program = args[0];	// initialize and define waypoint and program
		char lastLetter = '\0';									// the last letter we landed on
		int moves = 0;											// and the overall tally of moves 
			
		foreach (char arg in program)							// for every character in the program argument
		{	

			bool looping = true;								// set looping to true
			int pos = 0;										// initialize position
			if (lastLetter != '\0')								// check to see if the lastLetter is nul
			{													// if it isnt nul
				for (int j = 0; j < waypoint.Length; j++)		// we loop through the char length of the waypoint string and 
				{			
					if (waypoint[j] == lastLetter)				// check if the current char matches the lastLetter we finished on
					{
						break;									// if we do, we break out as the pos will match the correct position we will start on
					}
					pos++;										// else we pos++ to move up the array
				}
			}
					
			for (int h = pos + 1; looping == true; h++)			// we then loop until looping is false
			{
				moves++;										// starting from the first position, we tally one move
				if (waypoint[h] == arg)							// check if the current char in the waypoint array matches out programs char
				{
					lastLetter = waypoint[h];					// if it does, we set the lastLetter to match
					looping = false;							// switch off the looping bool
					break;										// and break out of the current loop
				}
			}
		}

		Console.WriteLine($"Moves: {moves}");					// after all chars in the program string are checked, and the moves are tallied, we print 
	}

}