using System.Collections.Generic;
using TRPG.Entities;

public class GameMap
{
    private char[,] _map;
    private int _width, _height;
    private List<Enemy> _enemies;

    public GameMap(int width, int height)
    {
        _width = width;
        _height = height;
        _map = new char[width, height];
        _enemies = new List<Enemy>();
        InitializeMap();
    }

    private void InitializeMap()
    {
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                _map[x, y] = '.';
            }
        }
        _map[5, 5] = '#';
        _map[10, 10] = '#';
    }

    public void AddEnemy(Enemy enemy)
    {
        _enemies.Add(enemy);
    }

    public void Draw(Character player)
    {
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                var enemyAtPosition = _enemies.FirstOrDefault(e => e.Position.X == x && e.Position.Y == y);

                if (enemyAtPosition != null)
                    Console.Write('E'); // Enemy symbol
                else if (x == player.Position.X && y == player.Position.Y)
                    Console.Write('@'); // Player symbol
                else
                    Console.Write(_map[x, y]);
            }
            Console.WriteLine();
        }
    }

    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || x >= _width || y < 0 || y >= _height)
            return false;

        return _map[x, y] != '#';
    }

    public bool IsOccupied(int x, int y)
    {
        if (x == 0 && y == 0) return false; // Placeholder - need to pass player position

        return _enemies.Any(e => e.Position.X == x && e.Position.Y == y);
    }
}