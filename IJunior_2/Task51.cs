using System.ComponentModel.Design;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace main_1
{
    public class Task51 : ITask
    {

        const string Comand1 = "add";
        const string Comand2 = "remove";
        const string Comand3 = "decode";
        const string Comand4 = "show";
        const string Comand5 = "exit";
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

            while (!exit)
            {
                Console.Clear();
                ShowMenu();
                Console.WriteLine("Enter command: ");

                command = (Console.ReadLine() ?? string.Empty).ToLower().Trim();

                Console.WriteLine("\n");

                switch (command)
                {
                    case Comand1:
                        AddWord(ref dictionary);
                        break;
                    case Comand2:
                        RemoveWord(ref dictionary);
                        break;
                    case Comand3:
                        DecodeWord(dictionary);
                        break;
                    case Comand4:
                        ShowDictionary(dictionary);
                        break;
                    case Comand5:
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
            Console.WriteLine($"{Comand1} - Add a new word");
            Console.WriteLine($"{Comand2} - Remove a word");
            Console.WriteLine($"{Comand3} - Decode a word");
            Console.WriteLine($"{Comand4} - Show the dictionary");
            Console.WriteLine($"{Comand5} - Exit the program");
        }

        private void ClearConsole()
        {
            Console.WriteLine("Press 'Enter' to continue...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}   