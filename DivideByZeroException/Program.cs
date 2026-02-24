using System;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            Console.Write("Введіть перше число: ");
            decimal a = decimal.Parse(Console.ReadLine() ?? "");

            Console.Write("Введіть друге число (дільник): ");
            decimal b = decimal.Parse(Console.ReadLine() ?? "");

            if (b == 0)
                throw new DivideByZeroException();

            decimal result = a / b;
            Console.WriteLine($"Результат: {result}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Помилка: ділити на 0 не можна!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Помилка: введено не число.");
        }
        finally
        {
            Console.WriteLine("Кінець роботи програми.");
        }
    }
}