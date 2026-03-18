namespace RenderingSystem.Bridge;

public abstract class Shape
{
    protected IRenderer renderer;

    protected Shape(IRenderer r)
    {
        renderer = r;
    }

    public abstract void Draw();
}