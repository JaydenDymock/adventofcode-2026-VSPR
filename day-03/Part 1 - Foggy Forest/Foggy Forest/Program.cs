using System.Security.Cryptography.X509Certificates;

internal class Program
{
	static private void Main(string[] args)
	{
		List<Line> forestLine = new List<Line>();
		int total = 0;

		// populate arg into class objects for Line

		foreach (string line in args)
		{
			Console.WriteLine(line);

			char[] trees = new char[line.Length];

			for (int i = 0; i < line.Length; i++)
				trees[i] = line[i];

			forestLine.Add(new Line(trees));
		}

		// testing if worked 

		for (int i = 0; i < forestLine.Count; i++)		
		{
			if (i == (forestLine.Count - 1))
				break;
			for (int j = 0; j < forestLine[i].trees.Length; j++)
			{
				if (j != (forestLine[i].trees.Length - 1) && forestLine[i].trees[j] == '#')
				{
					for (int k = 0; k < forestLine[i].trees.Length; k++)
					{
						if (k > j && forestLine[i].trees[k] == '#')
						{
							int distance = k - j;
							if (distance + i < forestLine.Count && forestLine[distance + i].trees[j] == '#' && forestLine[distance + i].trees[k] == '#')
							{
								total++;
								Console.WriteLine($"{total}# Square found in Line {i + 1} with a size of {distance}\nCorners {i + 1},{j + 1} {i + 1},{k + 1} {k + 1},{i + 1} {k + 1},{k + 1}\n");
							}
						}
					}
				}
			}	
		}
		Console.WriteLine($"Square Count {total}");
	}
}

public class Line			// Public class for Letters 
{
	public char[] trees;    // initialize tree int array
	public Line(char[] tree)
	{
		trees = new char[tree.Length];	// we set the reference "trees" to have an array of tree.length
		for (int i = 0; i < tree.Length; i++)	// for every letter in the line 
			trees[i] = tree[i];					// we set the current array position of i in trees to the integer of the same positioned tree 
	}
	
}