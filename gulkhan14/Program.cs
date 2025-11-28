using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using gulkhan14;

namespace gulkhan14
{
    class MiniTest
    {
        public static void AreEqual<T>(T expected, T actual, string testName)
        {
            if (Equals(expected, actual))
            {
                Console.WriteLine($"[Test {testName}] OK");
            }
            else
            {
                Console.WriteLine($"[Test {testName}] FAIL: expected {expected}, got {actual}");
            }
        }

        public static void Test(Func<bool> testMethod, string name)
        {
            try
            {
                bool result = testMethod();

                if (result)
                    Console.WriteLine($"[Test {name}] OK");
                else
                    Console.WriteLine($"[Test {name}] FAIL: returned false");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Test {name}] FAIL: Exception {ex.Message}");
            }
        }

        public static int Max(int a, int b) => a > b ? a : b;

        public static int Square(int x) => x * x;

        public static double SafeSqrt(double x)
        {
            if (x < 0) throw new ArgumentException("Negative value");
            return Math.Sqrt(x);
        }

        public static int SumTo(int n)
        {
            if (n == 1) return 1;
            return n + SumTo(n - 1);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MiniTest.AreEqual(5, MiniTest.Max(3, 5), "MaxTest1");
            MiniTest.AreEqual(-1, MiniTest.Max(-1, -5), "MaxTest2");
            MiniTest.AreEqual(9, MiniTest.Square(3), "SquareTest1");
            MiniTest.AreEqual(0, MiniTest.Square(0), "SquareTest2");
            MiniTest.Test(() =>
            {
                double result = MiniTest.SafeSqrt(16);
                return result == 4;
            }, "SafeSqrtTest1");
            MiniTest.Test(() =>
            {
                try
                {
                    MiniTest.SafeSqrt(-4);
                    return false; 
                }
                catch (ArgumentException)
                {
                    return true; 
                }
            }, "SafeSqrtTest2");
            MiniTest.AreEqual(15, MiniTest.SumTo(5), "SumToTest1");
            MiniTest.AreEqual(1, MiniTest.SumTo(1), "SumToTest2");
        }
    }
}
