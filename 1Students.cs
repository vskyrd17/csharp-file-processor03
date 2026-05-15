using System;
using System.IO;

public abstract class Student
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public int Course { get; set; }
    public string Specialty { get; set; } = "";

    protected Student() { }

    protected Student(string firstName, string lastName, int course, string specialty)
    {
        FirstName = firstName;
        LastName = lastName;
        Course = course;
        Specialty = specialty;
    }

    public override string ToString()
    {
        return $"Студент: {LastName} {FirstName}, Курс: {Course}, Спеціальність: {Specialty}";
    }

    public abstract string ToFileData();
    public abstract Student FromFileData(string data);
}

public class BudgetStudent : Student
{
    public BudgetStudent() { }
    public BudgetStudent(string firstName, string lastName, int course, string specialty)
        : base(firstName, lastName, course, specialty) { }

    public override string ToString()
    {
        return $"{base.ToString()}, Форма: Бюджет";
    }

    public override string ToFileData()
    {
        return $"{this.GetType().FullName}\t{LastName}\t{FirstName}\t{Course}\t{Specialty}";
    }

    public override Student FromFileData(string data)
    {
        string[] parts = data.Split('\t');
        if (parts.Length < 5) throw new FormatException("Некоректний формат даних для BudgetStudent.");
        return new BudgetStudent(firstName: parts[2], lastName: parts[1], course: int.Parse(parts[3]), specialty: parts[4]);
    }
}

public class ContractStudent : Student
{
    public decimal ContractAmount { get; set; }
    public ContractStudent() { }
    public ContractStudent(string firstName, string lastName, int course, string specialty, decimal contractAmount)
        : base(firstName, lastName, course, specialty)
    {
        ContractAmount = contractAmount;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Форма: Контракт, Сума: {ContractAmount:C}";
    }

    public override string ToFileData()
    {
        return $"{this.GetType().FullName}\t{LastName}\t{FirstName}\t{Course}\t{Specialty}\t{ContractAmount}";
    }

    public override Student FromFileData(string data)
    {
        string[] parts = data.Split('\t');
        if (parts.Length < 6) throw new FormatException("Некоректний формат даних для ContractStudent.");
        return new ContractStudent(firstName: parts[2], lastName: parts[1], course: int.Parse(parts[3]), specialty: parts[4], contractAmount: decimal.Parse(parts[5]));
    }
}