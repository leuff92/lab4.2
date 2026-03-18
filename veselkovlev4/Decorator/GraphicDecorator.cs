namespace RenderingSystem.Decorator;

public abstract class GraphicDecorator : IGraphic
{
    protected IGraphic graphic;

    public GraphicDecorator(IGraphic g)
    {
        graphic = g;
    }

    public virtual void Draw()
    {
        graphic.Draw();
    }
}