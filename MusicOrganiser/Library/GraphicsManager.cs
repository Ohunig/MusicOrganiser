namespace Library;
using Spectre.Console;

/// <summary>
/// Класс для рисования графики (таблицы, дерево)
/// </summary>
public class GraphicsManager : ProducedManager
{
    //Поле
    private TableManager tableManager;
    
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="originPlaylist">Плейлист, который не изменяется</param>
    /// <param name="redactedPlaylist">Плейлист, к которому применяются сортровки и фильтрации</param>
    /// <param name="operations">Операции (сортировки/фильтрации)</param>
    public GraphicsManager(ref Playlist originPlaylist, ref Playlist redactedPlaylist,
        ref List<Tuple<int, List<string>>> operations)
        : base(ref originPlaylist, ref redactedPlaylist, ref operations)
    {
        tableManager = new TableManager(ref originPlaylist, ref redactedPlaylist, ref operations);
    }
    
    /// <summary>
    /// Отрисовка главной таблицы
    /// </summary>
    public void ReleaseMainTable()
    {
        int pos = 0;
        while (true)
        {
            Console.Clear();
            Console.Write("\u001b[2J\u001b[H");
            //Создаём нашу таблицу
            var table = new Table()
                        .Title("[bold green]Данные о песнях[/]")
                        .AddColumns("Номер", "Название", "Исполнитель", "Альбом", "Год выпуска", "Жанр");
            //Заполняем значениями. Выводим только по 5 треков на странице
            for (int i = pos; i < redactedPlaylist.Count && i < pos + 5; i++)
            {
                table.AddRow($"{i + 1}", redactedPlaylist[i].Name, redactedPlaylist[i].Musician, redactedPlaylist[i].Album, $"{redactedPlaylist[i].Year}", redactedPlaylist[i].Genre);
            }
            AnsiConsole.Write(table);
            //Запуск выбора для пользователя
            int lr = 0;
            if (tableManager.TableChoice(ref lr)) {
                Console.Clear();
                Console.Write("\u001b[2J\u001b[H");
                break;
            }
            //Перелистываем страницу если нужно
            if (lr == 1)
            {
                if (pos - 5 >= 0) pos -= 5;
            }
            else if (lr == 2)
            {
                if (pos + 5 < redactedPlaylist.Count) pos += 5;
            }
        }
    }

    /// <summary>
    /// Отрисовка таблицы с треками которые можно воспроизвести
    /// </summary>
    public void DrawMP3MusicTable()
    {
        int counter = 1;
        Console.Clear();
        Console.Write("\u001b[2J\u001b[H");
        //Создание таблицы
        var table = new Table()
            .Title("[bold green]Данные о песнях[/]")
            .AddColumns("Номер", "Название", "Исполнитель", "Альбом", "Год выпуска", "Жанр");
        //Заполняем значениями
        for (int i = 0; i < originPlaylist.Count; i++)
        {
            if (originPlaylist[i].TrackPath != "")
            { 
                table.AddRow($"{counter++}", originPlaylist[i].Name, originPlaylist[i].Musician, originPlaylist[i].Album, $"{originPlaylist[i].Year}", originPlaylist[i].Genre);
            } 
        }
        AnsiConsole.Write(table);
    }

    /// <summary>
    /// Метод для отрисовки дерева
    /// </summary>
    public void DrawTree()
    {
        Console.Clear();
        Console.Write("\u001b[2J\u001b[H");
        //Словарь содержащий все данные о дереве
        Dictionary<string, Dictionary<string, List<string>>> treeDict = new Dictionary<string, Dictionary<string, List<string>>>();
        //Последовательно добавляем каждый трек со всей его иерархией в дерево
        for (int i = 0; i < originPlaylist.Count; i++)
        {
            //Если ключа нет то добавляем, также добавляем и значение к нему. Аналогично делаем дальше с каждым слоем
            if (!treeDict.ContainsKey(originPlaylist[i].Musician))
            {
                treeDict.Add(originPlaylist[i].Musician, new Dictionary<string, List<string>>());
                treeDict[originPlaylist[i].Musician].Add(originPlaylist[i].Album, new List<string>());
                treeDict[originPlaylist[i].Musician][originPlaylist[i].Album].Add(originPlaylist[i].Name);
            }
            else
            {
                if (!treeDict[originPlaylist[i].Musician].ContainsKey(originPlaylist[i].Album))
                {
                    treeDict[originPlaylist[i].Musician].Add(originPlaylist[i].Album, new List<string>());
                    treeDict[originPlaylist[i].Musician][originPlaylist[i].Album].Add(originPlaylist[i].Name);
                }
                else
                {
                    if (!treeDict[originPlaylist[i].Musician][originPlaylist[i].Album].Contains(originPlaylist[i].Name))
                    {
                        treeDict[originPlaylist[i].Musician][originPlaylist[i].Album].Add(originPlaylist[i].Name);
                    }
                }
            }
        }
        //Создаём список деревьев, так как у нас может быть много разных исполнителей, а значит и много деревьев
        List<Tree> trees = new List<Tree>();
        //Заполняем деревья
        foreach (var t1 in treeDict)
        {
            trees.Add(new Tree(t1.Key));
            foreach (var t2 in t1.Value)
            {
                var album = trees[trees.Count - 1].AddNode(t2.Key);
                foreach (var t3 in t2.Value)
                {
                    album.AddNode(t3);
                }
            }
        }
        //Отрисовываем
        foreach (var tree in trees)
        {
            AnsiConsole.Write(tree);
        }
    }
}