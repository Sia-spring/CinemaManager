using System.Text.Json;
using System.Text.Json.Serialization;
using CinemaManager.Exceptions;

namespace CinemaManager.Storage;

// Класс для работы с файлом JSON
public class JsonStorage
{
    private readonly string _path;
    
    // Настройки сериализации (форматирование и запись Enum как строк)
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonStorage(string path) => _path = path;

    // Загрузка данных из файла
    public CinemaData Load()
    {
        if (!File.Exists(_path)) return new CinemaData();

        try
        {
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<CinemaData>(json, _options) ?? new CinemaData();
        }
        catch (Exception ex)
        {
            throw new DataStorageException($"Ошибка чтения файла данных: {_path}", ex);
        }
    }

    // Сохранение данных в файл
    public void Save(CinemaData data)
    {
        try
        {
            var json = JsonSerializer.Serialize(data, _options);
            var tmp = _path + ".tmp";
            File.WriteAllText(tmp, json);
            File.Move(tmp, _path, overwrite: true); 
        }
        catch (Exception ex)
        {
            throw new DataStorageException($"Ошибка сохранения файла данных: {_path}", ex);
        }
    }
}