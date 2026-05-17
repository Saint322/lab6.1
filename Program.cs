using System;
using System.IO;
using System.Text;

namespace Lab20_Avramenko
{
    struct Plant
    {
        public int AgeDays;
        public double Height;
        public char Type;
        public bool IsBlooming;

        public static char[] NameChars = { 'Р', 'о', 'з', 'а' };
        public static int[] GrowthRates = { 5, 10, 15, 20 };

        public override string ToString()
        {
            return $"{AgeDays}|{Height}|{Type}|{IsBlooming}";
        }

        public static bool TryFromString(string line, out Plant plant)
        {
            plant = new Plant();
            string[] parts = line.Split('|');
            if (parts.Length != 4)
                return false;

            if (!int.TryParse(parts[0], out plant.AgeDays))
                return false;
            if (!double.TryParse(parts[1], out plant.Height))
                return false;
            if (!char.TryParse(parts[2], out plant.Type))
                return false;
            if (!bool.TryParse(parts[3], out plant.IsBlooming))
                return false;

            return true;
        }
    }

    class Program
    {
        static string TextFile1 = "АвраменкоЛаб20.txt";
        static string TextFileArray = "АвраменкоЛаб20_0.txt";
        static string TextFileStructs = "АвраменкоЛаб20_1.txt";
        static string BinaryFileStructs = "АвраменкоЛаб20_2.bin";
        static string TextFileLines = "АвраменкоЛаб20_3.txt";
        static char ArraySeparator = ':';

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int choice = -1; // Инициализируем значением по умолчанию

