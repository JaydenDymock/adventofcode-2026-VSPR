internal class Program
{
	private static void Main()
	{
		Console.WriteLine("Hello, World!");

		int[] IDs = {
			57,
			57,
			55,
			57,
			76,
			78,
			57,
			45,
			43,
			78,
			43,
			76,
			43,
			78,
			57,
			45,
			57,
			76,
			43,
			43,
			76
		};

		List<UniqueID> idList = new List<UniqueID>();

		for (int i = 0; i < IDs.Length; i++)	// loop through the array of IDs
		{ 
			int count = 0;						// create var to keep count of no. of entries of the current number
			bool idExists = false;				// bool var for exiting the current loop early if the number has already been counted

			foreach (UniqueID Check in idList)	// loop to check through idList of UniqueID objects
			{
				if (Check.ID == IDs[i])			// if the current number already exists in the list
				{
					idExists = true;			// if it does, true the idExists bool
				}
			}
			if (idExists)						// end current loop early if idExists bool is true
				continue;

			foreach (int id in IDs)				// loop through the array of IDs
			{
				if (id == IDs[i])				// if the current index of the IDs array matches the current number
					count++;					// increase the count by 1
			}	

			idList.Add(new UniqueID(IDs[i], count));	// add a new entry into the idList with the current number and count
		}

		foreach (UniqueID idEntry in idList )
		{
			Console.WriteLine($"ID: {idEntry.ID} Count: {idEntry.Count}");
		}
	}
}

public class UniqueID(int id, int count){
	public int ID = id;
	public int Count = count;
}