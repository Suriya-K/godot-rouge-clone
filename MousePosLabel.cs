using System;
using Godot;

public partial class MousePosLabel : Label
{
    [Export]
    public Vector2 offset = new Vector2(20, 10);

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        GD.Print(GlobalPosition);
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        Vector2I gridPos = Grids.WorldToGrid((Vector2I)GetViewport().GetMousePosition());
        this.Position = GetViewport().GetMousePosition() + offset;
        this.Text = string.Format("POS: ({0},{1})", gridPos.X, gridPos.Y);
    }
}
