using System;
using Godot;

public partial class Grids : Object
{
    public static readonly Vector2I TILE_SIZE = new Vector2I(16, 16);

    public static Vector2I GridToWorld(Vector2I GridPos)
    {
        Vector2I WorldPos = GridPos * TILE_SIZE;
        return WorldPos;
    }

    public static Vector2I WorldTOGrid(Vector2I WorldPos)
    {
        Vector2I GridPos = WorldPos / TILE_SIZE;
        return GridPos;
    }
}
