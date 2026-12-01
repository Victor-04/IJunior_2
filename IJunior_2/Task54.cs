
using System.ComponentModel.Design;
using System.Drawing;

namespace main_1
{
    public class Task54 : ITask
    {
        private const string CommandAdd = "1";
        private const string CommandPrint = "2";
        private const string CommandRemove = "3";
        private const string CommandFind = "4";
        private const string CommandExit = "0";

        // У нас может быть множество должностей, без повторений.
        // На одной должности может быть несколько сотрудников(их полное имя).
        // Вам надо реализовать:
        // 1. Добавление сотрудника(при отсутствии должности, она добавляется)
        // 2. Удаление сотрудника. (при отсутствии у должности каких либо сотрудников, должность также удаляется)
        // 3. Показ полной информации(показ всех должностей и сотрудников по этой должности)

        public void Run()
        {
            var fileSystem = new Dictionary<string, List<string>>();
            bool isRunning = true;

            AddStartRecords(ref fileSystem);

            while (isRunning)
            {
                PrintMenu();
                Console.Write("Введите код команды: ");
                string command = (Console.ReadLine() ?? "").Trim();

                switch (command)
                {
                    case CommandAdd:
                        AddDossier(ref fileSystem);
                        break;
                    case CommandPrint:
                        PrintAllDossiers(fileSystem);
                        break;
                    case CommandRemove:
                        RemoveDossier(ref fileSystem);
                        break;
                    case CommandFind:
                        FindByLastName(fileSystem);
                        break;
                    case CommandExit:
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Команда не найдена");
                        break;
                }

                PressAnyKey();
            }

        }

        private void PressAnyKey()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void PrintMenu()
        {
            Console.Clear();
            Console.WriteLine("/Главная\n");
            Console.WriteLine("-== Кадровый учет ==-");
            Console.WriteLine($"  {CommandAdd}: Добавить досье");
            Console.WriteLine($"  {CommandPrint}: Вывести все досье");
            Console.WriteLine($"  {CommandRemove}: Удалить досье");
            Console.WriteLine($"  {CommandFind}: Поиск по имени/должности");
            Console.WriteLine($"  {CommandExit}: Exit");
            Console.WriteLine();
        }

        private void AddStartRecords(ref Dictionary<string, List<string>> map)
        {
            string[] names =
            {
                "Иванов Иван Иванович",
                "Петров Пётр Петрович",
                "Сидорова Анна Ивановна",
            };

            string[] positions =
            {
                "Разработчик",
                "Тестировщик",
                "Менеджер",
            };

            for (int i = 0; i < positions.Length; i++)
            {
                map[positions[i]] = [names[i]];
            }
        }

        private void AddDossier(ref Dictionary<string, List<string>> map)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("/Главная/Добавить\n");
                Console.WriteLine("-== Список команд ==-");
                Console.WriteLine($"{CommandAdd}: - Добавить новую позицию");
                Console.WriteLine($"{CommandPrint}: - Вывести сущесвующие позиции");
                Console.WriteLine($"{CommandExit}: - Назад");

                Console.Write("Введите код команды: ");
                string command = (Console.ReadLine() ?? "").Trim();

                switch (command)
                {
                    case CommandAdd:
                        AddRecords(map);
                        break;

                    case CommandPrint:
                        PrintAllDossiers(map, true);
                        break;

                    case CommandExit:
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Команда не найдена");
                        break;
                }

