namespace MP_KT16_2025;

public static class ObjectsGenerator
{
    public static List<byte[]> GenerateGarbage(int count, int size)
    {
        var list = new List<byte[]>();

        for (var i = 0; i < count; i++)
        {
            list.Add(new byte[size]);
        }

        return list;
    }
}
