using Godot;

[GlobalClass]
public partial class EntityDefinition : Resource
{
    [ExportCategory("Visuals")]
    [Export]
    public AtlasTexture Texture;

    [Export(PropertyHint.ColorNoAlpha)]
    public Color Color = Colors.White;
}
