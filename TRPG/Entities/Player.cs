using TRPG.Entities;

namespace TRPG.Entities
{
    public class Player : Character
    {
        public Player(string name, int health, int attack)
            : base(name, health, attack, 0)
        {
        }
    }
}
