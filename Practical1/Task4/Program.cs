using System;

namespace Task4
{
    public class Program
    {
        public static bool IsValidTriangle(double a, double b, double c)
        {
            return a > 0 && b > 0 && c > 0 && a + b > c && a + c > b && b + c > a;
        }

        public static double GetPerimeter(double a, double b, double c)
        {
            return a + b + c;
        }

        public static double GetArea(double a, double b, double c)
        {
            double s = GetPerimeter(a, b, c) / 2;
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
        }

        public static string GetTriangleType(double a, double b, double c)
        {
            if (a == b && b == c)
                return "рівносторонній";
            else if (a == b || b == c || a == c)
                return "рівнобедрений";
            else if (Math.Abs(a * a + b * b - c * c) < 1e-10 ||
                     Math.Abs(a * a + c * c - b * b) < 1e-10 ||
                     Math.Abs(b * b + c * c - a * a) < 1e-10)
                return "прямокутний";
            else
                return "довільний";
        }
        public static void Main()
        {
            Console.Write("Ведіть сторону a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Ведіть сторону b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Ведіть сторону c: ");
            double c = double.Parse(Console.ReadLine());


            if (!IsValidTriangle(a, b, c))
            {
                Console.WriteLine("Трикутник не існує.");
                return;
            }

            double perimeter = GetPerimeter(a, b, c);
            double area = GetArea(a, b, c);

            Console.WriteLine("Периметр: " + perimeter);
            Console.WriteLine("Площа: " + area);
            Console.WriteLine("Тип трикутника: " + GetTriangleType(a, b, c));
        }
    }
}