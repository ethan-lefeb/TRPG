using TRPG.Entities;

namespace TRPG.Entities
{
    public class Combatant
    {
        public string Name { get; }
        public int Health { get; private set; }
        public int MaxHealth { get; }
        public int Attack { get; }
        public int Defense { get; }
        public Position Position { get; set; }
        public bool IsDefending { get; set; }

        public Combatant(string name, int health, int attack, int defense)
        {
            Name = name;
            Health = health;
            MaxHealth = health;
            Attack = attack;
            Defense = defense;
            Position = new Position(0, 0);
            IsDefending = false;
        }

        public bool IsAlive()
        {
            return Health > 0;
        }

        public void TakeDamage(int rawDamage)
        {
            int effectiveDefense = IsDefending ? Defense * 2 : Defense;
            int damage = Math.Max(1, rawDamage - effectiveDefense);

            Health -= damage;
            if (Health < 0)
                Health = 0;
        }

        public int CalculateDamageAgainst(Combatant target)
        {
            return Math.Max(1, Attack - target.Defense);
        }

        public void Heal(int amount)
        {
            if (amount <= 0) return;

            Health += amount;
            if (Health > MaxHealth)
                Health = MaxHealth;
        }
    }
}
