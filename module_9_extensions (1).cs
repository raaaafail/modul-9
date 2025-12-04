using System;
using System.Linq;

namespace ArrayDelegates
{
    class Program
    {
        static void Main()
        {
            int[] numbers = { 1, 2, 3, 5, 8, 13, 21, 22, 28, 34 };

            Predicate<int> isEven = n => n % 2 == 0;
            Predicate<int> isOdd = n => n % 2 != 0;
            Predicate<int> isPrime = n => {
                if (n <= 1) return false;
                for (int i = 2; i*i <= n; i++) if (n % i == 0) return false;
                return true;
            };
            Predicate<int> isFibo = n => {
                int a = 0, b = 1;
                while (b < n) { int t = a + b; a = b; b = t; }
                return n == 0 || n == 1 || b == n;
            };

            int[] evens = Array.FindAll(numbers, isEven);
            int[] odds = Array.FindAll(numbers, isOdd);
            int[] primes = Array.FindAll(numbers, isPrime);
            int[] fibos = Array.FindAll(numbers, isFibo);

            Console.WriteLine(string.Join(", ", evens));
            Console.WriteLine(string.Join(", ", odds));
            Console.WriteLine(string.Join(", ", primes));
            Console.WriteLine(string.Join(", ", fibos));

            Action showTime = () => Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));
            Action showDate = () => Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy"));
            Action showDay = () => Console.WriteLine(DateTime.Now.DayOfWeek);

            Func<double, double, double> triangleArea = (b, h) => 0.5 * b * h;
            Func<double, double, double> rectangleArea = (w, h) => w * h;

            showTime();
            showDate();
            showDay();

            Console.WriteLine(triangleArea(3, 4));
            Console.WriteLine(rectangleArea(5, 6));
        }
    }
}
