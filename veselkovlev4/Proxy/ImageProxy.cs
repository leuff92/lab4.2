namespace RenderingSystem.Proxy;

public class ImageProxy : IImage
{
    private string _file;
    private RealImage? _image;

    public ImageProxy(string file)
    {
        _file = file;
    }

    public void Draw()
    {
        if (_image == null)
            _image = new RealImage(_file);

        _image.Draw();
    }
}