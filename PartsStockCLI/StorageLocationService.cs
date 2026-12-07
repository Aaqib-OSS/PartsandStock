namespace PartsStockCLI;

public sealed class StorageLocationService
{
    private readonly string _path;

    public StorageLocationService(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _path = path;
    }
    
    // Fetching all storage locations
    public IReadOnlyList<StorageLocation> GetAll()
    {
        return JsonStore.Load<StorageLocation>(_path);
    }
    private static void CollectMatches(StorageLocation loc, string term, List<StorageLocation> into)
    {
        if (loc.LocationName != null &&
            loc.LocationName.Contains(term, StringComparison.OrdinalIgnoreCase))
        {
            into.Add(loc);
        }

        foreach (StorageLocation child in loc.Children)
            CollectMatches(child, term, into);
    }
    // Search by Name 
    public IReadOnlyList<StorageLocation> SearchByName(string term)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);

        var locations = GetAll();
        List<StorageLocation> matches = new();

        foreach (StorageLocation loc in locations)
        {
            CollectMatches(loc, term, matches);
        }

        return matches;
    }
    
     // Create storage location 
     public void CreateLocation()
     {
         Console.Clear();
         List<StorageLocation> locs = JsonStore.Load<StorageLocation>(_path);

         int nextId = NextId(locs);

         StorageLocation loc = new StorageLocation
         {
             Id           = nextId++,
             ParentId     = null,
             LocationName = Read.RequiredText("Location Name: "),
             Details      = Read.Text("Details: "),
             LocationCity = Read.Text("Location City: "),
             LocationType = Read.Text("Location Type: ")
         };

         if (Read.Yes("Does this location have any sublocations? (y/N): "))
         {
             int subCount = Read.Int("Sublocation count: ", min: 1);
             for (int i = 0; i < subCount; i++)
             {
                 Console.WriteLine($"  -- Sublocation {i + 1} --");
                 loc.Children.Add(new StorageLocation
                 {
                     Id           = nextId++,
                     ParentId     = loc.Id,
                     LocationName = Read.RequiredText("  Name: "),
                     Details      = Read.Text("  Details: ")
                 });
             }
         }

         locs.Add(loc);
         JsonStore.Save(_path, locs);
         Console.WriteLine($"Storage location '{loc.LocationName}' created (Id {loc.Id}).");
     }
     private static int NextId(List<StorageLocation> locs)
     {
         int max = 0;
         foreach (StorageLocation loc in locs) max = Math.Max(max, MaxId(loc));
         return max + 1;
     }

     private static int MaxId(StorageLocation loc)
     {
         int max = loc.Id ?? 0;
         foreach (StorageLocation child in loc.Children)
             max = Math.Max(max, MaxId(child));
         return max;
     }
     
     // Recall items by location
     
     private static void ViewItemsByStorageLocation()
     {
         string locationName = Read.RequiredText("Enter storage location name: ").Trim();

         List<Item> items = JsonStore.Load<Item>(ItemsPath_);
         List<Item> itemsAtLocation = items
             .Where(i => !string.IsNullOrWhiteSpace(i.StorageLocation) &&
                         i.StorageLocation.Contains(locationName, StringComparison.OrdinalIgnoreCase))
             .ToList();

         if (itemsAtLocation.Count == 0)
         {
             Console.WriteLine($"No items found at location '{locationName}'.");
             return;
         }

         Console.WriteLine();
         Console.WriteLine($"=== Items at '{locationName}' ({itemsAtLocation.Count}) ===");
         Console.WriteLine();

         foreach (Item item in itemsAtLocation)
         {
             Console.WriteLine(item.ToString());
             Console.WriteLine("--------");
         }
     }
     
}