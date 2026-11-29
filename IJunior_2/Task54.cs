
using System.Drawing;

namespace main_1
{
    public class Task54 : ITask
    {
        private const string CommandAdd = "1";
        private const string CommandPrint = "2";
        private const string CommandRemove = "3";
        private const string CommandFindName = "4";
        private const string CommandFindPosition = "5";
        private const string CommandExit = "0";

        // У нас может быть множество должностей, без повторений.
        // На одной должности может быть несколько сотрудников(их полное имя).
        // Вам надо реализовать:
        // 1. Добавление сотрудника(при отсутствии должности, она добавляется)
        // 2. Удаление сотрудника. (при отсутствии у должности каких либо сотрудников, должность также удаляется)
        // 3. Показ полной информации(показ всех должностей и сотрудников по этой должности)

        public void Run()
        {
            
        }

        private void PrintMenu()
        {
            Console.WriteLine("-== Кадровый учет ==-");
            Console.WriteLine($"  {CommandAdd}: Добавить досье");
            Console.WriteLine($"  {CommandPrint}: Вывести все досье");
            Console.WriteLine($"  {CommandRemove}: Удалить досье");
            Console.WriteLine($"  {CommandFindName}: Поиск по имени");
            Console.WriteLine($"  {CommandFindPosition}: Поиск по имени");
            Console.WriteLine($"  {CommandExit}: Exit");
            Console.WriteLine();
        }

    }
}   