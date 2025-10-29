namespace ToDoList
{
    class Program
    {
        static void Main()
        {
            List<string> items = new List<string>();

            while (true)
            {
                Console.WriteLine("Enter command (+ item, - item, or -- to clear):");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Please enter a valid command.");
                    continue;
                }
                input = input.Trim();
                
                if (input == "--")
                {
                    items.Clear();
                    Console.WriteLine("List cleared.");
                }
                else if (input.StartsWith("+"))
                {
                    string itemToAdd = input.Substring(1).Trim();
                    if (!string.IsNullOrEmpty(itemToAdd))
                    {
                        items.Add(itemToAdd);
                        Console.WriteLine($"Added: {itemToAdd}");
                    }
                    else
                    {
                        Console.WriteLine("No item specified to add.");
                    }
                }
                else if (input.StartsWith("-"))
                {
                    string itemToRemove = input.Substring(1).Trim();
                    if (items.Remove(itemToRemove))
                    {
                        Console.WriteLine($"Removed: {itemToRemove}");
                    }
                    else
                    {
                        Console.WriteLine($"Item not found: {itemToRemove}");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid command. Use +, -, or --.");
                }
                Console.WriteLine("Current list:");
                if (items.Count == 0)
                {
                    Console.WriteLine("(empty)");
                }
                else
                {
                    foreach (string item in items)
                    {
                        Console.WriteLine("- " + item);
                    }
                }
                Console.WriteLine();
            }
        }
    }
}