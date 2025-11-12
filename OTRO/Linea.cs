using System;

namespace OTRO
{
    public class Linea
    {
        public int X1 { get; }
        public int Y1 { get; }
        public int X2 { get; }
        public int Y2 { get; }

        public Linea(int x1, int y1, int x2, int y2)
        {
            X1 = x1; Y1 = y1; X2 = x2; Y2 = y2;
        }

        // Dos direcciones equivalentes
        public override bool Equals(object obj)
        {
            if (obj is Linea l)
            {
                return (X1 == l.X1 && Y1 == l.Y1 && X2 == l.X2 && Y2 == l.Y2) ||
                       (X1 == l.X2 && Y1 == l.Y2 && X2 == l.X1 && Y2 == l.Y1);
            }
            return false;
        }

        public override int GetHashCode()
        {
            // orden independiente
            int a = Math.Min(X1 * 1000 + Y1, X2 * 1000 + Y2);
            int b = Math.Max(X1 * 1000 + Y1, X2 * 1000 + Y2);
            return HashCode.Combine(a, b);
        }

        public override string ToString()
            => $"({X1},{Y1})-({X2},{Y2})";
    }
}
