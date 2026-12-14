using System.Numerics;
using Katzi.Drip;
using Katzi.Framework;
using SDL3;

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

    public Texture2D? Image { get; private set; }

    private State _imageState = State.Empty;
    public State ImageState
    {
        get => _imageState;
        set { _imageState = value; OnStateChanged?.Invoke(this, _imageState); }
    }

    public event EventHandler<State>? OnStateChanged;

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
        if (Image == null || ImageState == State.Loading)
        {
            string text = ImageState == State.Empty ? "Drag and drop an image here to view it :3 UwU"
                                                    : "Loading image...";

            Vector2 textSize = font.MeasureString(text, 24);
            Vector2 textPosition = Size / 2 - textSize / 2;
            renderer.RenderString(font, 24, text, Vector2.Round(textPosition), Color.White);

            return;
        }

        if (Image != null && ImageState == State.Showing)
        {
            float scaleX = Width / (Image.Width / Zoom);
            float scaleY = Height / (Image.Height / Zoom);

            float scale = Math.Min(scaleX, scaleY);

            Vector2 texturePosition = Size / 2 - (Image.Size / 2 * scale) - ImageOffset;
            renderer.RenderTexture(Image, texturePosition, Color.White, scale);

            Rectangle rectangle = new(texturePosition, Image.Size * scale);
            renderer.RenderRectangle(rectangle, KatziDrip.PrimaryAccentColor);
        }
    }

    public void LoadImage(Renderer renderer, Stream stream)
    {
        ImageState = State.Loading;

        var io = SDL.IOFromStream(stream);
        Image = new(SDL3.Image.LoadTextureIO(renderer.Handle, io.Handle, true));
        stream.Dispose();

        ImageState = State.Showing;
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

    public enum State
    {
        Empty,
        Loading,
        Showing
    }
}
