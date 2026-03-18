namespace RenderingSystem.Flyweight;

public class FlyweightFactory
{
    private Dictionary<string, CharacterFlyweight> _cache = new();

    public CharacterFlyweight Get(char c, string font, int size)
    {
        string key = $"{c}_{font}_{size}";

        if (!_cache.ContainsKey(key))
        {
            _cache[key] = new CharacterFlyweight(c, font, size);
        }

        return _cache[key];
    }
}