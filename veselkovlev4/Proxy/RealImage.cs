namespace RenderingSystem.Proxy;

public class RealImage : IImage
{
    private string _file;

    public RealImage(string file)
    {
        _file = file;
        Console.WriteLine("Загрузка изображения...");
    }

    public void Draw()
    {
        Console.WriteLine($"Отрисовка {_file}");
    }
}