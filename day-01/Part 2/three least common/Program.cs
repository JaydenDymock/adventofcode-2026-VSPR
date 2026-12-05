internal class Program
{
	private static void Main(string[] nums)
	{
		List<int> IDs = new List<int>();                // create List to hold array of IDs

		List<UniqueID> idList = new List<UniqueID>();   // create List to hold objects of UniqueIDs
		idList.Add(new UniqueID(int.MaxValue, int.MaxValue));                 // Create a baseline entry so we can compare others to it

		foreach (string i in nums)                      // for every argument from CLI 
		{
			if (int.TryParse(i, out int newID))         // try convert to Int
			{
				IDs.Add(newID);                         // and then add to IDs List
			}
		}

		if (IDs.Count < 3)                              // If the IDs List is smaller than 3
		{
			Console.WriteLine("Please enter 3 or more arguments when running (e.g 23 12 34 12)"); // send error message 
			return;                                                                               // and return
		}
		for (int i = 0; i < IDs.Count; i++)         // loop through the array of IDs
		{
			int count = 0;                              // create var to keep count of no. of entries of the current number
			bool idExists = false;                      // bool var for exiting the current loop early if the number has already been counted

			foreach (UniqueID Check in idList)          // loop to check through idList of UniqueID objects
			{
				if (Check.ID == IDs[i])                 // if the current number already exists in the list
				{
					idExists = true;                    // if it does, true the idExists bool
				}
			}
			if (idExists)                               // end current loop early if idExists bool is true
				continue;

			foreach (int id in IDs)                     // loop through the array of IDs
			{
				if (id == IDs[i])                       // if the current index of the IDs array matches the current number
					count++;                            // increase the count by 1
			}

			idList.Add(new UniqueID(IDs[i], count));    // add a new entry into the idList with the current number and count
		}

		int id1 = 0, id2 = 0, id3 = 0;                  // initialize top three ids as ints 

		for (int i = 0; i < idList.Count; i++)          // loop through list of the IDs
		{
			if (idList[i].total < idList[id1].total)    // if the current loops ID is greater than the current highest ID
			{
				id3 = id2;                              // move all ID vars back one
				id2 = id1;                              // so we have space to place the new highest ID
				id1 = i;                                // and set id1 as the current loops i value
			}
			else if (idList[i].total < idList[id2].total)// else we check to see if the current loops ID is greater than id2
			{
				id3 = id2;
				id2 = i;
			}
			else if (idList[i].total < idList[id3].total)// else we check id3
			{
				id3 = i;
			}
		}

		// Print all the results to screen
		Console.WriteLine($"1st Most Common: {idList[id1].ID} shown {idList[id1].total} times\n" +
						  $"2nd Most Common: {idList[id2].ID} shown {idList[id2].total} times\n" +
						  $"3rd Most Common: {idList[id3].ID} shown {idList[id3].total} times\n" +
						  $"Sum of Multiplying These Together: {(idList[id1].ID * idList[id2].ID * idList[id3].ID)}");
	}
}

public class UniqueID(int id, int count)
{   // class for storing IDs and Totals
	public int ID = id;
	public int total = count;
}