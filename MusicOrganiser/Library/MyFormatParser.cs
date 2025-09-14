namespace Library;

/// <summary>
/// Класс для парсинга из своего кастомного формата в трек и наоборот
/// Кастомный формат: (Название~Исполнитель~Альбом~Дата~Жанр~Путь до файла mp3/wav)
/// Пример: I Wonder~Kanye West~Graduation~2007~Hip-hop~/Users/user/Downloads/Kanye West I Wonder.mp3
/// </summary>
public class MyFormatParser
{
    /// <summary>
    /// Метод для перевода из строки в трек
    /// </summary>
    /// <param name="str">Строка которую переводим</param>
    /// <returns>Трек</returns>
    /// <exception cref="FormatException">Если данные неверны</exception>
    public Track StringToTrack(string str)
    {
        //Разделяем строку и создаём трек
        string[] arr = str.Split('~');
        if (arr.Length != 6) throw new FormatException();
        return new Track(arr[0], arr[1], arr[2], arr[3], arr[4], arr[5]);
    }

    /// <summary>
    /// Метод для перевода из трека в строку
    /// </summary>
    /// <param name="track">Трек который переводим</param>
    /// <returns>Строка</returns>
    public string TrackToString(Track track)
    {
        return track.ToString();
    }
}