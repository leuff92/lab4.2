namespace RenderingSystem.Bridge;

public class ScreenRenderer : IRenderer
{
    public void Render(string shape)
    {
        Console.WriteLine($"Рисуем {shape} на экране");
    }
}