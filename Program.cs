namespace MP_KT16_2025;

public static class Logic
{
    private static void PrintNewLine()
    {
        Console.Write(Environment.NewLine);
    }

    private static bool MainLoop()
    {
        Console.WriteLine("\nЧто тестируем?\n1. Concurrent GC.\n2. Workstation GC\n3. Test GC no region\nquit - quit");

        PrintNewLine();

        var input = Console.ReadLine();
        switch (input)
        {
            case "1":
                TestConcurrentGc.Run();
                break;
            case "2":
                TestWorkstationGc.Run();
                break;
            case "3":
                TestGcNoRegion.Run();
                break;
            case "quit":
                return false;
        }

        return true;
    }

    public static void Run()
    {
        while (MainLoop())
        {
        }
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        Logic.Run();
    }
}
