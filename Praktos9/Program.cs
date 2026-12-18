using System;
using System.IO;
using System.Text;

internal class Program
{
    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Работа с текстовым файлом:");
            Console.WriteLine("1. Перевести строчные русские и латинские буквы в заглавные");
            Console.WriteLine("2. Вывести подстроку между первым и последним пробелом");
            Console.WriteLine("3. Подсчитать слова, начинающиеся с заглавной буквы");
            Console.WriteLine("4. Разделить строку по символу-разделителю");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт меню: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Ошибка: введите число от 0 до 4.");
                choice = -1;
                continue;
            }

            switch (choice)
            {
                case 1:
                    Task1();
                    break;
                case 2:
                    Task2();
                    break;
                case 3:
                    Task3();
                    break;
                case 4:
                    Task4();
                    break;
                case 0:
                    Console.WriteLine("Работа программы завершена.");
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }
        while (choice != 0);
    }

    // Чтение первой строки входного файла
    static string ReadFirstLine()
    {
        Console.Write("Введите путь к входному файлу: ");
        string path = Console.ReadLine() ?? "";

        if (!File.Exists(path))
        {
            Console.WriteLine("Ошибка: файл не найден.");
            return null;
        }

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);

        if (lines.Length == 0)
        {
            Console.WriteLine("Ошибка: файл пуст.");
            return null;
        }

        return lines[0];
    }

    // Запись результата в выходной файл
    static void SaveResult(string result)
    {
        Console.Write("Введите путь к выходному файлу: ");
        string path = Console.ReadLine() ?? "";

        try
        {
            File.WriteAllText(path, result, Encoding.UTF8);
            Console.WriteLine("Результат сохранён: " + Path.GetFullPath(path));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка записи: " + ex.Message);
        }
    }

    // Задание 1
    static string ProcessTask1(string source)
    {
        StringBuilder result = new StringBuilder();

        for (int i = 0; i < source.Length; i++)
        {
            char c = source[i];

            if ((c >= 'а' && c <= 'я') || c == 'ё' ||
                (c >= 'a' && c <= 'z'))
            {
                c = char.ToUpper(c);
            }

            result.Append(c);
        }

        return result.ToString();
    }

    // Задание 2
    static string ProcessTask2(string source)
    {
        int firstSpace = source.IndexOf(' ');
        int lastSpace = source.LastIndexOf(' ');

        if (firstSpace == -1 || firstSpace == lastSpace)
        {
            return "В строке недостаточно пробелов.";
        }

        return source.Substring(
            firstSpace + 1,
            lastSpace - firstSpace - 1
        );
    }

    // Задание 3
    static string ProcessTask3(string source)
    {
        int count = 0;
        int i = 0;

        while (i < source.Length)
        {
            while (i < source.Length && char.IsWhiteSpace(source[i]))
            {
                i++;
            }

            if (i < source.Length)
            {
                if (char.IsUpper(source[i]))
                {
                    count++;
                }

                while (i < source.Length && !char.IsWhiteSpace(source[i]))
                {
                    i++;
                }
            }
        }

        return "Количество слов, начинающихся с заглавной буквы: " + count;
    }

    // Задание 4
    static string ProcessTask4(string source, char separator)
    {
        string[] parts = source.Split(separator);
        StringBuilder result = new StringBuilder();

        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length > 0)
            {
                if (result.Length > 0)
                {
                    result.AppendLine();
                }

                result.Append(parts[i]);
            }
        }

        if (result.Length == 0)
        {
            return "Непустые части не найдены.";
        }

        return result.ToString();
    }

    // Общий метод выполнения заданий
    static void RunTask(int taskNumber)
    {
        string source = ReadFirstLine();

        if (source == null)
        {
            return;
        }

        string result;

        switch (taskNumber)
        {
            case 1:
                result = ProcessTask1(source);
                break;

            case 2:
                result = ProcessTask2(source);
                break;

            case 3:
                result = ProcessTask3(source);
                break;

            case 4:
                Console.Write("Введите символ-разделитель: ");
                string input = Console.ReadLine() ?? "";

                if (input.Length == 0)
                {
                    Console.WriteLine("Символ не введён.");
                    return;
                }

                result = ProcessTask4(source, input[0]);
                break;

            default:
                return;
        }

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(result);

        SaveResult(result);
    }

    // Четыре метода для пунктов меню
    static void Task1() { RunTask(1); }
    static void Task2() { RunTask(2); }
    static void Task3() { RunTask(3); }
    static void Task4() { RunTask(4); }
}
