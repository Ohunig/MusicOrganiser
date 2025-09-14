namespace Library;

/// <summary>
/// Класс представляющий музыкальный трек
/// </summary>
public class Track
{
    //поля
    string? _name, _musician, _album, _genre, _path = "";
    private int _year;
    
    //Свойства
    public string? Name { get => _name; }
    public string? Musician { get => _musician; }
    public string? Album { get => _album; set => _album = value; }
    public int Year { get => _year; set => _year = value; }
    public string? Genre { get => _genre; set => _genre = value; }
    
    public string? TrackPath { get => _path; }

    /// <summary>
    /// Конструктор для создания трека без даты и пути до файла
    /// </summary>
    /// <param name="name">Название трека</param>
    /// <param name="musician">Имя исполнителя</param>
    /// <param name="album">Название альбома</param>
    /// <param name="genre">Жанр</param>
    public Track(string? name, string? musician, string? album, string? genre)
    {
        _name = name;
        _musician = musician;
        _album = album;
        _genre = genre;
        _year = -1;
        _path = "";
    }
    
    /// <summary>
    /// Конструктор для создания трека со всеми возможными параметрами
    /// </summary>
    /// <param name="name">Название трека</param>
    /// <param name="musician">Имя исполнителя</param>
    /// <param name="album">Название альбома</param>
    /// <param name="year">Год создания</param>
    /// <param name="genre">Жанр</param>
    /// <param name="path">Путь до файла</param>
    /// <exception cref="ArgumentException">Если год - не число</exception>
    public Track(string? name, string? musician, string? album, string? year, string? genre, string? path = "")
    {
        //Проверка, является ли year числом
        if (!int.TryParse(year, out var yearParsed)) throw new ArgumentException("Неверный год, трек создать не удалось");
        _name = name;
        _musician = musician;
        _album = album;
        _genre = genre;
        _year = yearParsed;
        //Проверка на существование файла по заданному пути. Если файла нет, то путь до файла считается пустым
        if (File.Exists(path) && Path.GetExtension(path)?.ToLower() == ".mp3" || Path.GetExtension(path)?.ToLower() == ".wav")
        {
            _path = path;
        } else
        {
            path = "";
        }
    }

    /// <summary>
    /// Переопределение метода ToString
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return $"{_name}~{_musician}~{_album}~{_year}~{_genre}~{_path}";
    }
}