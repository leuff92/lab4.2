namespace RenderingSystem.Bridge;

public class Circle : Shape
{
    public Circle(IRenderer r) : base(r) { }

    public override void Draw()
    {
        renderer.Render("Круг");
    }
}