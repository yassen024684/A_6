using System;

namespace A_6
{
    class Program
    {
        static void Main()
        {
            // Point3D
            Console.WriteLine("=== Point3D ===");

            Console.Write("X1: ");
            int x1 = int.Parse(Console.ReadLine());
            Console.Write("Y1: ");
            int y1 = int.Parse(Console.ReadLine());
            Console.Write("Z1: ");
            int z1 = int.Parse(Console.ReadLine());

            Console.Write("X2: ");
            int x2 = int.Parse(Console.ReadLine());
            Console.Write("Y2: ");
            int y2 = int.Parse(Console.ReadLine());
            Console.Write("Z2: ");
            int z2 = int.Parse(Console.ReadLine());

            Point3D a = new Point3D(x1, y1, z1);
            Point3D b = new Point3D(x2, y2, z2);

            Console.WriteLine(a);
            Console.WriteLine(b);

            Console.WriteLine(a.X == b.X && a.Y == b.Y && a.Z == b.Z
                ? "Points are equal!"
                : "Points are not equal!");

            // Maths
            Console.WriteLine("\n=== Maths ===");
            Console.WriteLine($"Add: {Maths.Add(5, 2)}");
            Console.WriteLine($"Sub: {Maths.Sub(5, 2)}");
            Console.WriteLine($"Mul: {Maths.Mul(5, 2)}");
            Console.WriteLine($"Div: {Maths.Div(5, 2)}");

            //Discount
            Console.WriteLine("\n=== Discount ===");
            Console.Write("User type (regular/premium/guest): ");
            string type = Console.ReadLine().ToLower();

            Console.Write("Price: ");
            decimal p = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Qty:");
            int q = int.Parse(Console.ReadLine());

            decimal d = 0;
            if (type == "regular") d = p * q * 0.05m;
            else if (type == "premium") d = 100;

            decimal total = p * q - d;

            Console.WriteLine($"Discount: {d}");
            Console.WriteLine($"Total: {total}");
        }
    }

    class Point3D
    {
        public int X, Y, Z;
        public Point3D(int x, int y, int z)
        {
            X = x; Y = y; Z = z;
        }
        public override string ToString() => $"({X}, {Y}, {Z})";
    }

    static class Maths
    {
        public static double Add(double a, double b) => a + b;
        public static double Sub(double a, double b) => a - b;
        public static double Mul(double a, double b) => a * b;
        public static double Div(double a, double b) => b != 0 ? a / b : 0;
    }
}
