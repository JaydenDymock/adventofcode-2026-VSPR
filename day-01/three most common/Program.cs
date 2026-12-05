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

		List<IdInfo> idList = new List<IdInfo>();

		for (int i = 0; i < IDs.Length; i++)
		{ 
			int count = 0;
			foreach (int id in IDs)
			{
				if (id == IDs[i])
					count++;		
			}

			foreach (IdInfo Check in idList)
			{
				if (Check.ID == IDs[i])
					continue;
			}
			idList.Add(new IdInfo(IDs[i], count));
		}

		foreach (IdInfo idEntry in idList )
		{
			Console.WriteLine($"ID: {idEntry.ID} Count: {idEntry.Count}");
		}
	}
}

public class IdInfo(int id, int count){
	public int ID = id;
	public int Count = count;
}