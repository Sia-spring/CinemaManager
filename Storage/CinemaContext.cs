namespace CinemaManager.Storage;

// Контекст, который хранит в себе данные и умеет их сохранять
public class CinemaContext
{
    private readonly JsonStorage _storage;
    public CinemaData Data { get; }

    public CinemaContext(CinemaData data, JsonStorage storage)
    {
        Data = data;
        _storage = storage;
    }

    public void Save() => _storage.Save(Data);
}