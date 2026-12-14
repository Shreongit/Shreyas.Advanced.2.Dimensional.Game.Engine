namespace SA2DGE.Engine.Graphics.Tiles;

/// <summary>
/// Tracks terrain changes and notifies registered interactions.
/// </summary>
public sealed class TerrainInteractionManager
{
    private readonly List<ITerrainInteraction> _interactions = new();

    private TerrainType? _currentTerrain;

    /// <summary>
    /// Registers an object to receive terrain interaction callbacks.
    /// </summary>
    public void Register(ITerrainInteraction interaction)
    {
        ArgumentNullException.ThrowIfNull(interaction);

        if (!_interactions.Contains(interaction))
        {
            _interactions.Add(interaction);
        }
    }

    /// <summary>
    /// Removes a registered terrain interaction.
    /// </summary>
    public void Unregister(ITerrainInteraction interaction)
    {
        ArgumentNullException.ThrowIfNull(interaction);

        _interactions.Remove(interaction);
    }

    /// <summary>
    /// Updates the current terrain and dispatches transition callbacks.
    /// </summary>
    public void Update(TerrainType? newTerrain)
    {
        if (_currentTerrain == newTerrain)
        {
            if (newTerrain.HasValue)
            {
                foreach (ITerrainInteraction interaction in _interactions)
                {
                    interaction.OnTerrainStay(newTerrain.Value);
                }
            }

            return;
        }

        if (_currentTerrain.HasValue)
        {
            foreach (ITerrainInteraction interaction in _interactions)
            {
                interaction.OnTerrainExit(_currentTerrain.Value);
            }
        }

        _currentTerrain = newTerrain;

        if (_currentTerrain.HasValue)
        {
            foreach (ITerrainInteraction interaction in _interactions)
            {
                interaction.OnTerrainEnter(_currentTerrain.Value);
            }
        }
    }
}