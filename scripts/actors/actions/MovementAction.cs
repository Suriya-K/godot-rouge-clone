using System;
using Godot;

public partial class MovementAction : Action
{
    public Vector2I MoveDirection;

    public MovementAction(short dx, short dy)
    {
        MoveDirection = new Vector2I(dx, dy);
    }
}
