namespace SA2DGE.Engine.Graphics.Tiles;

/// <summary>
/// Defines gameplay properties associated with a terrain type.
/// </summary>
public sealed class TerrainProperties
{
    /// <summary>
    /// Gets the movement speed multiplier.
    /// </summary>
    public float MovementSpeedMultiplier { get; }

    /// <summary>
    /// Gets whether this terrain prevents player movement.
    /// </summary>
    public bool BlocksMovement { get; }

    public TerrainProperties(
        float movementSpeedMultiplier = 1.0f,
        bool blocksMovement = false)
    {
        if (!float.IsFinite(movementSpeedMultiplier) ||
            movementSpeedMultiplier < 0.0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(movementSpeedMultiplier));
        }

        MovementSpeedMultiplier = movementSpeedMultiplier;
        BlocksMovement = blocksMovement;
    }
}