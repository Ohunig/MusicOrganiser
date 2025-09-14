namespace Library;

/// <summary>
/// Абстрактный класс с реализованным конструктором
/// </summary>
public abstract class ProducedManager
{
    //поля
    protected Playlist originPlaylist, redactedPlaylist;
    protected List<Tuple<int, List<string>>> operations;

    /// <summary>
    /// Реализованный конструктор
    /// </summary>
    /// <param name="originPlaylist">плейлист который не будет изменяться</param>
    /// <param name="redactedPlaylist">плейлист к которому применяются сортировки/фильтры</param>
    /// <param name="operations">операции которые добавил пользователь</param>
    public ProducedManager(ref Playlist originPlaylist, ref Playlist redactedPlaylist, ref List<Tuple<int, List<string>>> operations)
    {
        this.originPlaylist = originPlaylist;
        this.redactedPlaylist = redactedPlaylist;
        this.operations = operations;
    }
}