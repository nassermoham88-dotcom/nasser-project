using System;
using System.Collections.Generic;
using System.Linq;

namespace StatisticsProject
{
    // Interface
    interface IStatistics
    {
        double Mean();
        double Median();
        double Mode();
        double Variance();
        double StdDev();
    }

    // Base Class
    class DataSet
    {
        protected List<double> data;

        // Constructor
        public DataSet(List<double> values)
        {
            data = values;
        }

        // Indexer
        public double this[int index]
        {
            get { return data[index]; }
            set { data[index] = value; }
        }

        public int Count => data.Count;

        public List<double> Sorted()
        {
            return data.OrderBy(x => x).ToList();
        }
    }

    // Derived Class (Inheritance + Interface + Polymorphism)
    class Statistics : DataSet, IStatistics
    {
        public Statistics(List<double> values) : base(values) { }

        public double Mean()
        {
            return data.Average();
        }

        public double Median()
        {
            var sorted = Sorted();
            int n = Count;

            if (n % 2 == 0)
                return (sorted[n / 2 - 1] + sorted[n / 2]) / 2;
            else
                return sorted[n / 2];
        }

        public double Mode()
        {
            return data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First().Key;
        }

        public double Variance()
        {
            double mean = Mean();
            return data.Sum(x => Math.Pow(x - mean, 2)) / Count;
        }

        public double StdDev()
        {
            return Math.Sqrt(Variance());
        }

        public double Percentile(double p)
        {
            var sorted = Sorted();
            double index = (p / 100.0) * (Count - 1);
            int i = (int)index;
            double frac = index - i;

            if (i + 1 < Count)
                return sorted[i] + frac * (sorted[i + 1] - sorted[i]);
            else
                return sorted[i];
        }

        public double Range()
        {
            return data.Max() - data.Min();
        }

        public double IQR()
        {
            return Percentile(75) - Percentile(25);
        }

        // Polymorphism (override behavior style)
        public virtual void PrintSummary()
        {
            Console.WriteLine($"Mean = {Mean()}");
            Console.WriteLine($"Median = {Median()}");
            Console.WriteLine($"Mode = {Mode()}");
            Console.WriteLine($"Variance = {Variance()}");
            Console.WriteLine($"StdDev = {StdDev()}");
        }
    }

    // Outlier Detection Class (Inheritance + Polymorphism)
    class OutlierDetector : Statistics
    {
        public OutlierDetector(List<double> values) : base(values) { }

        public override void PrintSummary()
        {
            base.PrintSummary();
            Console.WriteLine("\nOutliers:");
            foreach (var x in data)
            {
                if (IsOutlier(x))
                    Console.WriteLine(x);
            }
        }

        public bool IsOutlier(double value)
        {
            double Q1 = Percentile(25);
            double Q3 = Percentile(75);
            double IQR = Q3 - Q1;

            double lower = Q1 - 1.5 * IQR;
            double upper = Q3 + 1.5 * IQR;

            return value < lower || value > upper;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<double> numbers = new List<double>
            {
                115,182,191,31,196,1099,5,172,10,179,
                83,21,20,21,186,177,195,193,188,199,
                62,109,105,183,110
            };

            OutlierDetector stats = new OutlierDetector(numbers);

            // استخدام Indexer
            Console.WriteLine($"First element: {stats[0]}");

            Console.WriteLine("\n--- Statistics ---");
            stats.PrintSummary();

            Console.WriteLine($"\nP20 = {stats.Percentile(20)}");
            Console.WriteLine($"P50 = {stats.Percentile(50)}");
            Console.WriteLine($"Q2 = {stats.Percentile(50)}");
            Console.WriteLine($"Q3 = {stats.Percentile(75)}");
            Console.WriteLine($"Range = {stats.Range()}");
            Console.WriteLine($"IQR = {stats.IQR()}");
        }
    }
}
