// File: GenericBox.cs
using System;


class Box<T>
{
    private T? item;

    public void Add(T item) => this.item = item;
    public T Get()
    {
        if (item is null)
            throw new InvalidOperationException("No item has been added to the box.");
        return item;
    }
}

class GenericBox
{
    public static void Run()
    {
        Box<int> intBox = new Box<int>();
        intBox.Add(42);
        Console.WriteLine($"Int Box: {intBox.Get()}");

        Box<string> stringBox = new Box<string>();
        stringBox.Add("Hello, C#");
        Console.WriteLine($"String Box: {stringBox.Get()}");
    }
}
