using System;

// Клас мікропроцесора
public class Microprocessor
{
    // Метод створення команди, приймає сигнал мозку
    public string CreateCommand(int signal)
    {
        if (signal > 90)

            return "Відкрити двері";

        if (signal > 50)

            return "Увімкнути світло";

        return "Зняти стрес";
    }
}