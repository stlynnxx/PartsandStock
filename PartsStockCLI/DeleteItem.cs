namespace PartsStockCLI;

public class DeleteItem
{
    private InventoryService iService = new InventoryService("ItemsList.json");

    public int Delete()
    {
        Console.Write("Enter item number to delete: ");

        if (!long.TryParse(Console.ReadLine(), out long number))
        {
            Console.WriteLine("Invalid item number.");
            return 1;
        }

        Item? item = iService.GetByNumber(number);

        if (item == null)
        {
            Console.WriteLine("Item not found.");
            return 1;
        }

        Console.WriteLine($"Item: {item.ItemNumber:D9} - {item.ItemName}");
        Console.Write("Are you sure you want to delete this item? (y/n): ");

        if (Console.ReadLine()?.Trim().ToLower() != "y")
        {
            Console.WriteLine("Deletion cancelled.");
            return 1;
        }

        bool deleted = iService.Delete(number);

        Console.WriteLine(
            deleted ? "Item deleted successfully." : "Deletion failed."
        );

        return 1;
    }
}
