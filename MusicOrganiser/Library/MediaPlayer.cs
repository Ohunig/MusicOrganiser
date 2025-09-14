using ManagedBass;
using Spectre.Console;

namespace Library;

/// <summary>
/// Класс для воспроизведения треков
/// </summary>
public class MediaPlayer
{
    //Поле
    private int stream = 0;

    /// <summary>
    /// Свойство возвращающее номер потока
    /// </summary>
    public int Stream => stream;
    
    /// <summary>
    /// Конструктор без параметров
    /// </summary>
    /// <exception cref="FileNotFoundException">Если не найдены нужные для работы файлы</exception>
    /// <exception cref="BassException">Если проблемы с ManagedBass</exception>
    public MediaPlayer()
    {
        //Получаем путь до нужного в нашей ОС файла для работы
        string nativeLibName = GetNativeLibName();
        string libPath = Path.Combine(AppContext.BaseDirectory, nativeLibName);
        if (!File.Exists(libPath))
        {
            throw new FileNotFoundException("Не удалось найти нужные файлы для работы MediaPlayer");
        }
        if (!Bass.Init())
        {
            throw new BassException();
        }
    }
    
    /// <summary>
    /// Метод для воспроизведения трека в консоли
    /// </summary>
    /// <param name="track">Трек который хотим воспроизвести</param>
    /// <exception cref="FileNotFoundException">Если файл для воспроизведения не найден</exception>
    /// <exception cref="Exception">Остальные исключения которые могут возникнуть</exception>
    public async Task PlayMusic(Track track)
    {
        //Проверка на существование файла
        if (!File.Exists(track.TrackPath))
        {
            throw new FileNotFoundException("Файл не найден");
        }
        stream = Bass.CreateStream(track.TrackPath);
        if (stream == 0)
        {
            throw new Exception("Не удалось запустить воспроизведение");
        }
        //Начинаем воспроизведение трека
        Bass.ChannelPlay(stream);
        var cancelToken = new CancellationTokenSource();
        var time = new System.Diagnostics.Stopwatch();
        //Получаем длительность трека
        double length = Bass.ChannelBytes2Seconds(stream, Bass.ChannelGetLength(stream));
        time.Start();
        AnsiConsole.MarkupLine($"[bold green]{track.Name}[/]");
        AnsiConsole.MarkupLine($"[grey]{track.Musician}[/]");
        //Создаём прогресс-бар (то есть показывем прогресс воспроизведения)
        var progress = AnsiConsole.Progress()
            .AutoClear(true) 
            .Columns( new ProgressColumn[]
            {
                new ProgressBarColumn(),
                new ElapsedTimeColumn(),
            })
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask("Воспроизведение...");
                try
                {
                    while (!task.IsFinished && !cancelToken.IsCancellationRequested)
                    {
                        // Смотрим, сколько процентов времени от трека прошло
                        double progress = (time.Elapsed.TotalSeconds / length) * 100;
                        task.Value = (float)Math.Min(progress, 100);
                        await Task.Delay(100, cancelToken.Token);
                    }
                }
                catch (TaskCanceledException)
                {
                    task.Value = 100; //Точно завершаем проуесс
                }
            });
        //Создаём также задачу, которая ожидает нажатие клавиши enter
        var keyPress = Task.Run(() =>
        {
            while (!cancelToken.Token.IsCancellationRequested)
            {
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Enter)
                {
                    cancelToken.Cancel();
                    break;
                }
                Thread.Sleep(100);
            }
        }, cancelToken.Token);
        //Если какая-то из задач завершилась, то продолжаем выполнение кода
        await Task.WhenAny(progress, keyPress);
        //Завершаем все задачи, завершаем также воспроизведение трека
        cancelToken.Cancel();
        Bass.ChannelStop(stream);
        Bass.StreamFree(stream);
    }
   
    /// <summary>
    /// Метод возвращающий название файла нужного для работы ManagedBass на ОС пользователя
    /// </summary>
    /// <returns>Название файла</returns>
    /// <exception cref="PlatformNotSupportedException">Если ОС пользователя не поддерживается</exception>
    private string GetNativeLibName()
    {
        if (OperatingSystem.IsWindows())
            return "bass.dll";
        else if (OperatingSystem.IsMacOS())
            return "libbass.dylib";
        else
            throw new PlatformNotSupportedException();
    }
}