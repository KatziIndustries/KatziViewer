using System.Numerics;
using Katzi.Drip;
using SmashFramework;

public static class RendererExtensions
{
    public static void RenderButton(this Renderer renderer, Button button, Font font)
    {
        bool active = button.ActiveCondition != null && button.ActiveCondition.Invoke() == true;

        {
            renderer.RenderFilledRectangle(button.Rectangle, KatziDrip.LightColor);

            Color color = button.IsHovered ? KatziDrip.PrimaryAccentColor : KatziDrip.VeryLightColor;

            if (!active)
                color = Color.Red;

            renderer.RenderRectangle(button.Rectangle, color);
        }

        float iconScale = Program.TextScale * 0.8f;
        Vector2 iconSize = font.MeasureString(button.Icon, iconScale);

        Color iconColor = active ? Color.White : Color.Gray;
        renderer.RenderString(font, button.Icon, button.Rectangle.Position + button.Rectangle.Size / 2 - iconSize / 2, iconColor, iconScale);
    }
}
