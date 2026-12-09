using System.Numerics;
using Katzi.Drip;
using Katzi.Framework;
using SDL3;

string? filePath = null;

if (args.Length > 0)
    filePath = args[0];

KatziFramework.Init();
KatziDrip.Load(KatziDrip.DefaultThemeName);

float zoom = 0.5f;
float preferredZoom = 0.5f;

Vector2? dragStartPos = null;

Vector2 cameraPosition = new();
Vector2 preferredPosition = new();

Window window = new("Katzi Viewer", 800, 600, WindowFlag.Resizable);
Renderer renderer = new(window)
{
    Vsync = true,
    BlendMode = BlendMode.Blend
};

Stream embeddedStream = typeof(Program).Assembly.GetManifestResourceStream($"KatziViewer.Assets.LiberationMono-Regular.ttf")
                         ?? throw new Exception("Failed to load Font somehow wtf");

Font font = AssetManager.LoadFont("Font", embeddedStream, renderer);

Texture2D? texture = null;
TryLoadTexture();

ulong lastTime = KatziFramework.PerformanceCounter;

bool running = true;
while (running)
{
    ulong currentTime = KatziFramework.PerformanceCounter;
    double deltaTime = (double)(currentTime - lastTime) / KatziFramework.PerformanceFrequency;
    lastTime = currentTime;

    Input.Update();
    while (KatziFramework.PollEvent(out IEvent? e))
    {
        switch (e)
        {
            case QuitEvent:
                running = false;
                break;

            case DropEvent dropEvent:
                if (dropEvent.Data != null && File.Exists(dropEvent.Data))
                {
                    filePath = dropEvent.Data;
                    TryLoadTexture();
                }
                break;
        }
    }

    if (Input.ScrollWheelDelta != 0)
    {
        Vector2 mouseFromCenter = Input.MousePosition - window.Size / 2;

        float oldZoom = preferredZoom;

        preferredZoom *= MathF.Pow(1.2f, Input.ScrollWheelDelta);
        preferredZoom = Math.Max(preferredZoom, 0.001f);

        float ratio = preferredZoom / oldZoom;
        preferredPosition = preferredPosition * ratio + mouseFromCenter * (ratio - 1);
    }

    if (Input.IsMiddleMousePressed())
    {
        preferredZoom = 0.5f;
        preferredPosition = new();
    }

    if (Input.IsLeftMouseDown())
    {
        if (dragStartPos.HasValue)
        {
            cameraPosition += dragStartPos.Value - (Input.MousePosition - (window.Size / 2) + cameraPosition);
            preferredPosition = cameraPosition;
        }

        dragStartPos = Input.MousePosition - (window.Size / 2) + cameraPosition;
    }
    else
    {
        dragStartPos = null;
    }

    if (zoom != preferredZoom)
    {
        zoom = MathHelper.Larp(zoom, preferredZoom, 30 * (float)deltaTime);
    }

    if (cameraPosition != preferredPosition)
    {
        cameraPosition = MathHelper.LarpVector(cameraPosition, preferredPosition, 30 * (float)deltaTime);
    }

    renderer.Clear(KatziDrip.BaseColor);

    if (texture != null)
    {
        float scaleX = window.Width / (texture.Width / zoom);
        float scaleY = window.Height / (texture.Height / zoom);

        float scale = Math.Min(scaleX, scaleY);

        Vector2 texturePosition = window.Size / 2 - (texture.Size / 2 * scale) - cameraPosition;
        renderer.RenderTexture(texture, texturePosition, Color.White, scale);

        Rectangle rectangle = new(texturePosition, texture.Size * scale);
        renderer.RenderRectangle(rectangle, KatziDrip.PrimaryAccentColor);
    }
    else
    {
        string text = "Drag and drop an image here to view it :3 UwU";

        Vector2 textSize = font.MeasureString(text, 24);
        Vector2 textPosition = window.Size / 2 - textSize / 2 - cameraPosition;
        renderer.RenderString(font, 24, text, Vector2.Round(textPosition), Color.White);
    }

    renderer.Present();
}

AssetManager.Dispose();
KatziFramework.Quit();

void TryLoadTexture()
{
    if (filePath is not null)
    {
        if (texture != null)
            texture.Dispose();

        nint textureHandle = Image.LoadTexture(renderer.Handle, filePath);

        if (textureHandle != 0)
            texture = new(textureHandle);

        preferredZoom = 0.5f;
        preferredPosition = new();
    }
}
