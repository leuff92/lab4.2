namespace RenderingSystem.Bridge;

public class PrintRenderer : IRenderer
{
    public void Render(string shape)
    {
        Console.WriteLine($"Печать {shape}");
    }
}