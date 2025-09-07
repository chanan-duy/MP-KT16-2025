using System.Diagnostics;

namespace MP_KT16_2025;

public static class Logic
{
    private static void RunGeneration0Measure()
    {
        Helper();
        CollectAndMeasure(0);

        return;

        void Helper()
        {
            var list = ObjectsGenerator.GenerateGarbage(5_000, 100);
            Console.WriteLine($"Calculated gen: {GC.GetGeneration(list.First())}");
        }
    }

    private static void RunGeneration1Measure()
    {
        Helper();
        CollectAndMeasure(1);

        return;

        void Helper()
        {
            var list = ObjectsGenerator.GenerateGarbage(5_000, 100);
            GC.Collect(0);
            GC.WaitForPendingFinalizers();
            Console.WriteLine($"Calculated gen: {GC.GetGeneration(list.First())}");
        }
    }

    private static void RunGeneration2Measure()
    {
        Helper();
        CollectAndMeasure(2);

        return;

        void Helper()
        {
            var list = ObjectsGenerator.GenerateGarbage(1_000, 86_000);
            Console.WriteLine($"Calculated gen: {GC.GetGeneration(list.First())}");
        }
    }

    private static void CollectAndMeasure(int gen)
    {
        var timer = Stopwatch.StartNew();
        GC.Collect(gen);
        GC.WaitForPendingFinalizers();
        timer.Stop();
        Console.WriteLine($"gen {gen}, elapsed: {timer.Elapsed.Microseconds}mus");
    }

    public static void Run()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        RunGeneration0Measure();

        GC.Collect();
        GC.WaitForPendingFinalizers();
        RunGeneration1Measure();

        GC.Collect();
        GC.WaitForPendingFinalizers();
        RunGeneration2Measure();

        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        Logic.Run();
    }
}
