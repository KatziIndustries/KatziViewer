using System.Runtime.InteropServices;
using SDL3;
using SmashFramework;

public static class FileDialogHandler
{
    public static bool Opened { get; private set; } = false;

    public static event EventHandler<string>? OnFileChosen;

    private static readonly SDL.DialogFileFilter[] _filters = [
        new("All supported", "webp;png;jpg;jpeg;gif;avif;bmp;ppm;pgm;pbm;pnm;tiff;qoi;ico"),
        new("WebP", "webp"),
        new("PNG", "png"),
        new("JPEG", "jpg;jpeg"),
        new("GIF", "gif"),
        new("AV1", "avif"),
        new("BMP", "bmp"),
        new("TIFF", "tiff"),
        new("QOI", "qoi"),
        new("ICO", ".ico"),
        new("Netpbm", "ppm;pgm;pbm;pnm"),
    ];

    public static void OpenFile(Window window)
    {
        if (Opened)
            return;

        SDL.ShowOpenFileDialog(OnDialogFileCallback, 0, window.Handle, _filters, _filters.Length, null, false);
        Opened = true;
    }

    private static void OnDialogFileCallback(nint userdataPtr, nint fileListPtr, int filter)
    {
        string[]? fileList = SDL.PointerToStringArray(fileListPtr);

        if (fileList != null && fileList.Length > 0)
            OnFileChosen?.Invoke(null, fileList[0]);

        Opened = false;
    }
}
