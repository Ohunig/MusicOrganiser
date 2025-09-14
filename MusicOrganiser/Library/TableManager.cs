using Spectre.Console;

namespace Library;

/// <summary>
/// Класс для работы с множественным выбором для редактирования таблицы и данных.
/// </summary>
public class TableManager : ProducedManager
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="originPlaylist">Плейлист, который не меняется при сортировках и фильтрациях</param>
    /// <param name="redactedPlaylist">Плейлист, который меняется при сортировке и фильтрации</param>
    /// <param name="operations">Операции, которые пользователь хочет произвести с таблицей (сортировки/фильтрации)</param>
    public TableManager(ref Playlist originPlaylist, ref Playlist redactedPlaylist, ref List<Tuple<int, List<string>>> operations)
        : base(ref originPlaylist, ref redactedPlaylist, ref operations) {}

    /// <summary>
    /// Выбор действия с таблицей, либо действия с данными
    /// </summary>
    /// <returns>true если пользователь хочет выйти из данного меню</returns>
    public bool TableChoice(ref int lr)
    {
        //Создаём выбор для пользователя
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .AddChoices("Перелистнуть страницу влево", "Перелистнуть страницу вправо", "Изменить список сортировок/фильтров", "Добавить новый трек", "Редактировать трек", "Удалить трек",
                    "Вернуться в главное меню"));
        bool fl = false;
        switch (choice)
        {
            case "Перелистнуть страницу влево":
                lr = 1;
                break;
            case "Перелистнуть страницу вправо":
                lr = 2;
                break;
            case "Изменить список сортировок/фильтров":
                //Получаем операцию после того как пользователь сделал выбор
                Tuple<int, List<string>>? operation = KombinateSortFilterChoice();
                if (operation != null) //Если операция - сортировка или фильтрация, то добавляем в список операций
                {
                    operations.Add(operation);
                }
                break;
            case "Добавить новый трек":
                try
                {
                    //Добавляем новый трек в плейлист после того как пользователь сделал выбор
                    Track newTrack = NewTrackChoice();
                    originPlaylist.AddTrack(newTrack);
                }
                catch (ArgumentException e) //Обработка исключений
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Для продолжения нажмите enter");
                    Console.ReadLine();
                }
                break;
            case "Редактировать трек":
                Console.WriteLine("Введите номер трека из таблицы");
                string? ind = Console.ReadLine();
                //Проверяем, подходит ли нам полученный от пользователя номер
                if (int.TryParse(ind, out int index) && index >= 1 && index <= redactedPlaylist.Count)
                {
                    --index;
                    try
                    {
                        //Получаем отредактированный трек после того как пользователь сделал выбор
                        Track redactTrack = RedactTrackChoice(redactedPlaylist[index]);
                        int index2 = -1;
                        //Ищем трек в массиве originPlaylist чтобы менять его сразу в основной таблице (в меняющуюся таблицу это перенесётся автоматически)
                        for (int i = 0; i < originPlaylist.Count; i++)
                        {
                            if (originPlaylist[i] == redactedPlaylist[index])
                            {
                                index2 = i;
                                break;
                            }
                        }
                        originPlaylist[index2] = redactTrack;
                    }
                    catch (ArgumentException e) //Обработка исключений
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine("Для продолжения нажмите enter");
                        Console.ReadLine();
                    }
                }
                else
                {
                    Console.WriteLine("Некорректный индекс. Для продолжения нажмите enter.");
                    Console.ReadLine();
                }
                break;
            case "Удалить трек":
                Console.WriteLine("Введите номер трека из таблицы");
                string? indx = Console.ReadLine();
                //Проверяем, подходит ли нам введённый индекс
                if (int.TryParse(indx, out int index1) && index1 >= 1 && index1 <= redactedPlaylist.Count)
                {
                    --index1;
                    int index2 = -1;
                    //Ищем трек в массиве originPlaylist чтобы менять его сразу в основной таблице
                    for (int i = 0; i < originPlaylist.Count; i++)
                    {
                        if (originPlaylist[i] == redactedPlaylist[index1])
                        {
                            index2 = i;
                            break;
                        }
                    }
                    originPlaylist.RemoveTrack(index2);
                } else
                {
                    Console.WriteLine("Некорректный индекс. Для продолжения нажмите enter.");
                    Console.ReadLine();
                }
                break;
            case "Вернуться в главное меню":
                //После того как fl становится равен true мы выходим из цикла
                fl = true;
                break;
        }
        //Изменяем redactedPlaylist (То есть сначала восстанавливаем изначальные значения, а потом применяем все операции)
        redactedPlaylist.CopyFrom(originPlaylist);
        foreach (var operation in operations)
        {
            if (operation.Item1 == 1) // В зависимости от типа операции соритруем или фильтруем
            {
                redactedPlaylist.Sort(Convert.ToInt32(operation.Item2[0]), Convert.ToBoolean(Convert.ToInt32(operation.Item2[1])));
            } else
            {
                redactedPlaylist.Filter(Convert.ToInt32(operation.Item2[0]), operation.Item2);
            }
        }
        return fl;
    }

    /// <summary>
    /// Метод для того, чтобы пользователь выбрал: Добавить сортировку, добавить фильтрацию, удалить сортировку или фильтрацию
    /// </summary>
    /// <returns>Пара обозначающая операцию (сортировку или фильтрацию)</returns>
    private Tuple<int, List<string>>? KombinateSortFilterChoice()
    {
        Console.Clear();
        Console.Write("\u001b[2J\u001b[H");
        //Создаём выбор для пользователя
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold green]Что делаем[/]")
                .AddChoices("Добавить сортировку", "Добавить фильтр", "Удалить сортировку/фильтр")
        );
        switch (choice)
        {
            case "Добавить сортировку":
                //Просто возвращаем сортировку, которую выбрал пользователь
                return Tuple.Create(1, SortChoice());
            case "Добавить фильтр":
                //Просто возвращаем фильтр, который выбрал пользователь
                return Tuple.Create(2, FilterChoice());
            case "Удалить сортировку/фильтр":
                if (operations.Count == 0) //Проверяем, есть ли вообще у нас операции
                {
                    Console.WriteLine("Нет операций, для продолжения нажмите enter.");
                    Console.ReadLine();
                    break;
                }
                //Выводим список доступных для удаления операций
                string[] names = new string[operations.Count];
                for (int i = 0; i < operations.Count; i++) 
                {
                    if (operations[i].Item1 == 1) names[i] = $"{i + 1} Сортировка";
                    else names[i] = $"{i + 1} Фильтр";
                }
                //Предоставляем выбор пользователю
                var delete = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold green]Выберите что хотите удалить[/]")
                        .AddChoices(names)
                );
                //Удаляем выбранную операцию
                operations.RemoveAt(Convert.ToInt32(delete.Split(' ')[0]) - 1);
                return null;
        }
        return null;
    }
    
    /// <summary>
    /// Метод, который возвращает выбранную пользователем сортировку
    /// </summary>
    /// <returns>Список (первое значение - номер столбца, второе - направление сортировки)</returns>
    private List<string> SortChoice()
    {
        //Даём пользователю выбор последовательно
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold green]По какому столбцу сортируем[/]")
                .AddChoices("Название", "Исполнитель", "Альбом", "Год выпуска", "Жанр")
        );
        var choice2 = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold green]Направление сортировки[/]")
                .AddChoices("От меньшего к большему", "От большего к меньшему")
        );
        //Создаём список который будем возвращать
        List<string> ans = new List<string>();
        switch (choice)
        {
            case "Название": ans.Add("0"); break;
            case "Исполнитель": ans.Add("1"); break;
            case "Альбом": ans.Add("2"); break;
            case "Год выпуска": ans.Add("3"); break;
            case "Жанр": ans.Add("4"); break;
        }
        //Добавляем направление сортировки
        switch (choice2)
        {
            case "От меньшего к большему": ans.Add("0"); break;
            case "От большего к меньшему": ans.Add("1"); break;
        }
        return ans;
    }

    /// <summary>
    /// Метод, который возвращает выбранную пользователем фильтрацию
    /// </summary>
    /// <returns>Список (первое значение - номер столбца, последующие значения - значения которые должны остаться)</returns>
    private List<string> FilterChoice()
    {
        //Создаём выбор
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold green]По какому столбцу фильтруем[/]")
                .AddChoices("Название", "Исполнитель", "Альбом", "Год выпуска", "Жанр")
        );
        List<string> ans = new List<string>();
        switch (choice)
        {
            case "Название": ans.Add("0"); break;
            case "Исполнитель": ans.Add("1"); break;
            case "Альбом": ans.Add("2"); break;
            case "Год выпуска": ans.Add("3"); break;
            case "Жанр": ans.Add("4"); break;
        }
        //Пользователь вводит все поля которые должны остаться
        Console.WriteLine("Введите все элементы, которые должны остаться. Для завершения введите 0.");
        string? str;
        while ((str = Console.ReadLine()) != "0" && str != null)
        {
            ans.Add(str);
        }
        return ans;
    }

    /// <summary>
    /// Метод для создания пользователем нового трека
    /// </summary>
    /// <returns>Новый трек который хотим добавить в наши данные</returns>
    private Track NewTrackChoice()
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .AddChoices("Добавление без пути до файла mp3/wav", "Добавление с путём до файла mp3/wav")
        );
        Console.Clear();
        Console.Write("\u001b[2J\u001b[H");
        //Пользователь вводит все поля нужные для создания трека
        Console.WriteLine("Введите все поля в нужном порядке");
        string?[] s = new string?[6];
        for (int i = 0; i < 5; i++)
        {
            s[i] = Console.ReadLine();
        }
        s[5] = "";
        //Если хотим ввести с путём до файла
        if (choice == "Добавление с путём до файла mp3/wav")
        {
            s[5] = Console.ReadLine();
        }
        return new Track(s[0], s[1], s[2], s[3], s[4], s[5]);
    }

    /// <summary>
    /// Метод для выбора пользователем, что в треке будем менять, и изменения
    /// </summary>
    /// <param name="track">Трек который хотим изменить</param>
    /// <returns>Изменённый трек</returns>
    private Track RedactTrackChoice(Track track)
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Выберите, что будем менять")
                .AddChoices("Название", "Исполнитель", "Альбом", "Год выпуска", "Жанр", "Путь до файла mp3/wav")
        );
        //создаём массив с нашими значениями чтобы в дальнейшем одно из них заменить
        string[] s = new string[] {track.Name, track.Musician, track.Album, $"{track.Year}", track.Genre, track.TrackPath};
        Console.WriteLine("Введите значение, на которое хотите заменить");
        string? sw = Console.ReadLine();
        //Изменяем трек
        switch (choice)
        {
            case "Название":
                s[0] = sw;
                break;
            case "Исполнитель":
                s[1] = sw;
                break;
            case "Альбом":
                s[2] = sw;
                break;
            case "Год выпуска":
                s[3] = sw;
                break;
            case "Жанр":
                s[4] = sw;
                break;
            case "Путь до файла mp3/wav":
                s[5] = sw;
                break;
        }
        return new Track(s[0], s[1], s[2], s[3], s[4], s[5]);
    }
}