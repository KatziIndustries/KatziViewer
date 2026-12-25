using System.Numerics;
using Katzi.Drip;
using SDL3;
using SmashFramework;

internal static class Program
{
    public const int BASE_POINT_SIZE = 60;

    private const string VERSION = "2.5.1";

    public static float PADDING => 30 * AspectScale;
    public static float AspectScale => _window.Width / 1920.0f;

    public static float TextScale => 1;

    private const double TARGET_UPDATES_PER_SECOND = 1000.0 / 500.0;

    private static Renderer _renderer = null!;
    private static Window _window = null!;

    private static Font _font = null!;

    private static ImageView _imageView = null!;
    private static bool _shouldRerender = false;

    private static Button _fileDialogButton = new(new(20, 20, 50, 50), "", () => { FileDialogHandler.OpenFile(_window); }, () => { return !FileDialogHandler.Opened; });

    private static void Main(string[] args)
    {
        if (args.Length > 0)
            if (args[0] == "-v" || args[0] == "--version")
            {
                Console.WriteLine(VERSION);
                return;
            }

        string? filePath = null;

        if (args.Length > 0)
            filePath = args[0];

        Smash.Init(Subsystem.Text);
        KatziDrip.Load(KatziDrip.DefaultThemeName);

        Vector2? dragStartPos = null;

        _window = new("Katzi Viewer!", 800, 600, WindowFlag.Resizable);
        _renderer = new(_window)
        {
            BlendMode = BlendMode.Blend,
            Vsync = true
        };

        AssetLoader.Load(_renderer);
        _font = AssetManager.Get<Font>("Font");

        _imageView = new(_window.Width, _window.Height, 0.75f);

        if (filePath != null)
            LoadImage(new FileStream(filePath, FileMode.Open));

        ulong lastTime = Smash.PerformanceCounter;

        FileDialogHandler.OnFileChosen += (sender, file) =>
        {
            LoadImage(new FileStream(file, FileMode.Open));
        };

        Rerender();

        bool running = true;
        while (running)
        {
            ulong currentTime = Smash.PerformanceCounter;
            double deltaTime = (double)(currentTime - lastTime) / Smash.PerformanceFrequency;
            lastTime = currentTime;

            Smash.Update();
            while (Smash.PollEvent(out IEvent? e))
            {
                switch (e)
                {
                    case QuitEvent:
                        running = false;
                        break;

                    case DropEvent dropEvent:
                        if (dropEvent.Data != null && File.Exists(dropEvent.Data))
                        {
                            LoadImage(new FileStream(dropEvent.Data, FileMode.Open));
                        }
                        break;

                    case WindowEvent windowEvent:
                        if (windowEvent.Type == EventType.WindowResized)
                        {
                            _imageView.Size = _window.Size;
                            _font.PointSize = BASE_POINT_SIZE * AspectScale;
                        }

                        if (windowEvent.Type == EventType.WindowExposed)
                            _shouldRerender = true;

                        break;
                }
            }

            if (Input.IsKeyPressed(Keycode.F11))
            {
                SDL.SetWindowFullscreen(_window.Handle, (SDL.GetWindowFlags(_window.Handle) & SDL.WindowFlags.Fullscreen) == 0);
            }

            if (Input.ScrollWheelDelta != 0)
            {
                Vector2 mouseFromCenter = Input.MousePosition - _imageView.Size / 2;

                float newZoom = _imageView.PreferredZoom * MathF.Pow(1.2f, Input.ScrollWheelDelta);
                _imageView.PreferredZoom = newZoom;

                float ratio = _imageView.PreferredZoom / _imageView.Zoom;

                _imageView.CameraPosition = _imageView.CameraPosition * ratio + mouseFromCenter * (ratio - 1);
            }

            if (Input.IsMiddleMousePressed())
                _imageView.Reset();

            if (Input.IsLeftMouseDown())
            {
                Vector2 difference = Vector2.Zero;

                if (dragStartPos.HasValue)
                {
                    difference = dragStartPos.Value - (Input.MousePosition - (_window.Size / 2) + _imageView.CameraPosition);
                    _imageView.SetCameraPositionImmediate(_imageView.CameraPosition + difference);
                }

                dragStartPos = Input.MousePosition - (_window.Size / 2) + _imageView.CameraPosition;

                if (difference != Vector2.Zero)
                    _shouldRerender = true;
            }
            else
            {
                dragStartPos = null;
            }

            if (Input.IsKeyDown(Keycode.LeftCtrl))
            {
                if (Input.IsKeyPressed(Keycode.V))
                {
                    Stream? stream = ClipboardHelper.GetImageStream();

                    if (stream != null)
                        LoadImage(stream);
                }
            }

            if (Button.UpdateButtons())
                _shouldRerender = true;

            if (Tweener.Tick(deltaTime))
                _shouldRerender = true;

            if (_shouldRerender)
            {
                _shouldRerender = false;
                Rerender();
            }

            int sleepTime = (int)(TARGET_UPDATES_PER_SECOND - deltaTime);

            if (sleepTime > 0)
                Thread.Sleep(sleepTime);
        }

        AssetManager.Dispose();
        Smash.Quit();
    }

    private static void LoadImage(Stream stream)
    {
        _imageView.Image?.Dispose();

        _imageView.Image = new(AssetManager.Get<Texture2D>("KatziLoad"), false);
        Rerender();

        using (stream)
        {
            _imageView.Image = new(new(stream, _renderer), true);
            _shouldRerender = true;
        }
    }

    private static void Rerender()
    {
        _renderer.Clear(KatziDrip.BaseColor);

        _imageView.Render(_renderer, _font);

        {
            _renderer.RenderButton(_fileDialogButton, _font);
            //_renderer.RenderString(_font, "", Vector2.Round(new(PADDING)), TextScale);
        }

        _renderer.Present();
    }
}
