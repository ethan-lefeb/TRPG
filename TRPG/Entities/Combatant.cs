using TRPG.Entities;

namespace TRPG.Entities
{
    public class Combatant
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public Position Position { get; set; }

        public Combatant(string name, int health, int attack, int defense)
        {
            Name = name;
            Health = health;
            MaxHealth = health;
            Attack = attack;
            Defense = defense;
            Position = new Position(0, 0);
        }

        public bool IsAlive() => Health > 0;

        public virtual void TakeDamage(int damage)
        {
            Health -= Math.Max(1, damage - Defense);
            if (Health < 0) Health = 0;
        }

        public int CalculateDamage(Combatant target)
        {
            return Math.Max(1, Attack - target.Defense);
        }
    }
}