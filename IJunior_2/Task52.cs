using System.ComponentModel.Design;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace main_1
{
    public class Task52 : ITask
    {
        readonly Random random = new Random();

        private const int MinBorderQueueCount = 5;
        private const int MaxBorderQueueCount = 10;

        private const int MinBorderValue = 1;
        private const int BorderValueMax = 100;

        private int DayProgress = 1;
        private int TotalClientsServed = 0;
        private int TotalMoney = 0;


        public void Run()
        {
            // У вас есть множество целых чисел. Каждое целое число - это сумма покупки.
            // Вам нужно обслуживать клиентов до тех пор, пока очередь не станет пуста.
            // После каждого обслуженного клиента деньги нужно добавлять на наш счёт и выводить его в консоль.
            // После обслуживания каждого клиента программа ожидает нажатия любой клавиши,
            // после чего затирает консоль и по новой выводит всю информацию, только уже со следующим клиентом

            Console.Clear();
            CheckPressKey("Press Enter to start game", ConsoleKey.Enter);
            bool exit = false;

            while (exit == true)
            {
                StartDay();

                ShowEndDayMenu();
                Console.WriteLine("Enter command: ");
                exit = CheckPressKey("Press `Enter` to start the next day or `Escape` to exit.", ConsoleKey.Escape, ConsoleKey.Enter);
                if (exit == false)
                {
                    DayProgress++;
                }
            }

            Console.Clear();
            PrintHeaderInfo();
            ClearConsole();
        }

        private void StartDay()
        {
            Queue<int> queue = new Queue<int>();
            FillQueue(ref queue);

            ShowLoadingAnimation();

            while (queue.Count > 0)
            {
                PrintHeaderInfo();
                Console.WriteLine($"Clients in queue: {queue.Count}\n");

                CheckPressKey("\nPress `Spacebar` key to serve the client...", ConsoleKey.Spacebar);

                Console.Clear();
                PrintHeaderInfo();
                Console.WriteLine($"Clients in queue: {queue.Count}\n");
                int purchaseAmount = queue.Dequeue();
                Console.WriteLine($"\nClient served. Purchase amount: +{purchaseAmount}");
                Thread.Sleep(1000);
                Console.Clear();

                TotalMoney += purchaseAmount;
                TotalClientsServed++;

                PrintHeaderInfo();
            }
        }

        private void CheckPressKey(string message, ConsoleKey targetKey)
        {
            Console.WriteLine(message);
            var key = Console.ReadKey();
            if (key.Key != targetKey)
            {
                CheckPressKey("Invalid key pressed. Please try again.", targetKey);
            }
        }

        private bool CheckPressKey(string message, ConsoleKey targetKey, ConsoleKey otherKey)
        {
            Console.WriteLine(message);
            var key = Console.ReadKey();
            if ((key.Key == targetKey || key.Key == otherKey) == false)
            {
                CheckPressKey("Invalid key pressed. Please try again.", targetKey, otherKey);
            }

            if (key.Key == targetKey)
            {
                return true;
            }
                        
            return false;
        }

        private void FillQueue(ref Queue<int> queue)
        {
            int count = random.Next(MinBorderQueueCount, MaxBorderQueueCount + 1);

            for (int i = 0; i < count; i++)
            {
                queue.Enqueue(random.Next(MinBorderValue, BorderValueMax + 1));
            }
        }

        private void ShowLoadingAnimation()
        {
            PrintHeaderInfo();
            Console.WriteLine($"\nDay {DayProgress} is starting...");
            for (int i = 0; i < 5; i++)
            {
                Console.Write(".");
                Thread.Sleep(500);
            }
            Console.Clear();
        }

        private void PrintHeaderInfo()
        {
            Console.Clear();
            Console.WriteLine($"Day: {DayProgress}\n\nTotalClientsServed: {TotalClientsServed}  /  Total money: {TotalMoney}\n");
            Console.WriteLine("-------------------------------------------------");
        }
        private void ShowEndDayMenu()
        {
            Console.WriteLine("\n\nAvailable commands:");
            Console.WriteLine("`Enter` - Start Next Day");
            Console.WriteLine("`Escape` - Exit");          
        }
        private void ClearConsole()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}   