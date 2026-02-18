using System;
using System.Threading.Tasks;

namespace TRPG
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var game = new GameEngine();
            await game.Run();
        }
    }
}