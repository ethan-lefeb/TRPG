using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRPG.Entities;

namespace TRPG.Systems
{
    public class CombatSystem
    {
        public bool PlayerAttack(Player player, Enemy enemy)
        {
            int damage = Math.Max(1, player.Attack - enemy.Defense);
            enemy.Health -= damage;
            return enemy.IsAlive();
        }
    }
}
