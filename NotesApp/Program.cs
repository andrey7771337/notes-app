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
            Console.WriteLine("2. Просмотреть заметки");
            Console.WriteLine("4. Поиск заметок");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            var choice = Console.ReadLine();

            if (choice == "1")
                AddNote();
            else if (choice == "2")
                ViewNotes();
            else if (choice == "4")
                SearchNotes();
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

    static void ViewNotes()
    {
        if (notes.Count == 0)
        {
            Console.WriteLine("Заметок пока нет.");
            return;
        }
        Console.WriteLine("Заметки:");
        for (int i = 0; i < notes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {notes[i]}");
        }
    }

    static void SearchNotes()
    {
        Console.Write("Введите текст для поиска: ");
        var query = Console.ReadLine();
        var found = false;
        for (int i = 0; i < notes.Count; i++)
        {
            if (notes[i].Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"{i + 1}. {notes[i]}");
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("Ничего не найдено.");
    }
}