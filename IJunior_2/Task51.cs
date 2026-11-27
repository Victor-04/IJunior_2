using System.ComponentModel.Design;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace main_1
{
    public class Task51 : ITask
    {

        const string ComandAdd = "add";
        const string ComandRemove = "remove";
        const string ComandDecode = "decode";
        const string ComandShow = "show";
        const string ComandExit = "exit";
        public void Run()
        {
            // Создать программу, которая принимает от пользователя слово и выводит его значение.
            // Если такого слова нет, то следует вывести соответствующее сообщение.
        
            Dictionary<string, string> dictionary = new Dictionary<string, string>()
            {
                { "яблоко", "Фрукт, обычно красного, зеленого или желтого цвета." },
                { "книга", "Комплект переплетенных вместе письменных или печатных страниц." },
                { "компьютер", "Электронное устройство для хранения и обработки данных." },
                { "машина", "Транспортное средство с двигателем, предназначенное для перевозки людей или грузов." },
                { "дом", "Здание, предназначенное для проживания людей." }
            };

            bool exit = false;
            string command = "";

            while (exit == false)
            {
                Console.Clear();
                ShowMenu();
                Console.WriteLine("Enter command: ");

                command = (Console.ReadLine() ?? string.Empty).ToLower().Trim();

                Console.WriteLine("\n");

                switch (command)
                {
                    case ComandAdd:
                        AddWord(ref dictionary);
                        break;
                    case ComandRemove:
                        RemoveWord(ref dictionary);
                        break;
                    case ComandDecode:
                        DecodeWord(dictionary);
                        break;
                    case ComandShow:
                        ShowDictionary(dictionary);
                        break;
                    case ComandExit:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid command.");
                        ClearConsole();
                        break;
                }
            }
        }

        private void AddWord(ref Dictionary<string, string> dictionary)
        {
            Console.WriteLine("Введит новое слово:");
            string newWord = Console.ReadLine() ?? string.Empty;
            
            if (dictionary.ContainsKey(newWord))
            {
                Console.WriteLine("Слово уже существует в словаре.");
                ClearConsole();
                return;
            }
            
            Console.WriteLine("Введит определение:");
            string definition = Console.ReadLine() ?? string.Empty;

            dictionary.Add(newWord, definition);
            Console.WriteLine($"Word '{newWord}' added successfully.");
            ClearConsole();
        }

        private void RemoveWord(ref Dictionary<string, string> dictionary)
        {
            Console.WriteLine("Введите слово для удаления:");
            string wordToRemove = Console.ReadLine() ?? string.Empty;
            if (dictionary.Remove(wordToRemove))
            {
                Console.WriteLine($"Слово '{wordToRemove}' удалено из словаря.");
            }
            else
            {
                Console.WriteLine($"Слово '{wordToRemove}' не найдено в словаре.");
            }

            ClearConsole();
        }

        private void DecodeWord(Dictionary<string, string> dictionary)
        {
            Console.WriteLine("Введите слово для получения определения:");
            string wordToDecode = Console.ReadLine() ?? string.Empty;
            if (dictionary.TryGetValue(wordToDecode, out string definition))
            {
                Console.WriteLine($"Определение слова '{wordToDecode}': {definition}");
            }
            else
            {
                Console.WriteLine($"Слово '{wordToDecode}' не найдено в словаре.");
            }

            ClearConsole();
        }

        private void ShowDictionary(Dictionary<string, string> dictionary)
        {
            Console.WriteLine("Словарь:");
            foreach (var entry in dictionary)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value}");
            }

            ClearConsole();
        }

        private void ShowMenu()
        {
            Console.WriteLine("Available commands:");
            Console.WriteLine($"{ComandAdd} - Add a new word");
            Console.WriteLine($"{ComandRemove} - Remove a word");
            Console.WriteLine($"{ComandDecode} - Decode a word");
            Console.WriteLine($"{ComandShow} - Show the dictionary");
            Console.WriteLine($"{ComandExit} - Exit the program");
        }

        private void ClearConsole()
        {
            Console.WriteLine("Press 'Enter' to continue...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}   