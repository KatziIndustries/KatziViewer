using System.Runtime.InteropServices;
using SDL3;

public static class ClipboardHelper
{
    public static Stream? GetImageStream()
    {
        string[]? availableMimeTypes = SDL.GetClipboardMimeTypes(out _);

        if (availableMimeTypes == null)
            return null;

        string[] wanteds = ["text/uri-list", "image/webp", "image/png", "image/jpeg", "image/avif", "image/bmp"];

        string? mime = availableMimeTypes.FirstOrDefault(wanteds.Contains);
        if (mime == null)
            return null;

        nint data = SDL.GetClipboardData(mime, out nuint size);

        byte[] bytes;
        try
        {
            bytes = new byte[size];
            Marshal.Copy(data, bytes, 0, (int)size);
        }
        finally
        {
            SDL.Free(data);
        }

        if (mime == "text/uri-list")
        {
            string text = System.Text.Encoding.UTF8.GetString(bytes);

            string? line = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(l => !l.StartsWith('#'));

            if (line == null || !Uri.TryCreate(line, UriKind.Absolute, out Uri? uri) || !uri.IsFile)
                return null;

            return File.Exists(uri.LocalPath) ? new FileStream(uri.LocalPath, FileMode.Open, FileAccess.Read) : null;
        }

        return mime.StartsWith("image/") ? new MemoryStream(bytes) : null;
    }
}
