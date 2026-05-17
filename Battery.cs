using System;

// Клас батареї
public class Battery
{
    private int charge;

    public int Charge
    {
        get { return charge; }

        set
        {
            if (value < 0 || value > 100)

                // Створюємо власну помилку
                throw new HeadbandException(
                    "Заряд батареї має бути від 0 до 100."
                );

            // Якщо все нормальн, то записуємо значення
            charge = value;
        }
    }

    // Конструктор батареї
    public Battery(int charge)
    {
        Charge = charge;
    }
}