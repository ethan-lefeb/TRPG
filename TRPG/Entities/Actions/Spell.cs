using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRPG.Entities.Actions
{
    public class Spell
    {
        public string Name { get; set; }
        public int ManaCost { get; set; }
        public int Damage { get; set; }
        public string Description { get; set; }

        public Spell(string name, int manaCost, int damage, string description)
        {
            Name = name;
            ManaCost = manaCost;
            Damage = damage;
            Description = description;
        }
    }
}
