using System;
using System.Collections.Generic;

class Program
{
    static List<string> notes = new List<string>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1. Добавить заметку");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            var choice = Console.ReadLine();

            if (choice == "1")
                AddNote();
            else if (choice == "0")
                return;
        }
    }

    static void AddNote()
    {
        Console.Write("Введите заметку: ");
        var text = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(text))
        {
            notes.Add(text);
            Console.WriteLine("Заметка добавлена.");
        }
    }
}