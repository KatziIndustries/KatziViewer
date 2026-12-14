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

    private static Stream? _pendingImageLoad = null;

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

        AssetLoader.Load(_renderer);
        _font = AssetManager.Get<Font>("Font");

        _imageView = new(_window.Width, _window.Height, 0.5f);

        if (filePath != null)
            QueueLoadImage(new FileStream(filePath, FileMode.Open));

        ulong lastTime = KatziFramework.PerformanceCounter;

        _shouldRerender = true;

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
                            QueueLoadImage(new FileStream(dropEvent.Data, FileMode.Open));
                        break;

                    case WindowEvent windowEvent:
                        if (windowEvent.Type == EventType.WindowResized)
                        {
                            _imageView.Size = _window.Size;
                            _shouldRerender = true;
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
                    _shouldRerender = true;
            }
            else
            {
                dragStartPos = null;
            }

            if (Input.IsKeyDown(Keycode.LeftCtrl) && Input.IsKeyPressed(Keycode.V))
            {
                HandlePaste();
            }

            if (Tweener.Tick(deltaTime))
                _shouldRerender = true;

            if (_shouldRerender)
            {
                _shouldRerender = false;

                _renderer.Clear(KatziDrip.BaseColor);
                _imageView.Render(_renderer, _font);
                _renderer.Present();

                //Console.WriteLine($"Rerender {KatziFramework.PerformanceCounter}");
            }

            if (_pendingImageLoad != null)
                LoadPendingImage();

            int sleepTime = (int)(TARGET_UPDATES_PER_SECOND - deltaTime);

            if (sleepTime > 0)
                Thread.Sleep(sleepTime);
        }

        AssetManager.Dispose();
        KatziFramework.Quit();
    }

    private static void QueueLoadImage(Stream stream)
    {
        _pendingImageLoad = stream;

        _imageView.Image?.Dispose();

        _imageView.Image = new(AssetManager.Get<Texture2D>("KatziLoad"), false);
        _shouldRerender = true;
    }

    private static void LoadPendingImage()
    {
        if (_pendingImageLoad != null)
        {
            var io = SDL.IOFromStream(_pendingImageLoad);
            nint textureHandle = new(SDL3.Image.LoadTextureIO(_renderer.Handle, io.Handle, true));
            _imageView.Image = new(new(textureHandle), true);

            _pendingImageLoad.Dispose();
            _pendingImageLoad = null;
            _shouldRerender = true;
        }
    }

    private static void HandlePaste()
    {
        string[]? availableMimeTypes = SDL.GetClipboardMimeTypes(out _);

        if (availableMimeTypes == null)
            return;

        string[] wanteds = ["text/uri-list", "image/webp", "image/png", "image/jpeg", "image/avif", "image/bmp"];

        string? mime = availableMimeTypes.FirstOrDefault(wanteds.Contains);
        if (mime == null)
        {
            //foreach (string availabel in availableMimeTypes)
            //    Console.WriteLine(availabel);

            return;
        }


        nint data = SDL.GetClipboardData(mime, out nuint size);
        var io = SDL.IOFromConstMem(data, size);

        Stream stream = SDL.AsStream(io);

        StreamReader reader = new(stream);

        switch (mime)
        {
            case "text/uri-list":
                Uri uri = new(reader.ReadToEnd());
                QueueLoadImage(new FileStream(uri.AbsolutePath, FileMode.Open));
                stream.Dispose();
                SDL.CloseIO(io);
                break;

            case var name when name.StartsWith("image"):
                SDL.CloseIO(io);
                QueueLoadImage(stream);
                break;

            default:
                Console.WriteLine(mime);
                break;
        }

        reader.Dispose();
        SDL.Free(data);
    }
}
