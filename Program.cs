using System.Globalization;
using ClassProduct;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Ввод информации о товаре ===\n");

        try
        {
            string name = ReadNonEmptyString("Наименование");
            string manufacturer = ReadNonEmptyString("Производитель");
            decimal price = ReadPositiveDecimal("Цена (например, 99.90)");
            DateTime prodDate = ReadDate("Дата производства (дд.мм.гггг)");
            DateTime expDate = ReadDateAfter("Срок годности (дд.мм.гггг)", prodDate);

            var product = new Product(name, manufacturer, price, prodDate, expDate);

            Console.WriteLine("\n=== Информация о товаре ===");
            Console.WriteLine(product);

            if (product.IsExpired)
                Console.WriteLine("ВНИМАНИЕ: Товар просрочен!");
            else
                Console.WriteLine("Товар годен.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка при создании товара: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static string ReadNonEmptyString(string prompt)
    {
        Console.Write($"{prompt}: ");
        string input = Console.ReadLine()?.Trim();
        while (string.IsNullOrWhiteSpace(input))
        {
            Console.Write("Ошибка: значение не может быть пустым. Повторите ввод: ");
            input = Console.ReadLine()?.Trim();
        }
        return input;
    }

    static decimal ReadPositiveDecimal(string prompt)
    {
        Console.Write($"{prompt}: ");
        string input = Console.ReadLine()?.Trim();
        decimal result;
        while (!decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out result) || result <= 0)
        {
            Console.Write("Ошибка: введите положительное число (например, 99.90): ");
            input = Console.ReadLine()?.Trim();
        }
        return result;
    }

    static DateTime ReadDate(string prompt)
    {
        Console.Write($"{prompt}: ");
        string input = Console.ReadLine()?.Trim();
        DateTime result;
        while (!DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
        {
            Console.Write("Ошибка: введите дату в формате дд.мм.гггг (например, 31.12.2023): ");
            input = Console.ReadLine()?.Trim();
        }
        return result;
    }

    static DateTime ReadDateAfter(string prompt, DateTime afterDate)
    {
        while (true)
        {
            DateTime date = ReadDate(prompt);
            if (date > afterDate)
                return date;
            Console.WriteLine($"Ошибка: срок годности должен быть позже {afterDate:dd.MM.yyyy}.");
        }
    }
}