                if (isRunning)
                    PressAnyKey();

            }

        }

        private void PrintAllDossiers(Dictionary<string, List<string>> map)
        {
            int i = 1;

            Console.WriteLine("\n- - - - - - - - - - - - - - - - - - - - - - -");

            foreach (var (key, values) in map)
            {
                foreach (string value in values)
                {
                    Console.WriteLine($"{i} - {key} - {value}");
                    i++;
                }
                
            }

            Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - -\n");
        }

        private void PrintAllDossiers(Dictionary<string, List<string>> map, bool onlyKey)
        {
            if (!onlyKey)
            {
                PrintAllDossiers(map);
                return;
            }

            int i = 1;

            Console.WriteLine("\n- - - - - - - - - - - - - - - - - - - - - - -");

            foreach (var (key, values) in map)
            {
                Console.WriteLine($"{i} - {key}");
                i++;
            }

            Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - -\n");
        }

        private bool InputDataErrorMessage(string data)
        {
            if (data == "")
            {
                Console.WriteLine("Ошибка ввода данных");
                return true;
            }

            return false;
        }

        private void AddRecords(Dictionary<string, List<string>> map)
        {
            Console.Write("Введите ФИО: ");
            string fullName = (Console.ReadLine() ?? "").Trim();

            if (InputDataErrorMessage(fullName))
                return;

            Console.Write("Введите должность: ");
            string position = (Console.ReadLine() ?? "").Trim();

            if (InputDataErrorMessage(position))
                return;

            if (!map.TryGetValue(position, out var names))
            {
                names = new List<string>();
                map[position] = names;
            }
            names.Add(fullName);

            Console.WriteLine("База успешно обновлена!");
        }


        private void RemoveDossier(ref Dictionary<string, List<string>> map)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("/Главная/Удалить\n");
                Console.WriteLine("-== Список команд ==-");
                Console.WriteLine($"{CommandAdd}: - Удалить позицию");
                Console.WriteLine($"{CommandPrint}: - Вывести существующие позиции");
                Console.WriteLine($"{CommandExit}: - Назад");

                Console.Write("Введите код команды: ");
                string command = (Console.ReadLine() ?? "").Trim();

                switch (command)
                {
                    case CommandAdd:
                        RemoveRecord(map);
                        break;

                    case CommandPrint:
                        PrintAllDossiers(map);
                        break;

                    case CommandExit:
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Команда не найдена");
                        break;
                }

                if (isRunning)
                    PressAnyKey();
            }
        }

        private void RemoveRecord(Dictionary<string, List<string>> map)
        {
            if (map.Count == 0)
            {
                Console.WriteLine("База пуста.");
                return;
            }

            var positions = new List<string>(map.Keys);   
            var names = new List<string>();            

            Console.WriteLine("\n- - - - - - - - - - - - - - - - - - - - - - -");
            int i = 1;
            foreach (var position in positions)
            {
                foreach (string name in map[position])
                {
                    Console.WriteLine($"{i} - {position} - {name}");
                    names.Add(name);
                    i++;
                }
            }
            Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - -\n");

            Console.Write("Введите номер для удаления: ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (!int.TryParse(input, out int number) || number < 1 || number > names.Count)
            {
                Console.WriteLine("Неверный номер.");
                return;
            }

            int index = number - 1;
            string targetPosition = "";
            string targetName = ""; 
            int counter = 0;
            bool found = false;

            foreach (var position in positions)
            {
                foreach (string name in map[position])
                {
                    if (counter == index)
                    {
                        targetPosition = position;
                        targetName = name;
                        found = true;
                        break;
                    }
                    counter++;
                }
                if (found)
                    break;
            }

            Console.Write($"Вы уверены, что хотите удалить \"{targetName}\" ({targetPosition})? y/n: ");
            string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

            if (confirm != "y" && confirm != "yes" && confirm != "д" && confirm != "да")
            {
                Console.WriteLine("Удаление отменено.");
                return;
            }

            map[targetPosition].Remove(targetName);

            if (map[targetPosition].Count == 0)
                map.Remove(targetPosition);

            Console.WriteLine("Позиция удалена.");
        }

        private void FindByLastName(Dictionary<string, List<string>> map)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("/Главная/Поиск\n");
                Console.WriteLine("-== Список команд ==-");
                Console.WriteLine($"{CommandAdd}: - Поиск по ФИО");
                Console.WriteLine($"{CommandPrint}: - Поиск по должности");
                Console.WriteLine($"{CommandExit}: - Назад");

                Console.Write("Введите код команды: ");
                string command = (Console.ReadLine() ?? "").Trim();

                switch (command)
                {
                    case CommandAdd:
                        FindByFullName(map);
                        break;

                    case CommandPrint:
                        FindByPosition(map);
                        break;

                    case CommandExit:
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Команда не найдена");
                        break;
                }
                if (isRunning)
                    PressAnyKey();
            }
        }

        private void FindByPosition(Dictionary<string, List<string>> map)
        {
            Console.Write("Поиск по названию должности: ");
            string query = (Console.ReadLine() ?? "").Trim();

            if (InputDataErrorMessage(query))
                return;

            bool found = false;

            Console.WriteLine("\n- - - - - - - - - - - - - - - - - - - - - - -");
            foreach (var (position, names) in map)
            {
                if (position.Contains(query, StringComparison.CurrentCultureIgnoreCase))
                {
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{position} - {name}");
                        found = true;
                    }
                }
            }
            Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - -\n");

            if (!found)
                Console.WriteLine("Ничего не найдено.");
        }

        private void FindByFullName(Dictionary<string, List<string>> map)
        {
            Console.Write("Поиск по ФИО: ");
            string query = (Console.ReadLine() ?? "").Trim();

            if (InputDataErrorMessage(query))
                return;

            bool found = false;

            Console.WriteLine("\n- - - - - - - - - - - - - - - - - - - - - - -");
            foreach (var (position, names) in map)
            {
                foreach (string name in names)
                {
                    if (name.Contains(query, StringComparison.CurrentCultureIgnoreCase))
                    {
                        Console.WriteLine($"{position} - {name}");
                        found = true;
                    }
                }
            }
            Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - -\n");

            if (!found)
                Console.WriteLine("Ничего не найдено.");
        }

    }
}   