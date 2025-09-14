namespace Library;

/// <summary>
/// Класс для ввода данных из файла и вывода в файл
/// </summary>
public class FileManager
{
    //Поля
    private string path;
    MyFormatParser parser;

    /// <summary>
    /// Свойство возвращающее путь до файла
    /// </summary>
    public string Path => path;

    /// <summary>
    /// Конструктор принимающий путь до файла с которым работаем
    /// </summary>
    /// <param name="path">Путь до файла</param>
    /// <exception cref="FileNotFoundException">Если файл не найден</exception>
    public FileManager(string? path)
    {
        //Проверяем файл на существование
        if (path == null || !File.Exists(path)) throw new FileNotFoundException();
        this.path = path;
        parser = new MyFormatParser();
    }

    /// <summary>
    /// Метод для записи данных в файл
    /// </summary>
    /// <param name="playlist">Плейлист который записываем</param>
    public void SetToFile(Playlist playlist)
    {
        string[] data = new string[playlist.Count];
        //Помещаем все треки в массив строк и закидываем всё это в файл
        for (int i = 0; i < playlist.Count; i++)
        {
            data[i] = parser.TrackToString(playlist[i]);
        }
        File.WriteAllLines(path, data);
    }

    /// <summary>
    /// Метод для получения данных из файла
    /// </summary>
    /// <returns>Плейлист</returns>
    public Playlist GetPlaylistFromFile()
    {
        var lines = File.ReadAllLines(path);
        //Создаём новый плейлист
        Playlist playlist = new Playlist();
        foreach (var str in lines)
        {
            try
            {
                playlist.AddTrack(parser.StringToTrack(str));
            } catch (Exception ex) {} //Пропускаем строку, если не получилось перевести её в трек
        }
        return playlist;
    }
}