
using SA2DGE.Engine.Graphics;
using SA2DGE.Engine.Math;
using SA2DGE.Engine.Platform.Input;

internal sealed class PlayerController
{
    private readonly SpriteAnimationController _animations;
    private readonly IPlayerMovementInput _movementInput;

    private float _worldWidth;
    private float _worldHeight;
    private readonly float _spriteWidth;
    private readonly float _spriteHeight;

    private Rectangle[] _collisionBounds = Array.Empty<Rectangle>();
    private float _moveSpeed;
    private float _terrainSpeedMultiplier = 1.0f;
    private bool _isMoving;

    public Vector2 Position { get; private set; }

    public bool IsFacingLeft { get; private set; }
    
    
    /// <summary>
    /// Gets or sets the current terrain movement speed multiplier.
    /// </summary>
    public float TerrainSpeedMultiplier
    {
        get => _terrainSpeedMultiplier;
        set
        {
            if (!float.IsFinite(value) || value < 0.0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Terrain speed multiplier must be finite and non-negative.");
            }

            _terrainSpeedMultiplier = value;
        }
    }

    public float MoveSpeed
    {
        get => _moveSpeed;
        set
        {
            if (!float.IsFinite(value) || value < 0.0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Movement speed must be finite and non-negative.");
            }

            _moveSpeed = value;
        }
    }

    public SpriteAnimation? CurrentAnimation =>
        _animations.CurrentAnimation;

    public int CurrentFrame =>
        CurrentAnimation?.CurrentFrame ?? 0;

    public PlayerController(
        SpriteAnimationController animations,
        IPlayerMovementInput movementInput,
        Vector2 initialPosition,
        float moveSpeed,
        float windowWidth,
        float windowHeight,
        float spriteWidth,
        float spriteHeight,
        float? worldWidth = null,
        float? worldHeight = null)
    {
        ArgumentNullException.ThrowIfNull(animations);
        ArgumentNullException.ThrowIfNull(movementInput);

        if (!float.IsFinite(moveSpeed) || moveSpeed < 0.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(moveSpeed));
        }

