using Microsoft.Xna.Framework;

namespace Bouncy_Square.src;

public interface IEntity
{
    static int NextId { get; set; }
    string Tag { get; }

    Vector2 Position { get; set;}

    Vector2 LastPosition { get; set; }

    Vector2 Direction { get; set; }

    float MoveSpeed { get; }

    void Draw();

    // int OffScreen();
}