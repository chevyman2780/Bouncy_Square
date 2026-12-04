
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Drawing;
using System.IO;
using System.Numerics;

namespace Bouncy_Square.src;

internal class AssetManager {
    private GraphicsDeviceManager _graphicsDeviceManager;
    private GraphicsDevice _graphicsDevice;

    public SpriteBatch Batch;

    public AssetManager(GraphicsDeviceManager graphicsDeviceManager, GraphicsDevice graphicsDevice) {
        _graphicsDeviceManager = graphicsDeviceManager;
        _graphicsDevice = graphicsDevice;
    }

    public Texture2D LoadSprite(string name) {
        string filePath = $"assets/images/{name}.png";

        if (!File.Exists(filePath)) {
            throw new FileNotFoundException($"File path does not exist! @{filePath}");
        }
        else {
            using FileStream stream = File.OpenRead(filePath);

            Texture2D texture = Texture2D.FromStream(_graphicsDevice, stream);

            return texture;
        }
    }

    public SpriteBatch MakeBatch()
    {
        return Batch = new(_graphicsDevice);
    }
}