using Storage;

public class Program
{
	public static void Main()
	{
		var intBox = new StorageBox<int>();
		intBox.Store(42);
		Console.WriteLine(intBox.Retrieve());

		var stringBox = new StorageBox<string>();
		stringBox.Store("Potion");
		Console.WriteLine(stringBox.Retrieve());
	}
}