using System;
using System.IO;
using System.Linq;

public static class FileProcessor
{
    public static void CopyLinesByLength(string sourcePath, string destPath, int maxLength)
    {
        Console.WriteLine($"\n--- 1.3: Копіювання файлу (Макс. довжина {maxLength}) ---");
        try
        {
            if (maxLength < 0)
            {
                throw new ArgumentException("Максимальна довжина рядка не може бути від'ємною.");
            }
            if (!File.Exists(sourcePath))
            {
                throw new FileNotFoundException($"Вихідний файл не знайдено: {sourcePath}");
            }

            var linesToCopy = File.ReadLines(sourcePath)
                                  .Where(line => line.Length <= maxLength);

            File.WriteAllLines(destPath, linesToCopy);

            int copiedCount = File.ReadLines(destPath).Count();

            Console.WriteLine($"\n✅ Успішно скопійовано {copiedCount} рядків з {sourcePath} до {destPath}.");
        }
        catch (ArgumentException ex) when (ex.Message.Contains("довжина"))
        {
            Console.WriteLine($"\n❌ Помилка параметрів: {ex.Message}");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"\n❌ Помилка: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"\n❌ Помилка вводу/виводу: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Невідома помилка: {ex.GetType().Name} - {ex.Message}");
        }
    }
}