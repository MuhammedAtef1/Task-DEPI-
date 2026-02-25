using System;


public interface IShape
{
    double Area { get; }
    void DisplayShapeInfo();
}


public interface ICircle : IShape { }
public interface IRectangle : IShape { }


public class Circle : ICircle
{
    public double Radius { get; set; }
    public double Area => Math.PI * Radius * Radius;

    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Circle -> Radius: {Radius}, Area: {Area:F2}");
    }
}


public class Rectangle : IRectangle
{
    public double Width { get; set; }
    public double Height { get; set; }
    public double Area => Width * Height;

    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Rectangle -> Width: {Width}, Height: {Height}, Area: {Area}");
    }
}


class Program
{
    static void Main()
    {
        Circle myCircle = new Circle { Radius = 5 };
        Rectangle myRect = new Rectangle { Width = 4, Height = 10 };

        myCircle.DisplayShapeInfo();
        myRect.DisplayShapeInfo();
    }
}