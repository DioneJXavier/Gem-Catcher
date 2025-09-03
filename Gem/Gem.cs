using Godot;

public partial class Gem : Area2D
{
    [Export] private float fallVelocity = 80;
    [Signal] public delegate void OnCollectedEventHandler();
    [Signal] public delegate void OnGameOverEventHandler();
    public override void _Ready()
    {
        AreaEntered += Collected;
    }

    public override void _Process(double delta)
    {
        Position += new Vector2(0, fallVelocity * (float)delta);
        LostGem();
    }

    public void LostGem()
    {
        Rect2 viewport = GetViewportRect();
        if (Position.Y >= viewport.End.Y)
        {
            EmitSignal(SignalName.OnGameOver);
            SetProcess(false);
        }
    }


    public void Collected(Area2D area)
    {
        EmitSignal(SignalName.OnCollected);
        QueueFree();
    }
}