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
}