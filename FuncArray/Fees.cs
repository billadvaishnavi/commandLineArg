using System;
using System.Collections.Generic;
using System.Text;

namespace FuncArray
{

    internal class Fees
    {
        public static double[] ApplyDiscount(double[] fees)
        {
            for (int i = 0; i < fees.Length; i++)
            {
                if (fees[i] > 7000)
                {
                    fees[i] = fees[i] - (fees[i] * 0.05);
                }
            }
            return fees;
        }
    }
}