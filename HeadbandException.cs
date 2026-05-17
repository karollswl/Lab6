using System;

// Власний клас помилки
public class HeadbandException : Exception
{
    // Конструктор помилки
    public HeadbandException(string message)

        // Передаємо текст помилки в Exception
        : base(message)
    {
    }
}