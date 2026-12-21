using System;
using System.Collections.Generic;

class Program
{
    static List<string> notes = new List<string>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("2. Просмотреть заметки");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            var choice = Console.ReadLine();

            if (choice == "2")
                ViewNotes();
            else if (choice == "0")
                return;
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
}