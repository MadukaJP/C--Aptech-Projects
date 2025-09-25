
class OddNumberIterator
{
    public static IEnumerable<int> GetOddNumbers(int limit)
    {
        for (int i = 1; i <= limit; i += 2)
            yield return i;
    }

    public static void Run()
    {
        foreach (int num in GetOddNumbers(10))
            Console.WriteLine(num);
    }
}
