using RenderingSystem.Flyweight;
using RenderingSystem.Proxy;
using RenderingSystem.Bridge;
using RenderingSystem.Decorator;

class Program
{
    static void Main()
    {
        Console.WriteLine("Flyweight");
        var factory = new FlyweightFactory();

        var a = factory.Get('A', "Arial", 12);
        var b = factory.Get('A', "Arial", 12);

        a.Draw(10, 10);
        b.Draw(20, 20);

        Console.WriteLine("\nProxy");
        IImage img = new ImageProxy("photo.png");
        img.Draw();

        Console.WriteLine("\nBridge");
        Shape circle = new Circle(new ScreenRenderer());
        circle.Draw();

        Console.WriteLine("\nDecorator");
        IGraphic rect =
            new BorderDecorator(
                new ShadowDecorator(
                    new Rectangle()));

        rect.Draw();
    }
}