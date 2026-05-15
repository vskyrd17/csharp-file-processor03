using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class StudentManager
{
    private List<Student> students = new List<Student>();

    public void Add(Student s) => students.Add(s);

    public void DisplayAll()
    {
        Console.WriteLine("\n--- Список Студентів ---");
        if (students.Count == 0)
        {
            Console.WriteLine("Список порожній.");
            return;
        }

        for (int i = 0; i < students.Count; i++)
        {
            Console.WriteLine($"[{i}] {students[i]}");
        }
        Console.WriteLine("------------------------");
    }

    public void RemoveAt(int index)
    {
        try
        {
            if (index < 0 || index >= students.Count)
            {
                throw new IndexOutOfRangeException("Індекс для видалення знаходиться поза межами масиву.");
            }
            string removedName = students[index].LastName;
            students.RemoveAt(index);
            Console.WriteLine($"\n🗑️ Видалено елемент за індексом {index}: {removedName}");
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"\n❌ Помилка видалення: {ex.Message}");
        }
    }

    public void SaveToFile(string filePath)
    {
        try
        {
            var lines = students.Select(s => s.ToFileData()).ToList();
            File.WriteAllLines(filePath, lines);
            Console.WriteLine($"\n💾 Дані успішно збережено у файл: {filePath}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"\n❌ Помилка збереження файлу (I/O): {ex.Message}");
        }
    }

    public void LoadFromFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл не знайдено: {filePath}");
            }

            students.Clear();
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();

            foreach (string line in File.ReadAllLines(filePath))
            {
                string typeName = line.Split('\t')[0];
                if (assembly.CreateInstance(typeName) is Student studentPrototype)
                {
                    students.Add(studentPrototype.FromFileData(line));
                }
            }

            Console.WriteLine($"\n📥 {students.Count} записів успішно завантажено з файлу: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Помилка при завантаженні: {ex.GetType().Name} - {ex.Message}");
        }
    }
}