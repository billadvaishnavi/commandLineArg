using System;

class Program
{
    static void Main(string[] args)
    {
        int count = args.Length;
        int sum = 0;
        int max = int.MinValue;
        int min = int.MaxValue;

        for (int i = 0; i < args.Length; i++)
        {
            int num = Convert.ToInt32(args[i]);
            sum += num;

            if (num > max)
                max = num;

            if (num < min)
                min = num;
        }

        double avg = (double)sum / count;

        Console.WriteLine("Count = " + count);
        Console.WriteLine("Sum = " + sum);
        Console.WriteLine("Average = " + avg);
        Console.WriteLine("Max = " + max);
        Console.WriteLine("Min = " + min);
    }
}