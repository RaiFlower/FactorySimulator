using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Source.InputSystem;

public class InputManager : Manager
{
    public InputManager(GameContext context) : base(context)
    {
        _currentKeyState = Keyboard.GetState();
        _currentMouseState = Mouse.GetState();
    }

    private KeyboardState _previousKeyState;
    private MouseState _previousMouseState;

    private KeyboardState _currentKeyState;
    private MouseState _currentMouseState;

    public Vector2 MousePosition { get; private set; }
    public int ScrollDelta { get; private set; }

    public override void Update()
    {
        base.Update();

        _previousKeyState = _currentKeyState;
        _currentKeyState = Keyboard.GetState();

        _previousMouseState = _currentMouseState;
        _currentMouseState = Mouse.GetState();

        MousePosition = new(_currentMouseState.Position.X, _currentMouseState.Position.Y);
        ScrollDelta = _currentMouseState.ScrollWheelValue - _previousMouseState.ScrollWheelValue;
    }

    public bool IsKeyPressed(Keys key) => _currentKeyState.IsKeyDown(key);
    public bool WasKeyJustPressed(Keys key) => _currentKeyState.IsKeyDown(key) && !_previousKeyState.IsKeyDown(key);
    public bool WasKeyJustReleased(Keys key) => !_currentKeyState.IsKeyDown(key) && _previousKeyState.IsKeyDown(key);

    public enum MouseButtons
    {
        Left,
        Middle,
        Right
    }

    public bool IsMouseButtonPressed(MouseButtons button) => button switch
    {
        MouseButtons.Left => _currentMouseState.LeftButton == ButtonState.Pressed,
        MouseButtons.Middle => _currentMouseState.MiddleButton == ButtonState.Pressed,
        MouseButtons.Right => _currentMouseState.RightButton == ButtonState.Pressed,
        _ => throw new InvalidEnumArgumentException()
    };

    public bool WasMouseButtonPressed(MouseButtons button) => button switch
    {
        MouseButtons.Left => _currentMouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released,
        MouseButtons.Middle => _currentMouseState.MiddleButton == ButtonState.Pressed && _previousMouseState.MiddleButton == ButtonState.Released,
        MouseButtons.Right => _currentMouseState.RightButton == ButtonState.Pressed && _previousMouseState.MiddleButton == ButtonState.Released,
        _ => throw new InvalidEnumArgumentException()
    };
    
    public bool WasMouseButtonReleased(MouseButtons button) => button switch
    {
        MouseButtons.Left => _currentMouseState.LeftButton == ButtonState.Released && _previousMouseState.LeftButton == ButtonState.Pressed,
        MouseButtons.Middle => _currentMouseState.MiddleButton == ButtonState.Released && _previousMouseState.MiddleButton == ButtonState.Pressed,
        MouseButtons.Right => _currentMouseState.RightButton == ButtonState.Released && _previousMouseState.MiddleButton == ButtonState.Pressed,
        _ => throw new InvalidEnumArgumentException()
    };
}