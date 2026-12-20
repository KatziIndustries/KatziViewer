using SDL3;
using SmashFramework;

public class Image(Texture2D texture, bool drawOutline) : IDisposable
{
    public readonly Texture2D Texture = texture;
    public readonly bool DrawOutline = drawOutline;

    public void Dispose()
    {
        Texture.Dispose();
    }
}
