using System;
using Godot;

public partial class Entity : Sprite2D
{
    private Vector2I _gridPosition;
    public Vector2I GridPosition
    {
        get => _gridPosition;
        set
        {
            _gridPosition = value;
            Position = Grids.GridToWorld(_gridPosition);
        }
    }

    public Entity(Vector2I startPos, EntityDefinition entityDefinition)
    {
        this.Centered = false;
        this.GridPosition = startPos;
        this.Texture = entityDefinition.Texture;
        this.Modulate = entityDefinition.Color;
    }

    public void Move(Vector2I moveDirection)
    {
        this.GridPosition += moveDirection;
    }
}
