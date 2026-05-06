using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        
            class OutlierChecker
        {
            static void Main()
            {
                double[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                             83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                             62, 109, 105, 183, 110 };

                double[] sorted = numbers.OrderBy(x => x).ToArray();
                int n = sorted.Length;

               
                double Percentile(double[] data, double p)
                {
                    double index = (p / 100.0) * (data.Length - 1);
                    int lower = (int)Math.Floor(index);
                    int upper = (int)Math.Ceiling(index);
                    if (lower == upper) return data[lower];
                    return data[lower] + (index - lower) * (data[upper] - data[lower]);
                }

                double q1 = Percentile(sorted, 25);
                double q3 = Percentile(sorted, 75);
                double iqr = q3 - q1;

                double lowerBound = q1 - 1.5 * iqr;
                double upperBound = q3 + 1.5 * iqr;

                Console.WriteLine($"Q1 = {q1}, Q3 = {q3}, IQR = {iqr}");
                Console.WriteLine($"Lower Bound = {lowerBound:F2}");
                Console.WriteLine($"Upper Bound = {upperBound:F2}");
                Console.WriteLine("------------------------------------");

          
                foreach (double num in numbers)
                {
                    if (num < lowerBound || num > upperBound)
                        Console.WriteLine($"{num,6} --> OUTLIER ❌");
                    else
                        Console.WriteLine($"{num,6} --> Not Outlier ✅");
                }
            }
        
    }
    }
}
