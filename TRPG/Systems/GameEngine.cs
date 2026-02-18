using TRPG.Entities;

public class GameEngine
{
    private Player _player;
    private GameMap _map;
    private bool _isRunning;
    private List<Enemy> _activeEnemies;

    public async Task Run()
    {
        InitializeGame();
        _isRunning = true;

        while (_isRunning)
        {
            DisplayGameState();
            var input = Console.ReadLine();
            ProcessInput(input);
            await Update();
        }
    }

    private void InitializeGame()
    {
        _player = new Player("Hero", 100, 10);
        _map = new GameMap(20, 20);
        _activeEnemies = new List<Enemy>();

        // Add some enemies
        var enemy1 = new Enemy("Goblin", 30, 8, 3, 25, 10);
        enemy1.Position = new Position(15, 15);
        _map.AddEnemy(enemy1);
        _activeEnemies.Add(enemy1);

        var enemy2 = new Enemy("Orc", 50, 12, 5, 40, 20);
        enemy2.Position = new Position(5, 5);
        _map.AddEnemy(enemy2);
        _activeEnemies.Add(enemy2);
    }

    private void DisplayGameState()
    {
        Console.Clear();
        Console.WriteLine($"Player: {_player.Name} HP: {_player.Health}/{_player.MaxHealth}");
        Console.WriteLine($"Position: ({_player.Position.X}, {_player.Position.Y})");
        Console.WriteLine("Controls: W/A/S/D to move, Q to quit");
        Console.WriteLine();
        _map.Draw(_player);
    }

    private void ProcessInput(string input)
    {
        if (string.IsNullOrEmpty(input)) return;

        Direction? direction = null;
        switch (input.ToLower())
        {
            case "w": direction = Direction.Up; break;
            case "s": direction = Direction.Down; break;
            case "a": direction = Direction.Left; break;
            case "d": direction = Direction.Right; break;
            case "q": _isRunning = false; return;
        }

        if (direction.HasValue)
        {
            MovePlayer(direction.Value);
        }
    }

    private void MovePlayer(Direction direction)
    {
        var newPosition = new Position(_player.Position.X, _player.Position.Y);

        switch (direction)
        {
            case Direction.Up: newPosition.Y--; break;
            case Direction.Down: newPosition.Y++; break;
            case Direction.Left: newPosition.X--; break;
            case Direction.Right: newPosition.X++; break;
        }

        // Check if move is valid
        if (_map.IsWalkable(newPosition.X, newPosition.Y))
        {
            _player.Move(direction);
            CheckForCombat();
        }
    }

    private void CheckForCombat()
    {
        // Check if player is on same position as any enemy
        var enemyAtPosition = _activeEnemies.FirstOrDefault(e =>
            e.Position.X == _player.Position.X && e.Position.Y == _player.Position.Y);

        if (enemyAtPosition != null)
        {
            StartCombat(enemyAtPosition);
        }
    }

    private void StartCombat(Enemy enemy)
    {
        Console.WriteLine($"Combat with {enemy.Name}!");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();

        // Combat logic
        while (_player.IsAlive() && enemy.IsAlive())
        {
            // Player attacks
            int playerDamage = _player.CalculateDamage(enemy);
            enemy.TakeDamage(playerDamage);
            Console.WriteLine($"You deal {playerDamage} damage to {enemy.Name}");

            if (!enemy.IsAlive())
            {
                Console.WriteLine($"{enemy.Name} defeated!");
                Console.WriteLine($"Gained {enemy.GoldReward} gold and {enemy.ExperienceReward} experience!");
                break;
            }

            // Enemy attacks
            int enemyDamage = enemy.CalculateDamage(_player);
            _player.TakeDamage(enemyDamage);
            Console.WriteLine($"{enemy.Name} deals {enemyDamage} damage to you");

            if (!_player.IsAlive())
            {
                Console.WriteLine("You have been defeated!");
                break;
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private async Task Update()
    {
        await Task.Delay(100);
    }
}