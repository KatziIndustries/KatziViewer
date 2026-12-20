using System.Numerics;
using Katzi.Drip;
using SmashFramework;

public static class RendererExtensions
{
    public static void RenderButton(this Renderer renderer, Button button, Font font)
    {
        {
            renderer.RenderFilledRectangle(button.Rectangle, KatziDrip.LightColor);

            Color color = button.IsHovered ? KatziDrip.PrimaryAccentColor : KatziDrip.VeryLightColor;

            if (button.ActiveCondition != null && button.ActiveCondition.Invoke() == false)
                color = Color.Red;

            renderer.RenderRectangle(button.Rectangle, color);
        }

        Vector2 iconSize = font.MeasureString(button.Icon, Program.TextScale);
        renderer.RenderString(font, button.Icon, button.Rectangle.Position + button.Rectangle.Size / 2 - iconSize / 2, Program.TextScale);
    }
}