        if (!float.IsFinite(windowWidth) ||
            !float.IsFinite(windowHeight) ||
            !float.IsFinite(spriteWidth) ||
            !float.IsFinite(spriteHeight) ||
            windowWidth <= 0.0f ||
            windowHeight <= 0.0f ||
            spriteWidth <= 0.0f ||
            spriteHeight <= 0.0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(windowWidth),
                "Window and sprite dimensions must be finite and positive.");
        }

        if (windowWidth < spriteWidth ||
            windowHeight < spriteHeight)
        {
            throw new ArgumentException(
                "The sprite must fit inside the game window.");
        }

        if (!float.IsFinite(initialPosition.X) ||
            !float.IsFinite(initialPosition.Y))
        {
            throw new ArgumentOutOfRangeException(nameof(initialPosition));
        }
        
        float effectiveWorldWidth = worldWidth ?? windowWidth;
        float effectiveWorldHeight = worldHeight ?? windowHeight;

        if (!float.IsFinite(effectiveWorldWidth) ||
            !float.IsFinite(effectiveWorldHeight) ||
            effectiveWorldWidth < spriteWidth ||
            effectiveWorldHeight < spriteHeight)
        {
            throw new ArgumentOutOfRangeException(
                nameof(worldWidth),
                "World dimensions must be finite and large enough for the player.");
        }

        _animations = animations;
        _movementInput = movementInput;
        _moveSpeed = moveSpeed;

        _worldWidth = effectiveWorldWidth;
        _worldHeight = effectiveWorldHeight;
        _spriteWidth = spriteWidth;
        _spriteHeight = spriteHeight;

        Position = initialPosition;
        IsFacingLeft = false;

        ClampToWorld();
    }

    /// <summary>
    /// Sets the static rectangular collision obstacles used by this player.
    /// The supplied rectangles are copied so later collection changes
    /// do not silently change the controller's collision configuration.
    /// </summary>
    public void SetCollisionBounds(
        IEnumerable<Rectangle> collisionBounds)
    {
        ArgumentNullException.ThrowIfNull(collisionBounds);

        Rectangle[] bounds = collisionBounds.ToArray();

        foreach (Rectangle bound in bounds)
        {
            if (!float.IsFinite(bound.X) ||
                !float.IsFinite(bound.Y) ||
                !float.IsFinite(bound.Width) ||
                !float.IsFinite(bound.Height))
            {
                throw new ArgumentException(
                    "Collision bounds must contain finite values.",
                    nameof(collisionBounds));
            }
        }

        _collisionBounds = bounds;
    }
    
    
    /// <summary>
    /// Adds collision obstacles without removing existing ones.
    /// </summary>
    public void AddCollisionBounds(
        IEnumerable<Rectangle> collisionBounds)
    {
        ArgumentNullException.ThrowIfNull(collisionBounds);

        Rectangle[] additionalBounds = collisionBounds.ToArray();

        foreach (Rectangle bound in additionalBounds)
        {
            if (!float.IsFinite(bound.X) ||
                !float.IsFinite(bound.Y) ||
                !float.IsFinite(bound.Width) ||
                !float.IsFinite(bound.Height))
            {
                throw new ArgumentException(
                    "Collision bounds must contain finite values.",
                    nameof(collisionBounds));
            }
        }

        _collisionBounds = _collisionBounds
            .Concat(additionalBounds)
            .ToArray();
    }

    public void Update(float deltaTime)
    {
        if (!float.IsFinite(deltaTime) || deltaTime < 0.0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(deltaTime),
                "Delta time must be finite and non-negative.");
        }

        Vector2 movement = _movementInput.GetMovementDirection();

        float moveX = movement.X;
        float moveY = movement.Y;

        bool moving = moveX != 0.0f || moveY != 0.0f;

        if (moving)
        {
            float length = MathF.Sqrt(
                moveX * moveX + moveY * moveY);

            if (length > 0.0f && float.IsFinite(length))
            {
                moveX /= length;
                moveY /= length;

                
                
                float effectiveMoveSpeed =
                    _moveSpeed * _terrainSpeedMultiplier;

                float deltaX = moveX * effectiveMoveSpeed * deltaTime;
                float deltaY = moveY * effectiveMoveSpeed * deltaTime;
                
                // Resolve each axis independently to allow wall sliding.
                MoveHorizontally(deltaX);
                MoveVertically(deltaY);

                if (moveX < 0.0f)
                {
                    IsFacingLeft = true;
                }
                else if (moveX > 0.0f)
                {
                    IsFacingLeft = false;
                }
            }
        }

        ClampToWorld();

        if (moving != _isMoving)
        {
            _isMoving = moving;
            _animations.Play(moving ? "Walk" : "Idle");
        }

        _animations.Update(deltaTime);
    }

    private void MoveHorizontally(float amount)
    {
        if (amount == 0.0f)
        {
            return;
        }

        float halfWidth = _spriteWidth / 2.0f;
        float halfHeight = _spriteHeight / 2.0f;

        float currentLeft = Position.X - halfWidth;
        float currentRight = Position.X + halfWidth;
        float currentTop = Position.Y - halfHeight;
        float currentBottom = Position.Y + halfHeight;

        float targetX = Position.X + amount;

        foreach (Rectangle obstacle in _collisionBounds)
        {
            bool overlapsVertically =
                currentBottom > obstacle.Top &&
                currentTop < obstacle.Bottom;

            if (!overlapsVertically)
            {
                continue;
            }

            if (amount > 0.0f &&
                currentRight <= obstacle.Left &&
                targetX + halfWidth > obstacle.Left)
            {
                targetX = MathF.Min(
                    targetX,
                    obstacle.Left - halfWidth);
            }
            else if (amount < 0.0f &&
                     currentLeft >= obstacle.Right &&
                     targetX - halfWidth < obstacle.Right)
            {
                targetX = MathF.Max(
                    targetX,
                    obstacle.Right + halfWidth);
            }
        }

        Position = new Vector2(targetX, Position.Y);
    }

    private void MoveVertically(float amount)
    {
        if (amount == 0.0f)
        {
            return;
        }

        float halfWidth = _spriteWidth / 2.0f;
        float halfHeight = _spriteHeight / 2.0f;

        float currentLeft = Position.X - halfWidth;
        float currentRight = Position.X + halfWidth;
        float currentTop = Position.Y - halfHeight;
        float currentBottom = Position.Y + halfHeight;

        float targetY = Position.Y + amount;

        foreach (Rectangle obstacle in _collisionBounds)
        {
            bool overlapsHorizontally =
                currentRight > obstacle.Left &&
                currentLeft < obstacle.Right;

            if (!overlapsHorizontally)
            {
                continue;
            }

            if (amount > 0.0f &&
                currentBottom <= obstacle.Top &&
                targetY + halfHeight > obstacle.Top)
            {
                targetY = MathF.Min(
                    targetY,
                    obstacle.Top - halfHeight);
            }
            else if (amount < 0.0f &&
                     currentTop >= obstacle.Bottom &&
                     targetY - halfHeight < obstacle.Bottom)
            {
                targetY = MathF.Max(
                    targetY,
                    obstacle.Bottom + halfHeight);
            }
        }

        Position = new Vector2(Position.X, targetY);
    }
    
    public void SetWorldBounds(float width, float height)
    {
        if (!float.IsFinite(width) ||
            !float.IsFinite(height) ||
            width <= 0.0f ||
            height <= 0.0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(width),
                "World dimensions must be finite and positive.");
        }

        if (width < _spriteWidth || height < _spriteHeight)
        {
            throw new ArgumentException(
                "The world must be large enough to contain the player.");
        }

        _worldWidth = width;
        _worldHeight = height;

        ClampToWorld();
    }

// Retained for compatibility with existing callers and tests.
    public void ResizeWindow(float width, float height)
    {
        if (!float.IsFinite(width) ||
            !float.IsFinite(height) ||
            width <= 0.0f ||
            height <= 0.0f ||
            width < _spriteWidth ||
            height < _spriteHeight)
        {
            return;
        }

        SetWorldBounds(width, height);
    }
    
    private void ClampToWorld()
    {
        float halfWidth = _spriteWidth / 2.0f;
        float halfHeight = _spriteHeight / 2.0f;

        float minX = halfWidth;
        float maxX = _worldWidth - halfWidth;
        float minY = halfHeight;
        float maxY = _worldHeight - halfHeight;

        Position = new Vector2(
            Math.Clamp(Position.X, minX, maxX),
            Math.Clamp(Position.Y, minY, maxY));
    }

}
