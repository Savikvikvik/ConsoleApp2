
using System;

class Material
{
    public string Title;

    public Material(string title)
    {
        Title = title;
    }

    public virtual void Display()
    {
        Console.WriteLine("Название: " + Title);
    }
}

class Book : Material
{
    public string Author;

    public Book(string title, string author) : base(title)
    {
        Author = author;
    }

    public override void Display()
    {
        Console.WriteLine(Title + " - " + Author);
    }
}

class Video : Material
{
    public string Duration;

    public Video(string title, string duration) : base(title)
    {
        Duration = duration;
    }

    public override void Display()
    {
        Console.WriteLine(Title + " - " + Duration);
    }
}

class Program
{
    static void Main()
    {
        Material[] materials = new Material[]
        {
            new Book("C# для начинающих", "Иван Иванов"),
            new Video("Урок по C#", "30 минут"),
            new Book("Основы программирования", "Петр Петров"),
            new Video("Урок по ООП", "45 минут")
        };

        foreach (Material material in materials)
        {
            material.Display();
        }
    }
}
