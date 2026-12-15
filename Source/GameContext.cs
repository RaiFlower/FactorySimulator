using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Source.AssetSystem;
using Source.InputSystem;
using Source.RegistrySystem;
using Source.RenderSystem;
using Source.SceneSystem;
using Source.SceneSystem.Scenes.Level;

namespace Source;

public class GameContext
{
    public GraphicsDeviceManager Graphics;
    public SpriteBatch SpriteBatch;
    public ContentManager ContentManager;

    public InputManager InputManager;
    public RegistryManager RegistryManager;
    public SceneManager SceneManager;
    public RenderManager RenderManager;
    public AssetManager AssetManager;

    public float Time;
    public float DeltaTime;

    public Vector2 ViewportSize => new Vector2(
        Graphics.GraphicsDevice.Viewport.Width,
        Graphics.GraphicsDevice.Viewport.Height
        );
}