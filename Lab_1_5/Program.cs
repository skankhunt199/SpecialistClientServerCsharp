using System.Diagnostics;

namespace Lab_1_5
{    
    internal class Program
    {
        static void Main(string[] args)
        {
            int treeLevel = 25; // 2^(n+1)-1

            Console.WriteLine($"Начинаем создание дерева глубиной {treeLevel}...");

            var builder = new TreeNodeBuilder();
            TreeNode root = builder.BuildRandomTree(treeLevel);

            Console.WriteLine($"Дерево создано. Суммарный вес: {builder.TotalWeight}");

            ThreadPool.SetMinThreads(32, 32);
            ThreadPool.SetMaxThreads(64, 64);

            // Оптимизационный прогон
            Task.WaitAll(
                root.WeightTreeMulti(),
                root.WeightTreeMulti(),
                root.WeightTreeMulti()
            );

            // Тестовый прогон
            Stopwatch t2 = new Stopwatch();
            t2.Start();

            long r2 = root.WeightTreeMulti().Result;

            t2.Stop();

            Console.WriteLine($"Многопоточный вес: {r2}. Время: {t2.ElapsedMilliseconds} мс");

            // Оптимизационный прогон
            root.WeightTree();
            root.WeightTree();
            root.WeightTree();

            // Тестовый прогон
            Stopwatch t1 = new();
            t1.Start();

            long r1 = root.WeightTree();

            t1.Stop();

            Console.WriteLine($"Однопоточный вес: {r1}. Время: {t1.ElapsedMilliseconds} мс");

        }
    }
}
