using System;
using System.Collections.Generic;

// --- Підхід 1: Абстрактний Клас ---
public abstract class AbstractRootFinder
{
    protected abstract double Function(double x);

    public List<double> FindRoots(double a, double b, double step)
    {
        List<double> roots = new List<double>();

        if (a >= b || step <= 0)
        {
            throw new ArgumentException("Некоректний інтервал або крок.");
        }

        double x = a;
        while (x < b)
        {
            double f1 = Function(x);
            double f2 = Function(x + step);

            if (f1 * f2 < 0)
            {
                roots.Add(x + step / 2.0);
            }

            x += step;
        }
        return roots;
    }
}

public class CubicRootFinder : AbstractRootFinder
{
    protected override double Function(double x)
    {
        return x * x * x - 4 * x; // Приклад функції
    }
}

// --- Підхід 2: Інтерфейс ---
public interface IEquationFunction
{
    double Calculate(double x);
}

public class CosFunction : IEquationFunction
{
    public double Calculate(double x)
    {
        return Math.Cos(x);
    }
}

public static class InterfaceRootFinder
{
    public static List<double> FindRoots(IEquationFunction func, double a, double b, double step)
    {
        List<double> roots = new List<double>();

        if (a >= b || step <= 0)
        {
            throw new ArgumentException("Некоректний інтервал або крок.");
        }

        double x = a;
        while (x < b)
        {
            double f1 = func.Calculate(x);
            double f2 = func.Calculate(x + step);

            if (f1 * f2 < 0)
            {
                roots.Add(x + step / 2.0);
            }

            x += step;
        }
        return roots;
    }
}