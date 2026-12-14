public static class Tweener
{
    private static readonly List<ITween> _tickers = [];
    public static void Register(ITween ticker) => _tickers.Add(ticker);

    public static bool Tick(double dt)
    {
        bool requireRedraw = false;

        foreach (var ticker in _tickers)
            if (ticker.Tween(dt))
                requireRedraw = true;

        return requireRedraw;
    }
}
