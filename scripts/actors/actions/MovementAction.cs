using System;
using Godot;

public partial class MovementAction : Action
{
    public Vector2I offset;

    public MovementAction(short dx, short dy)
    {
        offset = new Vector2I(dx, dy);
    }
}
