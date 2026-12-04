
using System.Security.Principal;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Bouncy_Square.src;

internal class Game1 : Game
{
    private GraphicsDeviceManager _graphicsDeviceManager;
    private GraphicsDevice _graphicsDevice;

    private AssetManager _assetManager;

    private Scene _scene;

    public Game1()
    {
        _graphicsDeviceManager = new(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
            IsFullScreen = false,
            SynchronizeWithVerticalRetrace = true
        };
    }

    protected override void Initialize()
    {
        _graphicsDevice = GraphicsDevice;

        _assetManager = new(_graphicsDeviceManager, GraphicsDevice);

        _scene = new(_assetManager);

        _assetManager.MakeBatch();

        Window.AllowUserResizing = true;
        Window.ClientSizeChanged += OnClientSizeChanged;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        base.LoadContent();
    }

    protected override void UnloadContent()
    {
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        double deltaTime = gameTime.ElapsedGameTime.TotalSeconds;

        _scene.Update(deltaTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _graphicsDevice.Clear(Color.CornflowerBlue);

        _scene.Draw();
        base.Draw(gameTime);
    }

    private void OnClientSizeChanged(object sender, EventArgs e)
    {
        int newWidth = Window.ClientBounds.Width;
        int newHeight = Window.ClientBounds.Height;

        if (newWidth == 0 || newHeight == 0) return;

        _graphicsDeviceManager.PreferredBackBufferWidth = newWidth;
        _graphicsDeviceManager.PreferredBackBufferHeight = newHeight;

        Rectangle window = Window.ClientBounds;
        _scene.Window = window;
    }
}