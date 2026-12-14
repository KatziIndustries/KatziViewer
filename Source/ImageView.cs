using System.Numerics;
using Katzi.Drip;
using Katzi.Framework;

public class ImageView : ITween
{
    public float Width;
    public float Height;
    public Vector2 Size
    {
        get => new(Width, Height);
        set { Width = value.X; Height = value.Y; }
    }

    public float ImageOffsetX;
    public float ImageOffsetY;
    public Vector2 ImageOffset
    {
        get => new(ImageOffsetX, ImageOffsetY);
        set { ImageOffsetX = value.X; ImageOffsetY = value.Y; }
    }

    public float PreferredImageOffsetX;
    public float PreferredImageOffsetY;
    public Vector2 PreferredImageOffset
    {
        get => new(PreferredImageOffsetX, PreferredImageOffsetY);
        set { PreferredImageOffsetX = value.X; PreferredImageOffsetY = value.Y; }
    }

    public float Zoom { get; private set; }
    public float PreferredZoom;

    public Image? Image;

    public ImageView(float width, float height, float initialZoom)
    {
        Width = width;
        Height = height;

        Zoom = initialZoom;
        PreferredZoom = initialZoom;

        Tweener.Register(this);
    }

    public void Render(Renderer renderer, Font font)
    {
        if (Image == null)
        {
            string text = "Drag and drop an image here to view it :3 UwU";

            Vector2 textSize = font.MeasureString(text, 24);
            Vector2 textPosition = Size / 2 - textSize / 2;
            renderer.RenderString(font, 24, text, Vector2.Round(textPosition), Color.White);

            return;
        }

        if (Image != null)
        {
            float scaleX = Width / (Image.Texture.Width / Zoom);
            float scaleY = Height / (Image.Texture.Height / Zoom);

            float scale = Math.Min(scaleX, scaleY);

            Vector2 texturePosition = Size / 2 - (Image.Texture.Size / 2 * scale) - ImageOffset;
            renderer.RenderTexture(Image.Texture, texturePosition, Color.White, scale);

            if (Image.DrawOutline)
            {
                Rectangle rectangle = new(texturePosition, Image.Texture.Size * scale);
                renderer.RenderRectangle(rectangle, KatziDrip.PrimaryAccentColor);
            }
        }
    }

    public bool Tween(double deltaTime)
    {
        bool redraw = false;

        if (InterpolateZoom(deltaTime))
            redraw = true;

        if (InterpolateOffset(deltaTime))
            redraw = true;

        return redraw;
    }

    private bool InterpolateOffset(double deltaTime)
    {
        if (ImageOffset == PreferredImageOffset)
            return false;

        float t = 1f - MathF.Exp(-30f * (float)deltaTime);
        ImageOffset = MathHelper.LarpVector(ImageOffset, PreferredImageOffset, t);

        float difference = Vector2.Distance(ImageOffset, PreferredImageOffset);

        if (difference < 0.00001f)
        {
            ImageOffset = PreferredImageOffset;
        }

        return true;
    }

    private bool InterpolateZoom(double deltaTime)
    {
        if (Zoom == PreferredZoom)
            return false;

        float t = 1f - MathF.Exp(-30f * (float)deltaTime);
        Zoom = MathHelper.Larp(Zoom, PreferredZoom, t);

        float difference = Math.Max(Zoom, PreferredZoom) - Math.Min(Zoom, PreferredZoom);

        if (difference < 0.00001f)
        {
            Zoom = PreferredZoom;
        }

        return true;
    }
}
