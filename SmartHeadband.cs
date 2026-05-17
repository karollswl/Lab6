using System;

// Головний клас розумного обруча
public class SmartHeadband
{
    private string model;

    private User user;

    private Battery battery;

    private Sensor foreheadSensor;
    private Sensor earSensor;

    private LedLight ledLight;

    private Microprocessor microprocessor;

    private CommunicationModule communicationModule;

    // Оголошення делегата (делегат зберігає методи, які приймають string)
    public delegate void HeadbandEventHandler(
        string message
    );

    // Подія зняття стресу
    public event HeadbandEventHandler StressReduced;

    // Подія небезпечної команди
    public event HeadbandEventHandler DangerousCommand;

    public string Model
    {
        get { return model; }


        set { model = value; }
    }

    // Конструктор обруча
    public SmartHeadband(
        string model,
        User user,
        Battery battery
    )
    {
        // Запис моделі
        Model = model;

        // Запис користувача
        this.user = user;

        // Запис батареї
        this.battery = battery;

        // Створення датчика чола
        foreheadSensor = new Sensor("чола");

        // Створення датчика вуха
        earSensor = new Sensor("вуха");

        // Створення LED
        ledLight = new LedLight();

        // Створення мікропроцесора
        microprocessor = new Microprocessor();

        // Створення модуля зв’язку
        communicationModule =
            new CommunicationModule();
    }

    // Головний метод роботи обруча
    public virtual void Work()
    {
        Console.WriteLine(
            $"\nОбруч {Model} починає роботу."
        );

        Console.WriteLine(
            $"Користувач: {user.Name}"
        );

        if (battery.Charge < 10)

            // Створення помилки
            throw new HeadbandException(
                "Помилка: низький заряд батареї."
            );

        // Зчитування сигналу датчиком чола
        int signal1 =
            foreheadSensor.ReadSignal();

        // Зчитування сигналу датчиком вуха
        int signal2 =
            earSensor.ReadSignal();

        // Обчислення середнього сигналу
        int averageSignal =
            (signal1 + signal2) / 2;

        // Створення команди процесором
        string command =
            microprocessor.CreateCommand(
                averageSignal
            );

        if (command == "Відкрити двері")
        {
            // Виклик події небезпеки
            DangerousCommand?.Invoke(
                "Обруч згенерував небезпечну команду."
            );

            // Створення помилки
            throw new HeadbandException(
                "Несанкціонована команда: відкрити двері."
            );
        }

        // Передача команди пристрою
        communicationModule.SendCommand(
            command
        );

        if (command == "Зняти стрес")
        {
            // Виклик події
            StressReduced?.Invoke(
                "Обруч почав режим зняття стресу."
            );
        }

        // Увімкнення LED
        ledLight.TurnOn();
    }
}