using Godot;

public partial class GameManager : Node2D
{
    private static readonly AudioStream EXPLOSION_STREAM = GD.Load<AudioStream>("res://Sounds/explode.wav");
    private const float MARGIN = 50;
    [Export] private PackedScene GEM_PACKED;
    private Label gemsLabel;
    private int gemsPoints;

    [Export] AudioStreamPlayer music;

    [Export] AudioStreamPlayer2D effects;

    [Export] Timer timerSpawn;

    public override void _Ready()
    {
        gemsLabel = GetNode<Label>("%Money");
        timerSpawn.Timeout += SpawnGem;
    }

    public void SpawnGem()
    {
        Rect2 viewport = GetViewportRect();
        Gem gem = GEM_PACKED.Instantiate<Gem>();
        gem.OnCollected += GemCollected;
        gem.OnGameOver += GameOver;
        float RandPos = (float)GD.RandRange(viewport.Position.X + MARGIN, viewport.End.X - MARGIN);
        AddChild(gem);
        gem.Position = new Vector2(RandPos, -100);
    }

    public void GemCollected()
    {
        GD.Print("Collected +1");
        gemsPoints++;
        gemsLabel.Text = $"{gemsPoints:0000}";
        effects.Play();
    }

    public void GameOver()
    {
        effects.Stream = EXPLOSION_STREAM;
        effects.Play();
        foreach (Node node in GetChildren())
        {
            node.SetProcess(false);
        }
        timerSpawn.Stop();
    }
}