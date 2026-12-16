
namespace PartsStockCLI;

public sealed class StorageLocationService
{
    private readonly string _path;

    public StorageLocationService(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _path = path;
    }

    // Fetch all storage locations
    public IReadOnlyList<StorageLocation> GetAll()
    {
        return JsonStore.Load<StorageLocation>(_path);
    }

    // Find a storage location by ID, including nested locations
    private static StorageLocation? FindById(StorageLocation loc, int id)
    {
        if (loc.Id == id)
            return loc;

        foreach (StorageLocation child in loc.Children)
        {
            StorageLocation? found = FindById(child, id);

            if (found != null)
                return found;
        }

        return null;
    }

    public StorageLocation? GetById(int id)
    {
        foreach (StorageLocation loc in GetAll())
        {
            StorageLocation? found = FindById(loc, id);

            if (found != null)
                return found;
        }

        return null;
    }

    // Collect matching locations recursively
    private static void CollectMatches(
        StorageLocation loc,
        string term,
        List<StorageLocation> into)
    {
        if (loc.LocationName != null &&
            loc.LocationName.Contains(
                term,
                StringComparison.OrdinalIgnoreCase))
        {
            into.Add(loc);
        }

        foreach (StorageLocation child in loc.Children)
            CollectMatches(child, term, into);
    }

    // Search by name
    public IReadOnlyList<StorageLocation> SearchByName(string term)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);

        var locations = GetAll();
        List<StorageLocation> matches = new();

        foreach (StorageLocation loc in locations)
            CollectMatches(loc, term, matches);

        return matches;
    }

    // Find the highest ID anywhere in the hierarchy
    private static int MaxId(StorageLocation loc)
    {
        int max = loc.Id ?? 0;

        foreach (StorageLocation child in loc.Children)
            max = Math.Max(max, MaxId(child));

        return max;
    }

    private static int NextId(List<StorageLocation> locations)
    {
        int max = 0;

        foreach (StorageLocation loc in locations)
            max = Math.Max(max, MaxId(loc));

        return checked(max + 1);
    }

    // Assign IDs and parent relationships to a new location and its children
    private static void AssignIds(
        StorageLocation loc,
        int? parentId,
        ref int nextId)
    {
        loc.Id = nextId++;
        loc.ParentId = parentId;

        foreach (StorageLocation child in loc.Children)
            AssignIds(child, loc.Id, ref nextId);
    }

    // Enumerate a location and all descendants
    private static IEnumerable<StorageLocation> Flatten(StorageLocation loc)
    {
        yield return loc;

        foreach (StorageLocation child in loc.Children)
        {
            foreach (StorageLocation descendant in Flatten(child))
                yield return descendant;
        }
    }

    // Create a storage location
    public StorageLocation Create()
    {
        StorageLocation location = new StorageLocation();
        ArgumentNullException.ThrowIfNull(location);
        ArgumentException.ThrowIfNullOrWhiteSpace(location.LocationName);

        List<StorageLocation> locations = GetAll().ToList();

        int nextId = NextId(locations);

        if (location.ParentId.HasValue)
        {
            StorageLocation? parent = locations
                .SelectMany(Flatten)
                .FirstOrDefault(x => x.Id == location.ParentId);

            if (parent == null)
                throw new InvalidOperationException(
                    $"Parent storage location {location.ParentId} was not found.");

            AssignIds(location, parent.Id, ref nextId);
            parent.Children.Add(location);
        }
        else
        {
            AssignIds(location, null, ref nextId);
            locations.Add(location);
        }

        JsonStore.Save(_path, locations);

        return location;
    }

    // Update a storage location
    public bool Update(StorageLocation location)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentException.ThrowIfNullOrWhiteSpace(location.LocationName);

        List<StorageLocation> locations = GetAll().ToList();

        StorageLocation? existing = locations
            .SelectMany(Flatten)
            .FirstOrDefault(x => x.Id == location.Id);

        if (existing == null)
            return false;

        // Update editable fields only.
        // Preserve ID, ParentId, and existing Children.
        existing.LocationName = location.LocationName;
        existing.Details = location.Details;
        existing.LocationCity = location.LocationCity;
        existing.LocationType = location.LocationType;

        JsonStore.Save(_path, locations);

        return true;
    }

    // Remove a location and its entire subtree
    private static bool RemoveById(
        List<StorageLocation> locations,
        int id)
    {
        int index = locations.FindIndex(loc => loc.Id == id);

        if (index >= 0)
        {
            locations.RemoveAt(index);
            return true;
        }

        foreach (StorageLocation loc in locations)
        {
            if (RemoveById(loc.Children, id))
                return true;
        }

        return false;
    }

    // Delete a storage location and all descendants
    public bool Delete(int id)
    {
        List<StorageLocation> locations = GetAll().ToList();

        if (!RemoveById(locations, id))
            return false;

        JsonStore.Save(_path, locations);

        return true;
    }
}
