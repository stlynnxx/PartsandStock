using PartsStockCLI;

public class DecreaseStock
{
    InventoryService iService = new InventoryService("ItemList.json");

    public int Decrease()
    {
        Console.WriteLine("Item number: ");
        long number = Convert.ToInt64(Console.ReadLine());
        Item? item = iService.GetByNumber(number);
        if (item != null)
        {
            int quantitySold = 3;
            if (quantitySold > 0 && item.ItemStock >= quantitySold)
            {
                item.ItemStock -= quantitySold;
                bool updated = iService.Update(item);
                Console.WriteLine(
                    updated ? "Stock updated successfully." : "Update failed."
                );
            }
            else
            {
                Console.WriteLine("Invalid quantity or insufficient stock.");
            }
        }
        else
        {
            Console.WriteLine("Item not found.");
        }

        return 1;
    }
}