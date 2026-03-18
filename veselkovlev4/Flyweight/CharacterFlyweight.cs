namespace RenderingSystem.Flyweight;

public class CharacterFlyweight
{
    public char Symbol { get; }
    public string Font { get; }
    public int Size { get; }

    public CharacterFlyweight(char symbol, string font, int size)
    {
        Symbol = symbol;
        Font = font;
        Size = size;
    }

    public void Draw(int x, int y)
    {
        Console.WriteLine($"Символ {Symbol} ({Font},{Size}) в {x},{y}");
    }
}