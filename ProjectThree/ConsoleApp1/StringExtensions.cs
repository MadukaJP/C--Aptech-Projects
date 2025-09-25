
static class StringExtensions
{
    public static int WordCount(this string sentence)
    {
        return string.IsNullOrWhiteSpace(sentence) ? 0 : sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }
}

class StringExtensionDemo
{
    public static void Run()
    {
        string sentence = "This is C#";
        Console.WriteLine($"{sentence}.WordCount() → {sentence.WordCount()}");
    }
}
