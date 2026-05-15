using System;
using System.Linq;

class Program
{
    // --- Допоміжний метод для безпечного читання double ---
    private static double ReadDouble(string prompt)
    {
        Console.Write(prompt);
        // Використовуємо культуру, незалежну від регіональних налаштувань
        if (double.TryParse(Console.ReadLine(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result)) return result;
        return 0.0;
    }
    // -----------------------------------------------------

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("\n--- 1.2: Демонстрація пошуку коренів (Інтерактивний Інтервал) ---");

        // --- Інтерактивний Ввід ---
        double a = ReadDouble("Введіть початок інтервалу (a, напр., -5.0): ");
        double b = ReadDouble("Введіть кінець інтервалу (b, напр., 5.0): ");
        double step = ReadDouble("Введіть крок (h, напр., 0.1): ");

        // --- Підхід 1: Абстрактний клас (f(x) = x^3 - 4x) ---
        Console.WriteLine("\n[1] Абстрактний Клас (f(x) = x^3 - 4x):");
        try
        {
            var finder1 = new CubicRootFinder();
            var roots1 = finder1.FindRoots(a, b, step);
            Console.WriteLine($"Знайдені корені: {string.Join("; ", roots1.Select(r => r.ToString("F4")))}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Помилка: {ex.Message}");
        }

        // --- Підхід 2: Інтерфейс (f(x) = cos(x)) ---
        Console.WriteLine("\n[2] Інтерфейс (f(x) = cos(x)):");
        try
        {
            var roots2 = InterfaceRootFinder.FindRoots(new CosFunction(), a, b, step);
            Console.WriteLine($"Знайдені корені: {string.Join("; ", roots2.Select(r => r.ToString("F4")))}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Помилка: {ex.Message}");
        }
    }
}