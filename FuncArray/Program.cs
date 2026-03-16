using System;
using System.Collections.Generic;
using System.Text;

namespace FuncArray
{
    class Program
    {
        static void Main()
        {
            double[] fees = new double[5];

            for (int i = 0; i < fees.Length; i++)
            {
                while (true)
                {
                    Console.Write("Enter fees for student " + (i + 1) + ": ");
                    double f = Convert.ToDouble(Console.ReadLine());

                    if (f < 5000 || f > 10000)
                    {
                        Console.WriteLine("Error: Fees must be between 5000 and 10000");
                    }
                    else
                    {
                        fees[i] = f;
                        break;
                    }
                }
            }

            fees = Fees.ApplyDiscount(fees);

            Console.WriteLine("\nFees after discount:");

            for (int i = 0; i < fees.Length; i++)
            {
                Console.WriteLine("Student " + (i + 1) + " Fees: " + fees[i]);
            }
        }
    }
}