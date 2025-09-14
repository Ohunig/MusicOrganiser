using System.Runtime.CompilerServices;
using Spectre.Console;

namespace Library;

/// <summary>
/// Класс для реализации главного меню
/// </summary>
public class MainMenuManager
{
    /// <summary>
    /// Поля
    /// </summary>
    private bool fileIsReaded = false;
    private FileManager fileManager;
    private Playlist originPlaylist, redactedPlaylist;
    private List<Tuple<int, List<string>>> operations;
    private GraphicsManager graphicsManager;
    private MediaPlayer mediaPlayer;
    private MusicBrainzManager musicBrainzManager;

    /// <summary>
    /// Конструктор без параметров
    /// </summary>
    public MainMenuManager()
    {
        musicBrainzManager = new MusicBrainzManager();
        mediaPlayer = new MediaPlayer();
        originPlaylist = new Playlist();
        redactedPlaylist = new Playlist();
        operations = new List<Tuple<int, List<string>>>();
        graphicsManager = new GraphicsManager(ref originPlaylist, ref redactedPlaylist, ref operations);
    }
    
    /// <summary>
    /// Метод, реализующий меню
    /// </summary>
    public async Task MainChoiceAsync()
    {
        bool fl = false;
        while (!fl)
        {
            Console.Clear();
            AnsiConsole.Clear();
            Console.Write("\u001b[2J\u001b[H");
            var mainChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold green]Выберите действие[/]")
                    .AddChoices("Ввод данных через файл", "Работа с таблицей + изменение списка", "Нарисовать дерево", "Воспроизведение трека", "Получить информацию о треке из MusicBrainz", "Дополнить/исправить данные на данные MusicBrainz", "Выход")
            );
            switch (mainChoice)
            {
                case "Ввод данных через файл":
                    Console.WriteLine("Введите полный путь до файла");
                    try
                    {
                        //Создаём нового fileManager и пытаемся получить плейлист из файла, который даёт нам пользователь
                        fileManager = new FileManager(Console.ReadLine());
                        Playlist playlist = new Playlist();
                        playlist = fileManager.GetPlaylistFromFile();
                        //Копируем данные во все плейлисты
                        originPlaylist.CopyFrom(playlist);
                        redactedPlaylist.CopyFrom(playlist);
                        fileIsReaded = true;
                        Console.WriteLine("Ввод выполнен успешно");
                    }
                    catch (FileNotFoundException) //Обработка исключений
                    {
                        Console.WriteLine("Файл не найден");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine("Операцию выполнить не удалось");
                    }
                    Console.WriteLine("Для продолжения нажмите enter");
                    Console.ReadLine();
                    break;
                case "Работа с таблицей + изменение списка":
                    if (!fileIsReaded) // Проверка введены ли данные
                    {
                        Console.WriteLine("Для выполнения операции сначала введите данные из файла.\nДля продолжения нажмите enter");
                        Console.ReadLine();
                    } else
                    {
                        //Запуск рисования таблицы и выбора действий с данными для пользователя
                        graphicsManager.ReleaseMainTable();
                    }
                    break;
                case "Нарисовать дерево":
                    if (!fileIsReaded) // Проверка введены ли данные
                    {
                        Console.WriteLine("Для выполнения операции сначала введите данные из файла.\nДля продолжения нажмите enter");
                    }
                    else
                    {
                        //Запуск рисования дерева
                        graphicsManager.DrawTree();
                        Console.WriteLine("Для продолжения нажмите enter");
                    }
                    Console.ReadLine();
                    break;
                case "Получить информацию о треке из MusicBrainz":
                    Console.WriteLine("Введите название трека и имя исполнителя");
                    string? trackName = Console.ReadLine();
                    string? artistName = Console.ReadLine();
                    //Получение трека с доступными нам данными
                    Track? receivedTrack = await musicBrainzManager.GetTrackAsync(trackName, artistName);
                    if (receivedTrack == null) Console.WriteLine("Трек не найден");
                    else
                    {
                        //Вывод всех данных
                        AnsiConsole.MarkupLine("[bold green]Полученные данные[/]");
                        AnsiConsole.MarkupLine("[red]Название:[/] " + trackName);
                        AnsiConsole.MarkupLine("[red]Исполнитель:[/] " + artistName);
                        AnsiConsole.MarkupLine("[red]Альбом:[/] " + receivedTrack.Album);
                        AnsiConsole.MarkupLine("[red]Год:[/] " + receivedTrack.Year);
                        AnsiConsole.MarkupLine("[red]Жанр:[/] " + receivedTrack.Genre);
                    }
                    Console.WriteLine("Для продолжения нажмите enter");
                    Console.ReadLine();
                    break;
                case "Дополнить/исправить данные на данные MusicBrainz":
                    if (!fileIsReaded) // Проверка, введены ли данные
                    {
                        Console.WriteLine("Для выполнения операции сначала введите данные из файла.\nДля продолжения нажмите enter");
                    }
                    else
                    {
                        //Исправляем данные на полученные от MusicBrainz
                        originPlaylist.CopyFrom(await musicBrainzManager.CorrectPlaylistAsync(originPlaylist));
                        Console.WriteLine("Данные изменены. Для продолжения нажмите enter");
                    }
                    Console.ReadLine();
                    break;
                case "Воспроизведение трека":
                    if (!fileIsReaded) // Проверка, введены ли данные
                    {
                        Console.WriteLine("Для выполнения операции сначала введите данные из файла.\nДля продолжения нажмите enter");
                        Console.ReadLine();
                    }
                    else
                    {
                        //Создаём список из треков, у которых есть путь до файла mp3/wav
                        List <Track> tracksCanPlay = new List<Track>();
                        for (int i = 0; i < originPlaylist.Count; i++)
                        {
                            if (originPlaylist[i].TrackPath != "")
                            { 
                                tracksCanPlay.Add(originPlaylist[i]);
                            } 
                        }
                        //Рисуем таблицу с доступными треками
                        graphicsManager.DrawMP3MusicTable();
                        Console.WriteLine("Введите номер трека, который хотите воспроизвести");
                        string? userInput = Console.ReadLine();
                        if (int.TryParse(userInput, out int result) && result > 0 && result <= tracksCanPlay.Count)
                        {
                            try
                            { 
                                Console.Clear();
                                Console.Write("\u001b[2J\u001b[H");
                                //Запускаем проигрывание музыки
                                await mediaPlayer.PlayMusic(tracksCanPlay[result - 1]);
                                AnsiConsole.MarkupLine("[red]Воспроизведение прервано! Для выхода нажмите enter[/]");
                                try
                                {
                                    //Очищаем консоль
                                    AnsiConsole.Write(new Markup("\u001b[2J\u001b[3J\u001b[H"));
                                } catch (Exception)
                                {
                                    Console.ReadLine();
                                }
                            }
                            catch (FileNotFoundException ex) // Обрабатываем исключения
                            {
                                Console.WriteLine(ex.Message);
                                Console.WriteLine("Для продолжения нажмите enter");
                                Console.ReadLine();
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.Message);
                                Console.WriteLine("Для продолжения нажмите enter");
                                Console.ReadLine();
                            }
                        }
                        else // Если номер трека некорректен
                        {
                            Console.WriteLine("Трека с таким номером не существует");
                            Console.WriteLine("Для продолжения нажмите enter");
                            Console.ReadLine();
                        }
                    }
                    break;
                case "Выход":
                    fl = true;
                    break;
            }
        }
        //Перед завершением программы, сохраняем данные обратно в файл, данный пользователем изначально
        if (fl & fileIsReaded)
        {
            try
            {
                //Сохраняем
                fileManager.SetToFile(originPlaylist);
            } 
            catch (Exception)
            {
                Console.WriteLine("Загрузить файл не удалось. Для продолжения нажмите enter.");
                Console.ReadLine();
            }
        }
    }
}