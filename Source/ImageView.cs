using System.Numerics;
using Katzi.Drip;
using SDL3;
using SmashFramework;

public class ImageView : ITween
{
    public const string PLACEHOLDER_TEXT = "Drag and drop an image here to view it :3 UwU";
    private Vector2? _placeholderTextSize = null;

    public float Width;
    public float Height;
    public Vector2 Size
    {
        get => new(Width, Height);
        set { Width = value.X; Height = value.Y; }
    }

    private float _cameraX;
    private float _cameraY;
    private Vector2 _cameraPosition
    {
        get => new(_cameraX, _cameraY);
        set { _cameraX = value.X; _cameraY = value.Y; }
    }

    public float CameraX
    {
        get => _cameraX;
        set { _preferredCameraX = value; }
    }

    public float CameraY
    {
        get => _cameraY;
        set { _preferredCameraY = value; }
    }

    public Vector2 CameraPosition
    {
        get => _cameraPosition;
        set { _preferredCameraX = value.X; _preferredCameraY = value.Y; }
    }

    private float _preferredCameraX;
    private float _preferredCameraY;
    private Vector2 _preferredCameraPosition
    {
        get => new(_preferredCameraX, _preferredCameraY);
        set { _preferredCameraX = value.X; _preferredCameraY = value.Y; }
    }

    public float Zoom { get; private set; }

    private float _preferredZoom;
    public float PreferredZoom
    {
        get => _preferredZoom;
        set { _preferredZoom = Math.Max(value, 0.001f); }
    }

    private readonly float _initialZoom;

    public Image? Image;

    public ImageView(float width, float height, float initialZoom)
    {
        Width = width;
        Height = height;

        Zoom = initialZoom;
        PreferredZoom = initialZoom;

        _initialZoom = initialZoom;

        Tweener.Register(this);
    }

    public void Render(Renderer renderer, Font font)
    {
        if (Image == null)
        {
            if (!_placeholderTextSize.HasValue)
                _placeholderTextSize = Vector2.Round(font.MeasureString(PLACEHOLDER_TEXT, 24));

            Vector2 placeHolderTextPosition = Vector2.Round(Size / 2 - _placeholderTextSize.Value / 2);
            renderer.RenderString(font, 24, PLACEHOLDER_TEXT, placeHolderTextPosition, Color.White);

            return;
        }

        float scaleX = Width / (Image.Texture.Width / Zoom);
        float scaleY = Height / (Image.Texture.Height / Zoom);

        float scale = Math.Min(scaleX, scaleY);

        Vector2 texturePosition = Size / 2 - (Image.Texture.Size / 2 * scale) - CameraPosition;
        renderer.RenderTexture(Image.Texture, texturePosition, Color.White, scale);

        if (Image.DrawOutline)
        {
            Rectangle rectangle = new(texturePosition, Image.Texture.Size * scale);
            renderer.RenderRectangle(rectangle, KatziDrip.PrimaryAccentColor);
        }

        //Vector2 textPosition = Vector2.Round(texturePosition + new Vector2(Image.Texture.Width * scale, 0));

        //renderer.RenderString(font, (int)(24 * scale), $"Width  {Image.Texture.Width}", textPosition + new Vector2(10, 0) * scale, Color.White);
        //renderer.RenderString(font, (int)(24 * scale), $"Height  {Image.Texture.Height}", textPosition + new Vector2(10, 30) * scale, Color.White);
    }

    public void SetCameraPositionImmediate(Vector2 position)
    {
        _preferredCameraPosition = position;
        _cameraPosition = position;
    }

    public void Reset()
    {
        CameraPosition = Vector2.Zero;
        PreferredZoom = _initialZoom;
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
        if (_cameraPosition == _preferredCameraPosition)
            return false;

        float t = 1f - MathF.Exp(-30f * (float)deltaTime);
        _cameraPosition = MathHelper.LarpVector(_cameraPosition, _preferredCameraPosition, t);

        float difference = Vector2.Distance(_cameraPosition, _preferredCameraPosition);

        if (difference < 0.001f)
        {
            _cameraPosition = _preferredCameraPosition;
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

        if (difference < 0.0001f)
        {
            Zoom = PreferredZoom;
        }

        return true;
    }
}
