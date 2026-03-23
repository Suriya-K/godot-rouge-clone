using System;
using Godot;

public partial class Game : Node2D
{
    private Vector2I PlayerGridPos = Vector2I.Zero;
    private Sprite2D Player;
    private EventHandler EventHandler;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        EventHandler = GetNode<EventHandler>("EventHandler");
        Player = GetNode<Sprite2D>("Player");
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        Action action = EventHandler.GetAction();

        if (action is MovementAction moveAction)
        {
            PlayerGridPos += moveAction.offset;
            Player.Position = Grids.GridToWorld(PlayerGridPos);
        }
        else if (action is EscapeAction escapeAction)
        {
            GetTree().Quit();
        }
    }
}
