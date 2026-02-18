using TRPG.Entities;
using TRPG.Systems;

public enum GameState
{
    Playing,
    Combat
}


public class GameEngine
{
    private Player _player;
    private GameMap _map;
    private List<Enemy> _activeEnemies;
    private CombatSystem _combatSystem;
    private GameState _gameState;
    private bool _isRunning;

    public async Task Run()
    {
        InitializeGame();
        _isRunning = true;

        while (_isRunning)
        {
            DisplayGameState();
            var input = Console.ReadLine();
            ProcessInput(input);
            await Task.Delay(100);
        }
    }

    private void InitializeGame()
    {
        _player = new Player("Hero", 100, 10);
        _map = new GameMap(20, 20);
        _combatSystem = new CombatSystem();
        _activeEnemies = new List<Enemy>();
        _gameState = GameState.Playing;

        var goblin = new Enemy("Goblin", 30, 8, 3, 25, 10)
        {
            Position = new Position(15, 15)
        };

        var orc = new Enemy("Orc", 50, 12, 5, 40, 20)
        {
            Position = new Position(5, 5)
        };

        _map.AddEnemy(goblin);
        _map.AddEnemy(orc);

        _activeEnemies.Add(goblin);
        _activeEnemies.Add(orc);
    }

    private void DisplayGameState()
    {
        Console.Clear();

        if (_gameState == GameState.Combat)
        {
            var combatant = _combatSystem.GetCurrentCombatant();

            Console.WriteLine("=== COMBAT ===");

            if (combatant is Player)
            {
                Console.WriteLine($"Your turn! HP: {_player.Health}/{_player.MaxHealth}");
                Console.WriteLine("A - Attack | D - Defend | S - Spell | Q - Quit");
            }
            else
            {
                Console.WriteLine($"{combatant.Name}'s turn...");
                Console.WriteLine("Press any key to continue.");
            }
        }
        else
        {
            Console.WriteLine($"Player: {_player.Name} HP {_player.Health}/{_player.MaxHealth}");
            Console.WriteLine($"Position: {_player.Position.X}, {_player.Position.Y}");
            Console.WriteLine("WASD to move | Q to quit\n");
            _map.Draw(_player);
        }
    }

    private void ProcessInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return;

        if (_gameState == GameState.Combat)
        {
            ProcessCombatInput(input.ToLower());
            return;
        }

        switch (input.ToLower())
        {
            case "w": MovePlayer(Direction.Up); break;
            case "s": MovePlayer(Direction.Down); break;
            case "a": MovePlayer(Direction.Left); break;
            case "d": MovePlayer(Direction.Right); break;
            case "q": _isRunning = false; break;
        }
    }

    private void ProcessCombatInput(string input)
    {
        bool combatEnded = input switch
        {
            "a" => _combatSystem.ProcessAttack(),
            "d" => _combatSystem.ProcessDefend(),
            "s" => _combatSystem.ProcessSpell(),
            "q" => EndCombat(),
            _ => false
        };

        if (combatEnded)
        {
            _gameState = GameState.Playing;
            Console.ReadKey();
        }
    }

    private bool EndCombat()
    {
        Console.WriteLine("You flee from combat!");
        _gameState = GameState.Playing;
        return true;
    }

    private void MovePlayer(Direction direction)
    {
        var newPosition = _player.Position.Offset(direction);

        if (_map.IsWalkable(newPosition.X, newPosition.Y))
        {
            _player.Move(direction);
            CheckForCombat();
        }
    }

    private void CheckForCombat()
    {
        var enemy = _activeEnemies.FirstOrDefault(e =>
            e.Position.X == _player.Position.X &&
            e.Position.Y == _player.Position.Y);

        if (enemy != null)
        {
            _combatSystem.StartCombat(_player, enemy);
            _gameState = GameState.Combat;
            Console.WriteLine($"Encountered {enemy.Name}!");
            Console.ReadKey();
        }
    }
}
