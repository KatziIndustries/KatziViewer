using System.Numerics;
using Katzi.Drip;
using Katzi.Framework;
using SDL3;

internal static class Program
{
    private const double TARGET_UPDATES_PER_SECOND = 1000.0 / 500.0;

    private static Renderer _renderer = null!;
    private static Window _window = null!;

    private static Font _font = null!;

    private static ImageView _imageView = null!;

    private static bool _shouldRerender = false;

    private static Stream? _pendingImageStream = null;

    private static void Main(string[] args)
    {
        string? filePath = null;

        if (args.Length > 0)
            filePath = args[0];

        KatziFramework.Init();
        KatziDrip.Load(KatziDrip.DefaultThemeName);

        Vector2? dragStartPos = null;

        _window = new("Katzi Viewer!", 800, 600, WindowFlag.Resizable);
        _renderer = new(_window)
        {
            BlendMode = BlendMode.Blend,
        };

        using (Stream embeddedStream = typeof(Program).Assembly.GetManifestResourceStream($"KatziViewer.Assets.LiberationMono-Regular.ttf")!)
        {
            _font = AssetManager.LoadFont("Font", embeddedStream, _renderer);
        }

        _imageView = new(_window.Width, _window.Height, 0.5f);

        if (filePath != null)
            LoadImage(new FileStream(filePath, FileMode.Open));


        _imageView.OnStateChanged += (_, _) =>
        {
            _shouldRerender = true;
        };

        ulong lastTime = KatziFramework.PerformanceCounter;

        Render();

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
                            LoadImage(new FileStream(dropEvent.Data, FileMode.Open));
                        break;

                    case WindowEvent windowEvent:
                        if (windowEvent.Type == EventType.WindowResized)
                        {
                            _imageView.Size = _window.Size;
                            Render();
                        }
                        break;
                }
            }

            if (Input.ScrollWheelDelta != 0)
            {
                Vector2 mouseFromCenter = Input.MousePosition - _imageView.Size / 2;

                float oldZoom = _imageView.PreferredZoom;

                _imageView.PreferredZoom *= MathF.Pow(1.2f, Input.ScrollWheelDelta);

                float ratio = _imageView.PreferredZoom / oldZoom;
                _imageView.PreferredImageOffset = _imageView.PreferredImageOffset * ratio + mouseFromCenter * (ratio - 1);
            }

            if (Input.IsMiddleMousePressed())
            {
                _imageView.PreferredZoom = 0.5f;
                _imageView.PreferredImageOffset = Vector2.Zero;
            }

            if (Input.IsLeftMouseDown())
            {
                Vector2 difference = Vector2.Zero;

                if (dragStartPos.HasValue)
                {
                    difference = dragStartPos.Value - (Input.MousePosition - (_window.Size / 2) + _imageView.ImageOffset);
                    _imageView.ImageOffset += difference;
                    _imageView.PreferredImageOffset = _imageView.ImageOffset;
                }

                dragStartPos = Input.MousePosition - (_window.Size / 2) + _imageView.ImageOffset;

                if (difference != Vector2.Zero)
                    Render();
            }
            else
            {
                dragStartPos = null;
            }

            if (Tweener.Tick(deltaTime))
                Render();

            if (_shouldRerender)
            {
                _shouldRerender = false;
                _renderer.Clear(KatziDrip.BaseColor);
                _imageView.Render(_renderer, _font);
                _renderer.Present();

                //Console.WriteLine($"Rerender {KatziFramework.PerformanceCounter}");
            }

            if (_pendingImageStream != null)
            {
                _imageView.LoadImage(_renderer, _pendingImageStream);

                _pendingImageStream.Dispose();
                _pendingImageStream = null;

                _imageView.PreferredZoom = 0.5f;
                _imageView.PreferredImageOffset = Vector2.Zero;
            }

            int sleepTime = (int)(TARGET_UPDATES_PER_SECOND - deltaTime);

            if (sleepTime > 0)
                Thread.Sleep(sleepTime);
        }

        AssetManager.Dispose();
        KatziFramework.Quit();
    }

    private static void LoadImage(Stream stream)
    {
        _imageView.ImageState = ImageView.State.Loading;
        _pendingImageStream = stream;
        Render();
    }

    private static void Render()
    {
        _shouldRerender = true;
    }
}
