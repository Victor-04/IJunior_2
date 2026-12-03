
using System.ComponentModel.Design;
using System.Drawing;

namespace main_1
{
    public class Task55 : ITask
    {
        // Есть два массива строк.
        // Надо их объединить в одну коллекцию,
        // исключив повторения, не используя Linq.
        // Пример: { "1", "2", "1"} + {"3", "2"} => {"1", "2", "3"}

        // будем использовать SortedSet<T> (множество)

        public void Run()
        {
            var array1 = new[] { "1", "2", "1" };
            var array2 = new[] { "3", "2" };

            var result = new SortedSet<string>(array1);
            string resultLine = "";

            result.UnionWith(array2);

            foreach (var item in result)
            {
                resultLine += $"{item} ";
            }

            Console.Clear();
            Console.WriteLine(resultLine);
        }
    }
}