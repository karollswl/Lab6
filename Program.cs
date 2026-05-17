using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Блок спроби виконання коду
        try
        {
            User user = new User("Марія");

            Battery battery = new Battery(50);

            SmartHeadband headband =
                new SmartHeadband(
                    "Muse Headband",
                    user,
                    battery
                );

            // Підписка на подію зняття стресу
            headband.StressReduced += ShowEvent;

            // Підписка на подію небезпечної команди
            headband.DangerousCommand += ShowEvent;

            headband.Work();

            BrainChip chip =
                new BrainChip(
                    "BrainChip X1",
                    user,
                    battery,
                    true
                );

            // Підписка на події чипа
            chip.StressReduced += ShowEvent;
            chip.DangerousCommand += ShowEvent;

            chip.Work();
        }

        // Перехоплення власної помилки
        catch (HeadbandException ex)
        {
            Console.WriteLine(
                "\nВласна помилка:"
            );

            Console.WriteLine(
                ex.Message
            );
        }

        // Перехоплення помилки масиву
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine(
                "\nПомилка виходу за межі масиву:"
            );

            Console.WriteLine(
                ex.Message
            );
        }

        // Перехоплення інших помилок
        catch (Exception ex)
        {
            Console.WriteLine(
                "\nІнша помилка:"
            );

            Console.WriteLine(
                ex.Message
            );
        }

        finally
        {
            Console.WriteLine(
                "\nПрограма завершила роботу."
            );
        }
    }

    // Метод-обробник подій
    static void ShowEvent(string message)
    {
        Console.WriteLine(
            $"Подія: {message}"
        );
    }
}