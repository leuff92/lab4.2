namespace RenderingSystem.Decorator;

public class BorderDecorator : GraphicDecorator
{
    public BorderDecorator(IGraphic g) : base(g) { }

    public override void Draw()
    {
        base.Draw();
        Console.WriteLine(" + рамка");
    }
}