public class Shape
{
    private string _color;

    public Shape(string color)
    {
        _color = color;
    }

    public string GetColor()
    {
        return _color;
    }

    public void SetColor(string color)
    {
        _color = color;
    }

    // Each kind of shape works out its area differently, so the derived
    // classes override this. A plain Shape has no size, so its area is 0.
    public virtual double GetArea()
    {
        return 0;
    }
}