            do
            {
                ShowMainMenu();
                Console.Write("Выберите пункт меню: ");

                string? input = Console.ReadLine();

                // Проверка на пустой ввод
                if (string.IsNullOrWhiteSpace(input))
                {
                    ShowError("Ввод не может быть пустым. Введите число от 0 до 10.");
                    WaitForKey();
                    continue;
                }

                if (!int.TryParse(input, out choice))
                {
                    ShowError($"Ошибка ввода: '{input}' не является числом. Введите число от 0 до 10.");
                    WaitForKey();
                    continue;
                }

                if (choice < 0 || choice > 10)
                {
                    ShowError($"Число {choice} вне допустимого диапазона. Введите число от 0 до 10.");
                    WaitForKey();
                    continue;
                }

                // Выполнение выбранного пункта
                switch (choice)
                {
                    case 1:
                        Case1_SaveParagraphToFile();
                        break;
                    case 2:
                        Case2_ReadParagraphFromFile();
                        break;
                    case 3:
                        Case3_SaveArrayToFile();
                        break;
                    case 4:
                        Case4_ReadArrayFromFile();
                        break;
                    case 5:
                        Case5_AddStructToTextFile();
                        break;
                    case 6:
                        Case6_ReadAllStructsFromTextFile();
                        break;
                    case 7:
                        Case7_AddStructToBinaryFile();
                        break;
                    case 8:
                        Case8_ReadAllStructsFromBinaryFile();
                        break;
                    case 9:
                        Case9_AppendSentenceToFile();
                        break;
                    case 10:
                        Case10_ReadAllLinesFromFile();
                        break;
                    case 0:
                        Console.WriteLine("\nЗавершение программы. До свидания!");
                        break;
                }

                if (choice != 0)
                {
                    WaitForKey();
                }
            } while (choice != 0);
        }

        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("===========================================================");
            Console.WriteLine("                 ЛАБОРАТОРНАЯ РАБОТА №20");
            Console.WriteLine("===========================================================");
            Console.WriteLine("1. Сохранить абзац текста в файл (посимвольная запись)");
            Console.WriteLine("2. Считать и вывести текст из файла (посимвольное чтение)");
            Console.WriteLine("3. Сохранить массив в текстовый файл (потоковый вывод <<)");
            Console.WriteLine("4. Считать массив из текстового файла (потоковый ввод >>)");
            Console.WriteLine("5. Добавить структуру в текстовый файл (дозапись)");
            Console.WriteLine("6. Прочитать все структуры из текстового файла");
            Console.WriteLine("7. Добавить структуру в бинарный файл (дозапись)");
            Console.WriteLine("8. Прочитать все структуры из бинарного файла");
            Console.WriteLine("9. Дописать предложение в текстовый файл (новая строка)");
            Console.WriteLine("10. Построчно прочитать все предложения из файла");
            Console.WriteLine("0. Выход");
            Console.WriteLine("===========================================================");
        }

        static void ShowError(string message)
        {
            Console.WriteLine($"\n[ОШИБКА] {message}");
        }

        static void ShowSuccess(string message)
        {
            Console.WriteLine($"\n[УСПЕШНО] {message}");
        }

        static void ShowInfo(string message)
        {
            Console.WriteLine($"\n[ИНФО] {message}");
        }

        static void WaitForKey()
        {
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey(true);
        }

        static void Case1_SaveParagraphToFile()
        {
            try
            {
                Console.Write("\nВведите абзац текста (до нажатия Enter): ");
                string? paragraph = Console.ReadLine();

                if (string.IsNullOrEmpty(paragraph))
                {
                    ShowError("Текст не может быть пустым.");
                    return;
                }

                using (StreamWriter writer = new StreamWriter(TextFile1, false, Encoding.Unicode))
                {
                    foreach (char c in paragraph)
                    {
                        writer.Write(c);
                    }
                }
                ShowSuccess($"Текст сохранён в файл {TextFile1}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case2_ReadParagraphFromFile()
        {
            try
            {
                if (!File.Exists(TextFile1))
                {
                    ShowError($"Файл {TextFile1} не найден. Сначала выполните пункт 1.");
                    return;
                }

                using (StreamReader reader = new StreamReader(TextFile1, Encoding.Unicode))
                {
                    ShowInfo($"Содержимое файла {TextFile1}:");
                    Console.WriteLine(new string('-', 50));
                    int ch;
                    while ((ch = reader.Read()) != -1)
                    {
                        Console.Write((char)ch);
                    }
                    Console.WriteLine();
                    Console.WriteLine(new string('-', 50));
                }
                ShowSuccess("Чтение файла завершено.");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case3_SaveArrayToFile()
        {
            try
            {
                int size = 0;
                bool validSize = false;
                while (!validSize)
                {
                    Console.Write("\nВведите размер массива (целое число > 0): ");
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out size) && size > 0)
                        validSize = true;
                    else
                        ShowError("Размер должен быть положительным целым числом.");
                }

                float[] arr = new float[size];
                for (int i = 0; i < size; i++)
                {
                    bool validInput = false;
                    while (!validInput)
                    {
                        Console.Write($"Введите элемент [{i}] (число с плавающей точкой): ");
                        string? input = Console.ReadLine();
                        if (float.TryParse(input, System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture, out arr[i]))
                            validInput = true;
                        else
                            ShowError($"Некорректное значение. Введите число (например: 12.5).");
                    }
                }

                using (StreamWriter writer = new StreamWriter(TextFileArray, false))
                {
                    for (int i = 0; i < arr.Length; i++)
                    {
                        writer.Write(arr[i]);
                        if (i < arr.Length - 1)
                            writer.Write(ArraySeparator);
                    }
                }
                ShowSuccess($"Массив сохранён в файл {TextFileArray} с разделителем '{ArraySeparator}'");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case4_ReadArrayFromFile()
        {
            try
            {
                if (!File.Exists(TextFileArray))
                {
                    ShowError($"Файл {TextFileArray} не найден. Сначала выполните пункт 3.");
                    return;
                }

                string content = File.ReadAllText(TextFileArray);
                if (string.IsNullOrWhiteSpace(content))
                {
                    ShowError($"Файл {TextFileArray} пуст.");
                    return;
                }

                string[] parts = content.Split(ArraySeparator);
                float[] arr = new float[parts.Length];

                for (int i = 0; i < parts.Length; i++)
                {
                    if (!float.TryParse(parts[i], System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out arr[i]))
                    {
                        ShowError($"Ошибка парсинга элемента {i}: '{parts[i]}' не является числом.");
                        return;
                    }
                }

                ShowInfo($"Считанный массив из {arr.Length} элементов:");
                Console.WriteLine(new string('-', 50));
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i] + " ");
                }
                Console.WriteLine();
                Console.WriteLine(new string('-', 50));
                ShowSuccess("Чтение массива завершено.");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case5_AddStructToTextFile()
        {
            try
            {
                Plant p = InputPlantFromUser();
                using (StreamWriter writer = new StreamWriter(TextFileStructs, true))
                {
                    writer.WriteLine(p.ToString());
                }
                ShowSuccess($"Структура добавлена в файл {TextFileStructs}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case6_ReadAllStructsFromTextFile()
        {
            try
            {
                if (!File.Exists(TextFileStructs))
                {
                    ShowError($"Файл {TextFileStructs} не найден. Сначала добавьте структуры (пункт 5).");
                    return;
                }

                string[] lines = File.ReadAllLines(TextFileStructs);
                if (lines.Length == 0 || (lines.Length == 1 && string.IsNullOrWhiteSpace(lines[0])))
                {
                    ShowInfo($"Файл {TextFileStructs} пуст. Нет структур для отображения.");
                    return;
                }

                ShowInfo($"Содержимое файла {TextFileStructs} (все структуры):");
                Console.WriteLine(new string('-', 50));
                int count = 0;
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        if (Plant.TryFromString(line, out Plant p))
                        {
                            Console.WriteLine($"{++count}: {p.ToString()}");
                        }
                        else
                        {
                            ShowError($"Строка '{line}' имеет неверный формат и пропущена.");
                        }
                    }
                }
                Console.WriteLine(new string('-', 50));
                ShowSuccess($"Всего прочитано структур: {count}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case7_AddStructToBinaryFile()
        {
            try
            {
                Plant p = InputPlantFromUser();
                using (FileStream fs = new FileStream(BinaryFileStructs, FileMode.Append, FileAccess.Write))
                using (BinaryWriter writer = new BinaryWriter(fs))
                {
                    writer.Write(p.AgeDays);
                    writer.Write(p.Height);
                    writer.Write(p.Type);
                    writer.Write(p.IsBlooming);
                }
                ShowSuccess($"Структура добавлена в бинарный файл {BinaryFileStructs}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case8_ReadAllStructsFromBinaryFile()
        {
            try
            {
                if (!File.Exists(BinaryFileStructs))
                {
                    ShowError($"Файл {BinaryFileStructs} не найден. Сначала добавьте структуры (пункт 7).");
                    return;
                }

                using (FileStream fs = new FileStream(BinaryFileStructs, FileMode.Open, FileAccess.Read))
                using (BinaryReader reader = new BinaryReader(fs))
                {
                    if (fs.Length == 0)
                    {
                        ShowInfo($"Файл {BinaryFileStructs} пуст. Нет структур для отображения.");
                        return;
                    }

                    ShowInfo($"Содержимое бинарного файла {BinaryFileStructs} (разделитель ' ; '):");
                    Console.WriteLine(new string('-', 50));
                    int count = 0;
                    while (fs.Position < fs.Length)
                    {
                        try
                        {
                            Plant p;
                            p.AgeDays = reader.ReadInt32();
                            p.Height = reader.ReadDouble();
                            p.Type = reader.ReadChar();
                            p.IsBlooming = reader.ReadBoolean();
                            Console.WriteLine($"{++count}: {p.AgeDays} ; {p.Height} ; {p.Type} ; {p.IsBlooming}");
                        }
                        catch (EndOfStreamException)
                        {
                            ShowError("Неожиданный конец файла. Файл может быть повреждён.");
                            break;
                        }
                    }
                    Console.WriteLine(new string('-', 50));
                    ShowSuccess($"Всего прочитано структур: {count}");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case9_AppendSentenceToFile()
        {
            try
            {
                Console.Write("\nВведите предложение (слова с пробелами, Enter для завершения): ");
                string? sentence = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(sentence))
                {
                    ShowError("Предложение не может быть пустым.");
                    return;
                }

                using (StreamWriter writer = new StreamWriter(TextFileLines, true, Encoding.UTF8))
                {
                    writer.WriteLine(sentence);
                }
                ShowSuccess($"Предложение добавлено в файл {TextFileLines}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static void Case10_ReadAllLinesFromFile()
        {
            try
            {
                if (!File.Exists(TextFileLines))
                {
                    ShowError($"Файл {TextFileLines} не найден. Сначала добавьте предложения (пункт 9).");
                    return;
                }

                string[] lines = File.ReadAllLines(TextFileLines, Encoding.UTF8);
                if (lines.Length == 0 || (lines.Length == 1 && string.IsNullOrWhiteSpace(lines[0])))
                {
                    ShowInfo($"Файл {TextFileLines} пуст. Нет предложений для отображения.");
                    return;
                }

                ShowInfo($"Содержимое файла {TextFileLines} (построчно):");
                Console.WriteLine(new string('-', 50));
                for (int i = 0; i < lines.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(lines[i]))
                    {
                        Console.WriteLine($"{i + 1}: {lines[i]}");
                    }
                }
                Console.WriteLine(new string('-', 50));
                ShowSuccess($"Всего прочитано строк: {lines.Length}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        static Plant InputPlantFromUser()
        {
            Plant p = new Plant();
            Console.WriteLine("\n--- Ввод данных о растении ---");

            bool valid = false;
            while (!valid)
            {
                Console.Write("Возраст (дни, целое число): ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out p.AgeDays) && p.AgeDays >= 0)
                    valid = true;
                else
                    ShowError("Введите корректное неотрицательное целое число.");
            }

            valid = false;
            while (!valid)
            {
                Console.Write("Высота (м, число с плавающей точкой): ");
                string? input = Console.ReadLine();
                if (double.TryParse(input, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out p.Height) && p.Height >= 0)
                    valid = true;
                else
                    ShowError("Введите корректное положительное число (например: 1.5).");
            }

            valid = false;
            while (!valid)
            {
                Console.Write("Тип (T - дерево, F - цветок, H - трава): ");
                string? input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input) && char.TryParse(input, out p.Type))
                    valid = true;
                else
                    ShowError("Введите один символ (T, F или H).");
            }

            valid = false;
            while (!valid)
            {
                Console.Write("Цветёт? (true/false, да/нет, t/f, д/н): ");
                string? input = Console.ReadLine();
                if (input == null) continue;
                string lowerInput = input.ToLower();
                if (lowerInput == "true" || lowerInput == "t" || lowerInput == "да" || lowerInput == "д" || lowerInput == "1")
                {
                    p.IsBlooming = true;
                    valid = true;
                }
                else if (lowerInput == "false" || lowerInput == "f" || lowerInput == "нет" || lowerInput == "н" || lowerInput == "0")
                {
                    p.IsBlooming = false;
                    valid = true;
                }
                else
                {
                    ShowError("Введите true/false, да/нет, t/f или д/н.");
                }
            }

            ShowSuccess("Структура успешно создана!");
            return p;
        }
    }
}