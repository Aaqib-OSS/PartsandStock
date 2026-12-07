using System.Text;

namespace PartsStockCLI;

/// <summary>
/// Manages the hierarchy of physical storage locations (rooms, shelves, bins)
/// and cross-references which items live where.
/// </summary>
public class StorageLocations
{
    private static readonly string Path_ = JsonStore.DocumentsPath("StorageLocations.json");
    private static readonly string ItemsPath_ = JsonStore.DocumentsPath("ItemList.json");
    private static readonly StorageLocationService sService = new StorageLocationService(Path_);

    // ---------- Entry point ----------

    public int StorageMain()
    {
        Console.Clear();
        Console.WriteLine("Storage Menu");
        Console.WriteLine("  1) Load Storage Location");
        Console.WriteLine("  2) Edit Storage Location");
        Console.WriteLine("  3) Create New Storage Location");
        Console.WriteLine("  4) View Items by Storage Location");
        Console.WriteLine("  5) Back");

        string choice = Read.Text("Choice: ").Trim();
        switch (choice)
        {
            case "1": LoadLocationMenu(); break;
            case "2": Console.WriteLine("Not implemented yet."); break;
            case "3": CreateLocation(); break;
            case "4": ViewItemsByStorageLocation(); break;
            case "5": return 1;
            default: Console.WriteLine("Invalid input."); break;
        }

        return 1;
    }

    // ---------- Load / browse ----------

    private static void LoadLocationMenu()
    {
        Console.Clear();
        Console.WriteLine("Load Storage Location");
        Console.WriteLine("  1) List All Storage Locations");
        Console.WriteLine("  2) Search by Location Name");
        Console.WriteLine("  3) Create Storage Location");
        Console.WriteLine("  X) ");

        string choice = Read.Text("Choice: ").Trim();
        switch (choice)
        {
            case "1": PrintAll(); break;
            case "2": 
                Console.WriteLine("Enter Storage Location Name: ");
                string locationName = Console.ReadLine();
                int utf8Bytes = Encoding.UTF8.GetByteCount(locationName);
                if (utf8Bytes > 0) {
                    sService.SearchByName(locationName);
                }
                break;
            case "3": sService.
            case "X": return;
            default: Console.WriteLine("Invalid input."); break;
        }
    }

    private static void PrintAll()
    {
        IReadOnlyList<StorageLocation> locs = sService.GetAll();
        if (locs.Count == 0)
        {
            Console.WriteLine("No storage locations defined.");
            return;
        }

        foreach (StorageLocation loc in locs) PrintLocation(loc, 0);
    }

    private static void PrintLocation(StorageLocation loc, int depth)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent}[{loc.Id}] {loc.LocationName} ({loc.LocationType})");

        if (!string.IsNullOrWhiteSpace(loc.Details))
            Console.WriteLine($"{indent}    {loc.Details}");
        if (!string.IsNullOrWhiteSpace(loc.LocationCity))
            Console.WriteLine($"{indent}    {loc.LocationCity}");

        foreach (StorageLocation child in loc.Children)
            PrintLocation(child, depth + 1);
    }
    
}