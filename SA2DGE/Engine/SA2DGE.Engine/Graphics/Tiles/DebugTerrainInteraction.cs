namespace SA2DGE.Engine.Graphics.Tiles;

/// <summary>
/// Debug implementation used to verify terrain callbacks.
/// </summary>
public sealed class DebugTerrainInteraction : ITerrainInteraction
{
    public void OnTerrainEnter(TerrainType terrainType)
    {
        Console.WriteLine($"Entered terrain: {terrainType}");
    }

    public void OnTerrainStay(TerrainType terrainType)
    {
        Console.WriteLine($"Staying on terrain: {terrainType}");
    }

    public void OnTerrainExit(TerrainType terrainType)
    {
        Console.WriteLine($"Exited terrain: {terrainType}");
    }
    
    public static void RunTest()
    {
        TerrainInteractionManager manager = new();

        DebugTerrainInteraction interaction = new();
        manager.Register(interaction);

        Console.WriteLine("--- Terrain Interaction Test ---");

        manager.Update(TerrainType.Ground);
        manager.Update(TerrainType.Ground);
        manager.Update(TerrainType.Water);
        manager.Update(null);
    }

}