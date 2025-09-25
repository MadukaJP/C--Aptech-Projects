
    class NumberFilter
    {
        public static void Run()
        {
            List<int> numbers = new List<int> { 5, 10, 15, 20, 25 };
            var result = numbers.Where(n => n > 10);
            foreach (var num in result)
                Console.WriteLine(num);
        }
    }
