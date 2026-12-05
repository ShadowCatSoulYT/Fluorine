public static class ArrayExtensions
{
    public static void Destroy<T>(this T[] array)
    {
        if (array == null) return;
        Array.Clear(array, 0, array.Length);
    }
}
