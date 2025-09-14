//Козаченко Виталий Максимович 247-2 Вариант 9 B-side
using System;
using Library;
using ManagedBass;

/// <summary>
/// Главный класс программы
/// </summary>
class Program
{
    /// <summary>
    /// Main
    /// </summary>
    public static async Task Main()
    {
        try
        {
            MainMenuManager manager = new MainMenuManager();
            await manager.MainChoiceAsync(); //Запуск менеджера (главное меню, повторение решения)
        }
        catch (FileNotFoundException ex) //Обработка всех возможных исключений
        {
            Console.WriteLine(ex.Message);
        }
        catch (BassException)
        {
            Console.WriteLine("Ошибка в работе библиотеки ManagedBass");
        }
        catch (PlatformNotSupportedException)
        {
            Console.WriteLine("Ваша платформа не поддерживается");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}