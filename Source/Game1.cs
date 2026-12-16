using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Source;
using Source.InputSystem;

namespace FactorySimulator;

public class Game1 : Game
{
    private GameContext _gameContext = new();

    public Game1()
    {
        _gameContext.Graphics = new GraphicsDeviceManager(this);

        Content.RootDirectory = "Content";
        _gameContext.ContentManager = Content;

        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _gameContext.Graphics.IsFullScreen = false;
        _gameContext.Graphics.PreferredBackBufferWidth = 1280;
        _gameContext.Graphics.PreferredBackBufferHeight = 720;
        _gameContext.Graphics.ApplyChanges();

        _gameContext.InputManager = new(_gameContext);
        _gameContext.RegistryManager = new(_gameContext);
        _gameContext.SceneManager = new(_gameContext);
        _gameContext.RenderManager = new(_gameContext);
        _gameContext.AssetManager = new(_gameContext);

        _gameContext.RegistryManager.LoadRegistries();
        _gameContext.AssetManager.RegisterAssets();

        _gameContext.RegistryManager.ResolveReferences();

        _gameContext.SceneManager.SetActiveScene("base:level");

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _gameContext.SpriteBatch = new SpriteBatch(GraphicsDevice);

        _gameContext.AssetManager.LoadAsssets();
    }

    protected override void Update(GameTime gameTime)
    {
        _gameContext.Time = (float)gameTime.TotalGameTime.TotalSeconds;
        _gameContext.DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _gameContext.InputManager.Update();

        if (_gameContext.InputManager.WasKeyJustPressed(Keys.Escape)) Exit();

        _gameContext.SceneManager.ActiveScene.Update();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _gameContext.SpriteBatch.Begin();
        _gameContext.SceneManager.ActiveScene.Draw();
        _gameContext.SpriteBatch.End();

        base.Draw(gameTime);
    }
}
