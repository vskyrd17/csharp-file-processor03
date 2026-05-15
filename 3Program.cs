using System;
using System.IO;
using System.Linq;

class Program
{
    // --- Допоміжний метод для безпечного читання цілого числа ---
    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int result)) return result;
        return -1; // Повертаємо -1, щоб сигналізувати про помилку
    }
    // -----------------------------------------------------------

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("\n--- 1.3: Демонстрація Копіювання Файлів (Інтерактивний Ввід) ---");

        // Створення тестового вхідного файлу source.txt
        File.WriteAllLines("source.txt", new[] {
            "Рядок 1: Дуже короткий.",
            "Рядок 2: Це дуже довгий рядок, який точно перевищить ліміт 30 символів.",
            "Рядок 3: Ще один короткий рядок. (29 символів)"
        });
        Console.WriteLine("Створено source.txt для тестування.");

        // --- Інтерактивний Ввід ---
        int maxLength = ReadInt("\nВведіть максимальну довжину рядка для копіювання (напр., 30): ");

        if (maxLength >= 0)
        {
            // Виклик методу копіювання з FileProcessor.cs
            FileProcessor.CopyLinesByLength("source.txt", "destination_interactive.txt", maxLength);

            Console.WriteLine("\nВміст destination_interactive.txt:");
            if (File.Exists("destination_interactive.txt"))
            {
                Console.WriteLine(File.ReadAllText("destination_interactive.txt"));
            }
        }
        else
        {
            Console.WriteLine("\n❌ Некоректне значення довжини.");
        }

        // Демонстрація обробки винятку (FileNotFoundException)
        Console.WriteLine("\nСпроба копіювання з неіснуючого файлу:");
        FileProcessor.CopyLinesByLength("non_existent_file.txt", "out.txt", 10);
    }
}