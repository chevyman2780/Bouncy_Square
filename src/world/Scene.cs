using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Bouncy_Square.src;

internal class Scene {
    private AssetManager _assetManager;
    private Controller _controller;

    private Player _player;

    private List<IEntity> _renderQueue;

    public Rectangle Window;

    public Scene(AssetManager assetManager) {
        _assetManager = assetManager;

        _controller = new();

        _player = new(_assetManager, _controller);

        _renderQueue = [];
    }

    public void Update(double deltaTime) {
        _player.Update(deltaTime, _renderQueue, Window);
    }

    public void Draw() {
        _assetManager.Batch.Begin();
        foreach (var IEntity in _renderQueue) {
            IEntity.Draw();
        }
        _assetManager.Batch.End();

        _renderQueue.Clear();
    }
}