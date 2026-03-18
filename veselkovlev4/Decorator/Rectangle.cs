namespace RenderingSystem.Decorator;

public class Rectangle : IGraphic
{
    public void Draw()
    {
        Console.WriteLine("Прямоугольник");
    }
}