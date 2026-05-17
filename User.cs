using System;

// Клас користувача обруча
public class User
{
    private string name;

    public string Name
    {
        get { return name; }

        set { name = value; }
    }

    // Конструктор користувача
    public User(string name)
    {
        Name = name;
    }
}