using System;

// Клас модуля зв’язку
public class CommunicationModule
{
    // Метод передачі команди
    public void SendCommand(string command)
    {
        Console.WriteLine(
            $"Команда передана пристрою: {command}"
        );
    }
}