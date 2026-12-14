using System.Reflection;
using Katzi.Framework;

public static class AssetLoader
{
    public static void Load(Renderer renderer)
    {
        Assembly assembly = typeof(AssetLoader).Assembly;
        foreach (string name in assembly.GetManifestResourceNames())
        {
            using Stream embeddedStream = assembly.GetManifestResourceStream(name)!;

            if (name.EndsWith(".ttf"))
                AssetManager.LoadFont("Font", embeddedStream, renderer);

            if (name.EndsWith(".webp"))
                AssetManager.LoadTexture("KatziLoad", embeddedStream, renderer);
        }
    }
}
