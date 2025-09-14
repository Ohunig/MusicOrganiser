using System.Text.Json;
namespace Library;

/// <summary>
/// Класс для работы с api-запросами к MusicBrainz
/// </summary>
public class MusicBrainzManager
{
    /// <summary>
    /// Метод для изменения данных в плейлисте на данные из MusicBrainz
    /// </summary>
    /// <param name="playlist">Плейлист который хотим менять</param>
    /// <returns>Плейлист</returns>
    public async Task<Playlist> CorrectPlaylistAsync(Playlist playlist)
    {
        //Создаём плейлист на который будем менять
        Playlist newPlaylist = new Playlist();
        for (int i = 0; i < playlist.Count; i++)
        {
            Console.WriteLine(i + 1 + "-й трек изменён");
            //Получаем трек по названию и исполнителю
            Track? track = await GetTrackAsync(playlist[i].Name, playlist[i].Musician);
            Track newTrack = playlist[i];
            //Если данные на MetaBrainz есть, то считаем корректными их, если нет, то оставляем исходные
            if (track != null && track.Genre != null && track.Genre != "")
            {
                newTrack.Genre = track.Genre;
            }
            if (track != null && track.Album != null && track.Album != "")
            {
                newTrack.Album = track.Album;
            }
            if (track != null && track.Year != -1)
            {
                newTrack.Year = track.Year;
            }
            //Добавляем исправленный трек
            newPlaylist.AddTrack(newTrack);
        }
        return newPlaylist;
    } 
    
    /// <summary>
    /// Метод для получения данных о треке из его названия и исполнителя
    /// </summary>
    /// <param name="trackName">Название трека</param>
    /// <param name="artistName">Исполнитель</param>
    /// <returns>Трек</returns>
    public async Task<Track?> GetTrackAsync(string? trackName, string? artistName)
    {
        // Создаём HttpClient для общения с api
        using HttpClient client = new HttpClient();
        client.DefaultRequestHeaders.UserAgent.ParseAdd("MusicOrganiser/1.0 (kkozachenkovitaliy@yandex.ru)");
        try
        {
            //Ссылка на зеркало MusicBrainz для получения данных о треке
            string url = $"https://musicbrainz.nl.kerblif.space/ws/2/recording/?query=recording:\"{trackName}\" AND artist:\"{artistName}\"&fmt=json";
            //Сам запрос
            string response = await client.GetStringAsync(url);
            using JsonDocument json = JsonDocument.Parse(response);
            var record = json.RootElement.GetProperty("recordings");
            //Теперь будем брать первые данные в списке, потому что оценить правдивость никак не можем
            if (record.GetArrayLength() > 0)
            {
                string? album = null, year = null, genre = null;
                //Получаем данные и записываем в созданные ранее переменные
                if (record[0].TryGetProperty("releases", out var releases) && releases.GetArrayLength() > 0)
                {
                    album = releases[0].GetProperty("title").GetString();
                    if (releases[0].TryGetProperty("date", out var date))
                    {
                        year = date.GetString()?.Split('-')[0];
                    }
                }
                if (record[0].TryGetProperty("tags", out var tags) && tags.GetArrayLength() > 0)
                {
                    genre = tags[0].GetProperty("name").GetString();
                    //Так как год может быть и здесь, то попробуем записать значение в year, если year ещё пустой
                    if (year == null && int.TryParse(tags[0].GetProperty("name").GetString(), out int res))
                    {
                        year = tags[0].GetProperty("name").GetString();
                    }
                }
                //Если все данные пустые, то трек мы не нашли и следовательно возвращаем null
                if (album is null && year is null && genre is null) return null;
                //Иначе возвращаем либо трек с годом выпуска, либо без (то есть равен -1 если не нашли)
                if (year is null) return new Track(trackName, artistName, album, genre);
                return new Track(trackName, artistName, album, year, genre);
            }
            return null;
        }
        catch (Exception ex) //Обрабатываем исключения
        {
            Console.WriteLine($"{ex.Message}");
        }
        return null;
    }
}