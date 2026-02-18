using System;
using TRPG.Entities;

namespace TRPG.Entities
{
    public class Character : Combatant
    {
        public Character(string name, int health, int attack, int defense)
            : base(name, health, attack, defense)
        {
        }

        public virtual void Move(Direction direction)
        {
            switch (direction)
            {
                case Direction.Up: Position.Y--; break;
                case Direction.Down: Position.Y++; break;
                case Direction.Left: Position.X--; break;
                case Direction.Right: Position.X++; break;
            }
        }

        public bool IsAlive() => Health > 0;
    }
}