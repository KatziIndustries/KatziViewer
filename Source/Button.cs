using System.Collections;
using System.Numerics;
using SmashFramework;

public class Button
{
    private static List<Button> _buttons = [];

    private readonly Rectangle _baseRectangle;

    public Rectangle Rectangle => new((_baseRectangle.Position + new Vector2(10)) * Program.AspectScale,
                                      (_baseRectangle.Size + new Vector2(20)) * Program.AspectScale);
    public Action OnClick;
    public Func<bool>? ActiveCondition;

    public string Icon;

    private bool _previousHoverState = false;
    public bool IsHovered => Rectangle.IsPositionInRectangle(Input.MousePosition);

    private bool _previousActiveConditionState = true;

    public Button(Rectangle rectangle, string icon, Action onClick, Func<bool>? activeCondition = null)
    {
        _baseRectangle = rectangle;
        Icon = icon;
        OnClick = onClick;
        ActiveCondition = activeCondition;

        _buttons.Add(this);
    }

    public bool Update()
    {
        if (IsHovered && Input.IsLeftMousePressed())
        {
            if ((ActiveCondition != null && ActiveCondition.Invoke() == true) || ActiveCondition == null)
            {
                OnClick?.Invoke();
            }
        }

        bool needsRedraw = false;

        if (_previousHoverState != IsHovered)
        {
            _previousHoverState = IsHovered;
            needsRedraw = true;
        }

        if (ActiveCondition != null)
        {
            bool active = ActiveCondition.Invoke();

            if (_previousActiveConditionState != active)
            {
                _previousActiveConditionState = active;
                needsRedraw = true;
            }
        }

        return needsRedraw;
    }

    public static bool UpdateButtons()
    {
        bool needsRedraw = false;

        foreach (Button button in _buttons)
            if (button.Update())
                needsRedraw = true;

        return needsRedraw;
    }
}
