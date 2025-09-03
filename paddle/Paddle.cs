using Godot;

public partial class Paddle : Area2D
{
    [Export] float speed = 400;
    private const float MARGIN = 50;
    public override void _Process(double delta)
    {
        Move(delta);
    }
    


    private void Move(double delta)
    {
        if (Input.IsActionPressed("right"))
        {
            Position += new Vector2(speed * (float)delta, 0);
        }
        else if (Input.IsActionPressed("left"))
        {
            Position -= new Vector2(speed * (float)delta, 0);
        }
        Rect2 viewport = GetViewportRect();
        if (Position.X <= viewport.Position.X + MARGIN)
        {
            Position = new Vector2(viewport.Position.X + MARGIN, Position.Y);
        }
        else if (Position.X >= viewport.End.X - MARGIN)
        {
            Position = new Vector2(viewport.End.X - MARGIN, Position.Y);
        }
    }

}