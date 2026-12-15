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
        var io = SDL.IOFromConstMem(data, size);

        //SDL.Free(data);

        Stream stream = SDL.AsStream(io);
        using StreamReader reader = new(stream);

        switch (mime)
        {
            case "text/uri-list":
                Uri uri = new(reader.ReadToEnd());
                stream.Dispose();
                return new FileStream(uri.AbsolutePath, FileMode.Open);

            case var name when name.StartsWith("image"):
                return stream;

            default:
                return null;


        }
    }
}
