using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRPG.Entities.Actions
{
    public static class SpellLibrary
    {
        public static Spell Fireball = new Spell("Fireball", 10, 15, "A fiery projectile");
        public static Spell Heal = new Spell("Heal", 15, -10, "Restores health");
        public static Spell Shield = new Spell("Shield", 5, 0, "Reduces incoming damage");
    }
}
