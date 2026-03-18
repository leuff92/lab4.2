namespace RenderingSystem.Decorator;

public class ShadowDecorator : GraphicDecorator
{
    public ShadowDecorator(IGraphic g) : base(g) { }

    public override void Draw()
    {
        base.Draw();
        Console.WriteLine(" + тень");
    }
}