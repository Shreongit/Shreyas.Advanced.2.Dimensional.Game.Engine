namespace SA2DGE.Engine.Graphics.Tiles;

/// <summary>
/// Defines an object that can respond to terrain interactions.
/// </summary>
public interface ITerrainInteraction
{
    /// <summary>
    /// Called when the object enters a terrain type.
    /// </summary>
    void OnTerrainEnter(TerrainType terrainType);

    /// <summary>
    /// Called while the object remains on a terrain type.
    /// </summary>
    void OnTerrainStay(TerrainType terrainType);

    /// <summary>
    /// Called when the object leaves a terrain type.
    /// </summary>
    void OnTerrainExit(TerrainType terrainType);
}