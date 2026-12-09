namespace SA2DGE.Engine.Graphics.Tiles;

/// <summary>
/// Defines the terrain category represented by a tile.
/// </summary>
public enum TerrainType
{
    /// <summary>
    /// Normal walkable ground.
    /// </summary>
    Ground,

    /// <summary>
    /// Solid terrain that blocks movement.
    /// </summary>
    Wall,

    /// <summary>
    /// Water terrain.
    /// </summary>
    Water,

    /// <summary>
    /// Decorative terrain with no gameplay effect by default.
    /// </summary>
    Decoration
}