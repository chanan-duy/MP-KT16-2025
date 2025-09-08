using System.Diagnostics;

namespace MP_KT16_2025;

public static class TestConcurrentGc
{
    private static readonly List<int> Gen0Measurements = [];
    private static readonly List<int> Gen1Measurements = [];
    private static readonly List<int> Gen2Measurements = [];

    /*
        default:
        average gen0: 191.864
        average gen1: 192.751
        average gen2: 542.265

        no concurrent gc:
        average gen0: 193.68
        average gen1: 198.588
        average gen2: 572.238
     */
    public static void Run()
    {
        for (var i = 0; i < 1000; i++)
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

        ComputeAndPrintAverage(Gen0Measurements, 0);
        ComputeAndPrintAverage(Gen1Measurements, 1);
        ComputeAndPrintAverage(Gen2Measurements, 2);
    }

    private static void RunGeneration0Measure()
    {
        Helper();
        var microseconds = CollectAndMeasure(0);
        Gen0Measurements.Add(microseconds);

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
        var microseconds = CollectAndMeasure(1);
        Gen1Measurements.Add(microseconds);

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
        var microseconds = CollectAndMeasure(2);
        Gen2Measurements.Add(microseconds);

        return;

        void Helper()
        {
            var list = ObjectsGenerator.GenerateGarbage(1_000, 86_000);
            Console.WriteLine($"Calculated gen: {GC.GetGeneration(list.First())}");
        }
    }

    private static int CollectAndMeasure(int gen)
    {
        var timer = Stopwatch.StartNew();
        GC.Collect(gen);
        GC.WaitForPendingFinalizers();
        timer.Stop();
        Console.WriteLine($"gen {gen}, elapsed: {timer.Elapsed.Microseconds}mus");
        return timer.Elapsed.Microseconds;
    }

    private static void ComputeAndPrintAverage(List<int> list, int gen)
    {
        var average = list.Average();
        Console.WriteLine($"average gen{gen}: {average}");
    }
}
