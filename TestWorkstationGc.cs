namespace MP_KT16_2025;

public static class TestWorkstationGc
{
    public static void Run()
    {
        Console.WriteLine("before:");
        PrintOutGcInfo();

        GC.RegisterForFullGCNotification(10, 10);

        Task.Run(WaitForGcNotification);

        Parallel.Invoke(
            () => GenerateMemoryLoad(100_000),
            () => GenerateMemoryLoad(200_000),
            GenerateFileOperations,
            GenerateConsoleOutput
        );
    }

    private static void WaitForGcNotification()
    {
        while (true)
        {
            var status = GC.WaitForFullGCApproach();
            if (status == GCNotificationStatus.Succeeded)
            {
                Console.WriteLine("\nGC approaching");
                PrintOutGcInfo();
            }
            else if (status == GCNotificationStatus.Canceled)
            {
                break;
            }

            status = GC.WaitForFullGCComplete();
            if (status == GCNotificationStatus.Succeeded)
            {
                Console.WriteLine("GC completed.");
                PrintOutGcInfo();
            }
            else if (status == GCNotificationStatus.Canceled)
            {
                break;
            }
        }
    }

    private static void GenerateMemoryLoad(int objectCount)
    {
        const int loopCount = 40;

        for (var loop = 0; loop < loopCount; loop++)
        {
            var list = new List<byte[]>();
            for (var i = 0; i < objectCount; i++)
            {
                list.Add(new byte[1_000]);
            }
        }
    }

    private static void GenerateFileOperations()
    {
        const int sleepTimeMs = 50;
        const int loopCount = 100;

        for (var loop = 0; loop < loopCount; loop++)
        {
            var tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, "GC test data");
            var data = File.ReadAllText(tempFile);
            File.Delete(tempFile);
            Thread.Sleep(sleepTimeMs);
        }
    }

    private static void GenerateConsoleOutput()
    {
        const int sleepTimeMs = 30;
        const int loopCount = 100;

        for (var loop = 0; loop < loopCount; loop++)
        {
            Console.Write($"{loop}");
            Thread.Sleep(sleepTimeMs);
        }
    }

    private static void PrintOutGcInfo()
    {
        var info = GC.GetGCMemoryInfo();
        Console.WriteLine($"  generation: {info.Generation}");
        Console.WriteLine($"  total memory: {BytesToMb(GC.GetTotalMemory(false))}");
        Console.WriteLine($"  total allocated bytes(process): {BytesToMb(GC.GetTotalAllocatedBytes(true))}");
        Console.WriteLine($"  heap size: {BytesToMb(info.HeapSizeBytes)}");
        Console.WriteLine($"  fragmented: {BytesToMb(info.FragmentedBytes)}");
        Console.WriteLine($"  pause time: {info.PauseTimePercentage}%");
    }

    private static string BytesToMb(long bytes)
    {
        return $"{bytes / 1024 / 1024} MB";
    }
}
