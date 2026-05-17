using System;

// Клас датчика
public class Sensor
{
    private string type;

    public string Type
    {
        get { return type; }

        set { type = value; }
    }

    // Конструктор датчика
    public Sensor(string type)
    {
        Type = type;
    }

    // Метод зчитування сигналу мозку
    public int ReadSignal()
    {
        Console.WriteLine(
            $"Датчик {Type} зчитує сигнал мозку."
        );

        // Повертаємо умовний сигнал
        return 75;
    }
}