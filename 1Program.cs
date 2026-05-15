using System;
using System.IO;

class Program
{
    // --- Допоміжні методи для безпечного вводу ---
    private static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int result)) return result;
        return 0;
    }

    private static decimal ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        
        if (decimal.TryParse(Console.ReadLine(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal result)) return result;
        return 0.00m;
    }
   
    private static void AddNewStudentInteractive(StudentManager manager)
    {
        Console.WriteLine("\n--- Введення нового студента ---");
        Console.WriteLine("Типи: 1 - Бюджетний, 2 - Контрактний");
        string type = ReadString("Введіть тип студента (1/2): ");
        string last = ReadString("Введіть Прізвище: ");
        string first = ReadString("Введіть Ім'я: ");
        int course = ReadInt("Введіть Курс: ");
        string specialty = ReadString("Введіть Спеціальність: ");

        Student newStudent = null;

        if (type == "1")
        {
            newStudent = new BudgetStudent(first, last, course, specialty);
        }
        else if (type == "2")
        {
            decimal amount = ReadDecimal("Введіть Суму контракту (напр., 18500.00): ");
            newStudent = new ContractStudent(first, last, course, specialty, amount);
        }

        if (newStudent != null)
        {
            manager.Add(newStudent);
        }
        else
        {
            Console.WriteLine("❌ Некоректний тип студента. Додавання скасовано.");
        }
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("\n--- 1.1: Демонстрація Студентів (Інтерактивний Ввід) ---");
        var manager = new StudentManager();

        AddNewStudentInteractive(manager);

        // Демонстрація поліморфізму
        manager.Add(new BudgetStudent("Олена", "Петренко", 1, "Менеджмент"));

        manager.DisplayAll();

        // Збереження та завантаження
        const string studentFile = "students_data.txt";
        manager.SaveToFile(studentFile);
        manager.LoadFromFile(studentFile);
        manager.DisplayAll();
    }
}