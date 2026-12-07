using CSC360OUT_OF_BOUNDS.Controllers;
using CSC360OUT_OF_BOUNDS.Views;

namespace CSC360OUT_OF_BOUNDS;

class Program
{
    static void Main(string[] args)
    {
        var view = new GameView(Console.In, Console.Out);
        var controller = new GameController(view);
        controller.NewGame();
    }
}
