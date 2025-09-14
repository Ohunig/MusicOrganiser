namespace Library;

/// <summary>
/// Класс обозначающий плейлист
/// </summary>
public class Playlist
{
    //поле
    List<Track> _playlistTracks;

    /// <summary>
    /// Индексатор
    /// </summary>
    /// <param name="index">индекс</param>
    public Track this[int index] { get => _playlistTracks[index]; set => _playlistTracks[index] = value; }

    /// <summary>
    /// Свойство для получения количества треков в плейлисте
    /// </summary>
    public int Count => _playlistTracks.Count;

    /// <summary>
    /// Конструктор без аргументов
    /// </summary>
    public Playlist()
    {
        _playlistTracks = new List<Track>();
    }

    /// <summary>
    /// Конструктор принимающий список треков
    /// </summary>
    /// <param name="tracks">Список треков</param>
    private Playlist(List<Track> tracks)
    {
        _playlistTracks = tracks;
    }
    
    /// <summary>
    /// Метод для добавления нового трека в список
    /// </summary>
    /// <param name="track">Новый трек</param>
    public void AddTrack(Track track)
    {
        _playlistTracks.Add(track);
    }

    /// <summary>
    /// Метод для удаления трека
    /// </summary>
    /// <param name="index">Индекс трека, который хотим удалить</param>
    public void RemoveTrack(int index)
    {
        _playlistTracks.RemoveAt(index);
    }

    /// <summary>
    /// Метод для сортировки по значениям в столбце num (сортировка пузырьком)
    /// </summary>
    /// <param name="numb">Номер столбца</param>
    /// <param name="dir">Направление сортировки</param>
    public void Sort(int numb, bool dir = false)
    {
        int sgn = dir ? -1 : 1;
        bool fl = true;
        while (fl)
        {
            fl = false;
            //Бежим по трекам и меняем местами если надо
            for (int i = 0; i < _playlistTracks.Count - 1; i++)
            {
                bool bigger = false;
                //Проверяем значения в сотлбце у соседних треков
                switch (numb)
                {
                    case 0:
                        bigger = String.CompareOrdinal(_playlistTracks[i].Name, _playlistTracks[i + 1].Name) * sgn > 0;
                        break;
                    case 1:
                        bigger = String.CompareOrdinal(_playlistTracks[i].Musician, _playlistTracks[i + 1].Musician) * sgn > 0;
                        break;
                    case 2:
                        bigger = String.CompareOrdinal(_playlistTracks[i].Album, _playlistTracks[i + 1].Album) * sgn > 0;
                        break;
                    case 3:
                        bigger = (_playlistTracks[i].Year - _playlistTracks[i + 1].Year) * sgn > 0;
                        break;
                    case 4:
                        bigger = String.CompareOrdinal(_playlistTracks[i].Genre, _playlistTracks[i + 1].Genre) * sgn > 0;
                        break;
                }
                //Если левый трек больше (по значению в столбце) чем правый, то меняем местами
                if (bigger)
                {
                    fl = true;
                    (_playlistTracks[i], _playlistTracks[i + 1]) =
                        (_playlistTracks[i + 1], _playlistTracks[i]);
                }
            }
        }
    }
    
    /// <summary>
    /// Метод для фильтрации плейлиста
    /// </summary>
    /// <param name="numb">Номер столбца</param>
    /// <param name="filter">Список значений которые должны остаться</param>
    public void Filter(int numb, List<string> filter)
    {
        //Создаём новый список, туда будем помещать нужные нам треки
        List<Track> newPlaylist = new List<Track>();
        for (int i = 0; i < _playlistTracks.Count; i++)
        {
            bool fl = false;
            //Проверяем подходит ли нам трек
            for (int j = 1; j < filter.Count; j++)
            {
                switch (numb)
                {
                    case 0:
                        if (_playlistTracks[i].Name == filter[j]) fl = true;
                        break;
                    case 1:
                        if (_playlistTracks[i].Musician == filter[j]) fl = true;
                        break;
                    case 2:
                        if (_playlistTracks[i].Album == filter[j]) fl = true;
                        break;
                    case 3:
                        if ($"{_playlistTracks[i].Year}" == filter[j]) fl = true;
                        break;
                    case 4:
                        if (_playlistTracks[i].Genre == filter[j]) fl = true;
                        break;
                }
            }
            //Если трек подходит то добавляем его в список
            if (fl)
            {
                newPlaylist.Add(_playlistTracks[i]);
            }
        }
        //Перезаписываем наш плейлист
        _playlistTracks = newPlaylist;
    }

    /// <summary>
    /// Метод для копирования значений из другого плейлиста
    /// </summary>
    /// <param name="playlist">Плейлист из которого копируем</param>
    public void CopyFrom(Playlist playlist)
    {
        //Очищаем плейлист и заполняем нужными значениями
        _playlistTracks.Clear();
        for (int i = 0; i < playlist.Count; i++)
        {
            _playlistTracks.Add(playlist[i]);
        }
    }
}