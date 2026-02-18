using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRPG.Entities;

namespace TRPG.Systems
{
    public class TurnManager
    {
        private List<Combatant> _combatants;
        private int _currentTurn;

        public TurnManager()
        {
            _combatants = new List<Combatant>();
            _currentTurn = 0;
        }

        public void AddCombatant(Combatant combatant)
        {
            _combatants.Add(combatant);
        }

        public void NextTurn()
        {
            if (_combatants.Count == 0) return;

            _currentTurn = (_currentTurn + 1) % _combatants.Count;
        }

        public Combatant GetCurrentCombatant()
        {
            if (_combatants.Count == 0) return null;
            return _combatants[_currentTurn];
        }

        public Combatant GetOtherCombatant(Combatant current)
        {
            if (_combatants.Count < 2) return null;

            int currentIndex = _combatants.IndexOf(current);
            int otherIndex = (currentIndex + 1) % _combatants.Count;

            return _combatants[otherIndex];
        }

        public bool IsCombatOver()
        {
            return _combatants.Count(c => c.IsAlive()) <= 1;
        }
    }
}
