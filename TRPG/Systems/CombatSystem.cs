using TRPG.Entities;

public class CombatSystem
{
    private Combatant _player;
    private Combatant _enemy;
    private Combatant _currentTurn;
    private bool _isInCombat;

    public void StartCombat(Combatant player, Combatant enemy)
    {
        _player = player;
        _enemy = enemy;
        _currentTurn = _player;
        _isInCombat = true;
    }

    public bool IsInCombat()
    {
        return _isInCombat;
    }

    public Combatant GetCurrentCombatant()
    {
        return _currentTurn;
    }

    public bool ProcessAttack()
    {
        if (!_isInCombat) return false;

        var attacker = _currentTurn;
        var defender = attacker == _player ? _enemy : _player;

        int damage = Math.Max(1, attacker.Attack - defender.Defense);
        defender.TakeDamage(damage);

        Console.WriteLine($"{attacker.Name} attacks {defender.Name} for {damage} damage!");

        return EndTurnAndCheck();
    }

    public bool ProcessDefend()
    {
        if (!_isInCombat) return false;

        _currentTurn.IsDefending = true;
        Console.WriteLine($"{_currentTurn.Name} takes a defensive stance.");

        return EndTurnAndCheck();
    }

    public bool ProcessSpell()
    {
        if (!_isInCombat) return false;

        if (_currentTurn == _player)
        {
            _player.Heal(20);
            Console.WriteLine("You cast a healing spell and recover 20 HP!");
        }
        else
        {
            int damage = Random.Shared.Next(5, 15);
            _player.TakeDamage(damage);
            Console.WriteLine($"{_enemy.Name} casts a spell for {damage} damage!");
        }

        return EndTurnAndCheck();
    }

    private bool EndTurnAndCheck()
    {
        _player.IsDefending = false;
        _enemy.IsDefending = false;

        if (_player.Health <= 0 || _enemy.Health <= 0)
        {
            _isInCombat = false;
            Console.WriteLine(_player.Health <= 0 ? "You were defeated." : "Enemy defeated!");
            return true;
        }

        _currentTurn = _currentTurn == _player ? _enemy : _player;
        return false;
    }
}
