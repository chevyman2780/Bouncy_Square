using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;

namespace Bouncy_Square.src;

internal class Player : IEntity
{
    private readonly AssetManager _assetManager;
    private readonly Controller _controller;

    public int Id { get; }
    public string Tag => "Player";

    public float MoveSpeed => 300;

    public Vector2 Position { get; set; }
    public Vector2 LastPosition { get; set; }
    public Vector2 Direction { get; set; }

    private Texture2D _playerTexture;
    private readonly int _playerWidth;
    private readonly int _playerHeight;

    public Player(AssetManager assetManager, Controller controller) {
        _assetManager = assetManager;
        _controller = controller;
        
        _playerTexture = _assetManager.LoadSprite(Tag);
        _playerWidth = _playerTexture.Width;
        _playerHeight = _playerTexture.Height;

        Id = IEntity.NextId += 1;
    }

    public void Update(double deltaTime, List<IEntity> _renderQueue, Rectangle window) {
        Move(deltaTime);
        CheckBorders(window);

        _renderQueue.Add(this);
    }

    private void Move(double deltaTime) {
        Direction = Vector2.Zero;

        if (_controller.ReadMoveInput(Keys.D)) Direction += new Vector2(1, 0);
        if (_controller.ReadMoveInput(Keys.A)) Direction += new Vector2(-1, 0);
        if (_controller.ReadMoveInput(Keys.S)) Direction += new Vector2(0, 1);
        if (_controller.ReadMoveInput(Keys.W)) Direction += new Vector2(0, -1);

        if (Direction != Vector2.Zero) { Direction = Vector2.Normalize(Direction); }

        Position += Direction * (float)deltaTime * MoveSpeed;
    }

    public void CheckBorders(Rectangle window)
    {
        float offsetX = window.Width - _playerWidth;
        float offsetY = window.Height - _playerHeight;

        float newX = Math.Clamp(Position.X, 0, offsetX);
        float newY = Math.Clamp(Position.Y, 0 , offsetY);

        Position = new Vector2(newX, newY);
    }

    public void Draw() {
        _assetManager.Batch.Draw(_playerTexture, Position, Color.White);
    }

    // public int OffScreen(Rectangle window)
    // {
    //     Rectangle rect = new(Position.X, Position.Y, _playerWidth, _playerHeight);

    //     if (!rect.IntersectsWith(Window))
    //     {
    //         return Id;
    //     }
    //     else
    //     {
    //         return;
    //     }
    // }
}