//*************************************************************
//* Практичсекая работа № 15                                  *
//* Выполнила: Трухина Е.Д., группа 2ИСП                      *
//* Задание: выполнение операций с объектами файловой системы *
//*************************************************************
using System;
using System.IO;

namespace Files
{
    internal class Program
    {
        static void HandleError(Exception ex) //отлавливание и обработки ошибок
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{ex.Message}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static bool WriteToFile(string filepath, double[] array) //записывание в файл
        {
            bool writeOk = false; //флаг успешного выполнения
            try
            {
                FileStream F1 = new FileStream(filepath, FileMode.Create);
                StreamWriter writer = new StreamWriter(F1);
                for (int i = 0; i < array.Length; i++)
                    writer.Write(array[i] + " ");
                writer.Close();
                writeOk = true;
            }
            catch (IOException ioEx)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{ioEx.Message}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{ex.Message}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            return writeOk;
        }

        static double[] ReadFromFile(string filepath, int count) //чтение файла
        {
            double[] array = null;
            try
            {
                Array.Resize(ref array, count);
                FileStream F2 = new FileStream(filepath, FileMode.Open);
                StreamReader reader = new StreamReader(F2);
                string tempStr = reader.ReadToEnd();
                reader.Close();
                string[] text = tempStr.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < text.Length && i < count; i++)
                    array[i] = double.Parse(text[i]);
            }
            catch (IOException ioEx)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{ioEx.Message}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch (FormatException fEx)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{fEx.Message}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{ex.Message}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            return array;
        }

        static bool IsMultipleOf5(double number) //кратность 5  
        {
            double epsilon = 0.001;
            double remainder = Math.Abs(number % 5);
            return remainder < epsilon || Math.Abs(remainder - 5) < epsilon;
        }

        static bool IsValidFilePath(string path)
        {
            try
            {
                string fileName = Path.GetFileName(path);
                if (string.IsNullOrEmpty(fileName)) return false;
                if (string.IsNullOrEmpty(Path.GetExtension(path))) return false;
                return true;
            }
            catch 
            { 
                return false; 
            }
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Title = "Практическая работа № 15";
            Console.Clear();

            bool continueWork = true;

            while (continueWork)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nЗдравствуйте!\n");

                string filepath = "";
                bool pathValid = false;
                while (!pathValid)
                {
                    Console.Write("Укажите путь сохранения файла (например: D:\\Documents\\file.txt): ");
                    filepath = Console.ReadLine();
                    if (string.IsNullOrEmpty(filepath))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Путь не может быть пустым!");
                        Console.ForegroundColor = ConsoleColor.White;
                        continue;
                    }
                    if (!IsValidFilePath(filepath))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Неверный формат пути! Укажите полный путь с именем файла и расширением.");
                        Console.ForegroundColor = ConsoleColor.White;
                        continue;
                    }
                    pathValid = true;
                }

                int n = 0;
                bool inputOk = false;
                while (!inputOk)
                {
                    Console.Write("Введите количество чисел n: ");
                    try
                    {
                        n = int.Parse(Console.ReadLine());
                        if (n <= 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Количество должно быть больше 0!");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        else inputOk = true;
                    }
                    catch (FormatException)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Неверный формат! Введите целое число.");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    catch (Exception ex) { HandleError(ex); }
                }

                double[] numbers = new double[n];
                Random random = new Random();

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"\nГенерация {n} случайных чисел в диапазоне [-10.5, 10.5]...");

                for (int i = 0; i < n; i++)
                {
                    if (i % 2 == 0)
                    {
                        int[] multiples = { -10, -5, 0, 5, 10 };
                        numbers[i] = multiples[random.Next(multiples.Length)];
                    }
                    else
                    {
                        numbers[i] = Math.Round(random.NextDouble() * 21 - 10.5, 2);
                    }
                }

                Console.WriteLine("\nСгенерированные числа:");
                Console.ForegroundColor = ConsoleColor.Cyan;
                for (int i = 0; i < n; i++)
                    Console.Write($"\n{numbers[i]} ");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine($"\nЗапись в файл: {filepath}");
                bool writeOk = WriteToFile(filepath, numbers);

                if (!writeOk)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Запись не удалась. Попробовать снова? (да/нет)");
                    string answer = Console.ReadLine();
                    if (answer.ToLower() != "да") continueWork = false;
                    continue;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Запись успешна!");
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine($"\nЧтение из файла: {filepath}");
                double[] array = ReadFromFile(filepath, n);

                if (array != null)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("\nСодержимое файла:");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    for (int i = 0; i < array.Length; i++)
                        Console.Write($"\n{array[i]} ");
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;

                    double product = 0;
                    int count = 0;

                    Console.WriteLine("\nЭлементы, кратные 5, с нечетными номерами:");

                    for (int i = 0; i < array.Length; i += 2)
                    {
                        if (IsMultipleOf5(array[i]))
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine($"  Номер {i + 1}: {array[i]}");
                            Console.ForegroundColor = ConsoleColor.White;

                            if (count == 0)
                                product = array[i];
                            else
                                product *= array[i];
                            count++;
                        }
                    }

                    Console.WriteLine($"\nПроизведение элементов, кратных 5, с нечетными номерами: {product}");

                    if (count == 0)
                        Console.WriteLine("(Числа, кратные 5, на нечётных позициях не найдены, поэтому произведение = 0)");
                }

                bool answerA = false;
                while (!answerA)
                {
                    Console.Write("\nПродолжить выполнение программы? (да/нет): ");
                    string answer = Console.ReadLine();

                    if (answer == null) answer = "";

                    if (answer.ToLower() == "да")
                    {
                        answerA = true;
                    }
                    else if (answer.ToLower() == "нет")
                    {
                        answerA = true;
                        continueWork = false;
                        File.Delete(filepath);
                        Console.WriteLine("Выход из программы. До свидания!");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ошибка: введите \"да\" или \"нет\".");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    Console.Clear();
                }
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Программа завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}