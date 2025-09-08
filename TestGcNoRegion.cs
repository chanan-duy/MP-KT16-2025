namespace MP_KT16_2025;

public static class TestGcNoRegion
{
    public static void Run()
    {
        const int noGcRegionSizeBytes = 105 * 1024 * 1024;
        const int objectSize = 10 * 1024 * 1024;
        const int loopCount = 10;

        try
        {
            Console.WriteLine("trying NoGCRegion");

            if (GC.TryStartNoGCRegion(noGcRegionSizeBytes))
            {
                Console.WriteLine("NoGCRegion active");

                var list = new List<byte[]>();

                for (var i = 0; i < loopCount; i++)
                {
                    list.Add(new byte[objectSize]);
                }

                Console.WriteLine("done");
            }
        }
        finally
        {
            GC.EndNoGCRegion();
            Console.WriteLine("NoGCRegion end");
            // no method GC.IsBackgroundGCInProgress , so no output of that
        }
    }
}
