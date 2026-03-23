using System;
using Godot;

public partial class Game : Node2D
{
    private Entity Player;
    private EventHandler EventHandler;
    private Node2D Entities;

    private EntityDefinition EntityDefinition = GD.Load<EntityDefinition>(
        "res://resources/entities/EntityDefinition.tres"
    );

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        Entities = GetNode<Node2D>("Entities");
        EventHandler = GetNode<EventHandler>("EventHandler");
        Vector2I playerStartPos = Grids.WorldToGrid((Vector2I)GetViewportRect().Size.Floor() / 2);
        Player = new Entity(playerStartPos, EntityDefinition);
        Entities.AddChild(Player);
        Entity Npc = new Entity(playerStartPos + Vector2I.Right, EntityDefinition);
        Npc.Modulate = Colors.OrangeRed;
        Entities.AddChild(Npc);
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        Action action = EventHandler.GetAction();

        if (action is MovementAction moveAction)
        {
            Player.Move(moveAction.MoveDirection);
        }
        else if (action is EscapeAction escapeAction)
        {
            GetTree().Quit();
        }
    }
}
