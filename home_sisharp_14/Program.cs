using System;

class Square
{
    public int A;

    public Square(int a)
    {
        A = a;
    }

    public override string ToString()
    {
        return $"Square: A = {A}";
    }

    public static bool operator >(Square s1, Square s2)
    {
        return s1.A > s2.A;
    }

    public static bool operator <(Square s1, Square s2)
    {
        return s1.A < s2.A;
    }

    public static implicit operator int(Square s)
    {
        return s.A;
    }
}

class Rectangle
{
    public int A;
    public int B;

    public Rectangle(int a, int b)
    {
        A = a;
        B = b;
    }

    public override string ToString()
    {
        return $"Rectangle: A = {A}, B = {B}";
    }

    public static explicit operator int(Rectangle r)
    {
        return r.A * r.B;
    }
}

class Program
{
    static void Main()
    {
        Square s1 = new Square(5);
        Square s2 = new Square(3);

        Console.WriteLine(s1 > s2); 

        int a = s1; 
        Console.WriteLine(a);

        Rectangle r = new Rectangle(4, 5);
        int area = (int)r; 
        Console.WriteLine(area);
    }
}
