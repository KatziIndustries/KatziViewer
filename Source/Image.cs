using Katzi.Framework;

public class Image(Texture2D texture, bool drawOutline)
{
    public readonly Texture2D Texture = texture;
    public readonly bool DrawOutline = drawOutline;
}
