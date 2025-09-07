namespace MP_KT16_2025;

public static class Logic
{
    public static void Run()
    {
        TestConcurrentGc.Run();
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
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        Logic.Run();
    }
}
