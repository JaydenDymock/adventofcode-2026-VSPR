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

		List<Letter> letterList =
		[
			new Letter('r', 0),
			new Letter('o', 1),
			new Letter('y', 2),
			new Letter('g', 3),
			new Letter('b', 4),
			new Letter('v', 5),
		];

		int moves = 0, lastPos = 0;               // and the overall tally of moves 

		foreach (char arg in program)                           // for every character in the program argument
		{
			for (int i = 0; i < letterList.Count; i++)
			{
				if (letterList[i].letter == arg)
				{
					int newPos = letterList[i].letterPos;
					// where is the robot currently?
					if (newPos > lastPos)
						moves += newPos - lastPos;
					else
						moves += newPos - lastPos + 6;
					lastPos = letterList[i].letterPos;
					Console.WriteLine($"Letter is {letterList[i].letter} moves now: {moves}");
					break;
				}
			}
		}
		Console.WriteLine($"Moves: {moves}");                   // after all chars in the program string are checked, and the moves are tallied, we print 
	}
}

public class Letter(char letter, int letterPos)
{
	public char letter = letter;
	public int letterPos = letterPos;
}