using System;

namespace Bouncy_Square.src;

internal class Program
{
    static int Main()
    {
        using Game1 game = new();
        game.Run();

        return 1;
    }
}