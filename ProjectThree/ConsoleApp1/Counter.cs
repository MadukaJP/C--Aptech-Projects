
using System;

public class Counter
{
    public event EventHandler? OnThresholdReached;

    private int count;
    public void Increment()
    {
        count++;
        if (count == 5)
            OnThresholdReached?.Invoke(this, EventArgs.Empty);
    }

    public static void Run()
    {
        Counter counter = new Counter();
        counter.OnThresholdReached += (sender, e) => Console.WriteLine("Counter reached 5!");
        for (int i = 0; i < 6; i++)
            counter.Increment();
    }
}
