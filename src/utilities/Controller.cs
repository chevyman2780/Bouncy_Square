using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Bouncy_Square.src;

internal class Controller
{
    private KeyboardState _previousState = Keyboard.GetState();
    private KeyboardState _currentState = Keyboard.GetState();
    public bool ReadInput(Keys key)
    {
        _currentState = Keyboard.GetState();

        if (_currentState.IsKeyDown(key) && _previousState.IsKeyUp(key))
        {
            _previousState = _currentState;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool ReadMoveInput(Keys key)
    {
        _currentState = Keyboard.GetState();

        if (_currentState.IsKeyDown(key))
        {
            return true;
        } 
        else
        {
            return false;
        }
    }
}