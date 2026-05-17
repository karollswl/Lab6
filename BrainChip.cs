using System;

// Похідний клас BrainChip
public class BrainChip : SmartHeadband
{
    private bool implanted;

    public bool Implanted
    {
        get { return implanted; }

        set { implanted = value; }
    }

    // Конструктор чипа
    public BrainChip(
        string model,
        User user,
        Battery battery,
        bool implanted
    )

        : base(model, user, battery)
    {
        // Запис стану вживлення
        Implanted = implanted;
    }

    public override void Work()
    {
        if (!Implanted)

            // Створення помилки
            throw new HeadbandException(
                "Чип не вживлений у людину."
            );

        Console.WriteLine(
            "\nПочинає роботу чип для вживлення."
        );

        // Виклик методу Work батьківського класу
        base.Work();

        Console.WriteLine(
            "Чип швидко передає думкові команди."
        );
    }
}