
using System.Drawing;

namespace main_1
{
    public class Task53 : ITask
    {
        const string SumCommand = "sum";
        const string EndCommand = "end";

        // List 
        // Проверка на ввод числа обязательна.
        // Пользователь вводит числа, и программа их запоминает. 
        // Как только пользователь введёт команду sum, программа
        // выведет сумму всех введенных чисел.
        // Выход из программы должен происходить только в том случае,
        // если пользователь введет команду exit.

        public void Run()
        {
            List<int> inputNumbers = new List<int>();
            bool isActive = true;
            string command = "";

            while (isActive) 
            {
                ShowMenu();
                ShowListValues(inputNumbers);

                command = ComandInput();
                switch (command)
                {
                    case SumCommand:
                        ShowSumList(inputNumbers);
                        break;

                    case EndCommand:
                        isActive = false;
                        break;

                    default:
                        AddToList(ref inputNumbers, command);
                        break;
                }
            }
        }

        private void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine($"Enter '{SumCommand}' to calculate the sum");
            Console.WriteLine($"Enter '{EndCommand}' to exit the program");
            Console.WriteLine("< ----------------------------------- >\n");
        }

        private void ShowListValues(List<int> list) 
        {
            string listValues = "[";

            foreach (var item in list)
            {
                listValues += $" {item}";
            }

            listValues += " ]";

            Console.WriteLine(listValues); 
        }

        private string ComandInput() 
        { 
            Console.Write("Введите значение: ");
            string inputComand = Console.ReadLine() ?? "";

            if (inputComand == SumCommand || inputComand == EndCommand || int.TryParse(inputComand, out _))
                return inputComand;
            else
            {
                Console.WriteLine("Unknown command or number. Please retry");
                return ComandInput();
            }
        }

        private void AddToList(ref List<int> list, string valueStr)
        {
            if (int.TryParse(valueStr, out int valueInt) == true)
            {
                list.Add(valueInt);
            }
            else
            {
                list.Add((0));
            }
        }

        private void ShowSumList(List<int> list)
        {
            Console.WriteLine($"Сумма введенных числе составляет: {list.Sum()}\n");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}   