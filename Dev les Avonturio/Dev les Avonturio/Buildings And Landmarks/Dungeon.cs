using Dev_les_Avonturio.Tables;
using System;
using System.Collections;
using System.Collections.Generic;
using UsefullFunctions;
namespace Dev_les_Avonturio
{
    public enum DungeonDifficulty
    {
        easy,
        medium,
        hard,
    }
    public class Dungeon
    {
        private DungeonDifficulty difficulty;
        private int numberOfEnemies;
        private int baseEnemyDamage;
        private float baseEnemyHp;

        public List<Enemy> enemies { get; private set; } = new List<Enemy>();
        private Dictionary<Vector2Int, DungeonTile> dungeonTiles = new Dictionary<Vector2Int, DungeonTile>();

        private const char wallTile = '█';
        private const char pathTile = '░';
        private Vector2Int dungeonSize = new Vector2Int(21, 11);

        public Dungeon(DungeonDifficulty difficulty, int numberOfEnemies, float baseEnemyHp, int baseEnemyDamage)
        {
            this.difficulty = difficulty;
            this.numberOfEnemies = numberOfEnemies;
            this.baseEnemyHp = baseEnemyHp;
            this.baseEnemyDamage = baseEnemyDamage;
        }

        public void GenerateEnemies()
        {
            Random random = new Random();
            string[] names = difficulty switch
            {
                DungeonDifficulty.easy => EnemyTable.easyEnemyNames,
                DungeonDifficulty.medium => EnemyTable.mediumEnemyNames,
                DungeonDifficulty.hard => EnemyTable.hardEnemyNames,
                _ => throw new ArgumentOutOfRangeException()
            };

            for (int i = 0; i < numberOfEnemies; i++)
            {
                Vector2Int enemyPos = new Vector2Int(random.Next(1, dungeonSize.x - 1), random.Next(1, dungeonSize.y - 1));
                Enemy enemy = new Enemy(names[random.Next(0, names.Length)], baseEnemyHp, baseEnemyDamage, enemyPos);
                enemies.Add(enemy);
            }
            GenerateDungeonTiles();
        }

        public void GenerateDungeonTiles()
        {
            var wall = new DungeonTile(wallTile, "Wall", false, ConsoleColor.DarkBlue);
            var path = new DungeonTile(pathTile, "Path", true, ConsoleColor.Yellow);

            for (int y = 0; y < dungeonSize.y; y++)
            {
                for (int x = 0; x < dungeonSize.x; x++)
                {
                    if (y == 0 || y == dungeonSize.y - 1 || x == 0 || x == dungeonSize.x - 1)
                    {
                        dungeonTiles[new Vector2Int(x, y)] = wall;
                    }
                    else
                    {
                        dungeonTiles[new Vector2Int(x, y)] = path;
                    }
                }
            }
            Player.playerPos = new(dungeonSize.x / 2, dungeonSize.y / 2);
            DisplayDungeon();
        }

        public void DisplayDungeon()
        {
            foreach (var tile in dungeonTiles)
            {
                DisplayManager.PrintAt(tile.Value.tileChar.ToString(), tile.Key, tile.Value.tileColor);
            }
            DisplayEntities();
            DisplayManager.EmptyLine();
        }

        public void DisplayEntities()
        {
            DisplayManager.PrintAt("P", Player.playerPos, ConsoleColor.DarkGreen);
            foreach (var enemy in EnemyManager.enemies)
            {
                DisplayManager.PrintAt("O", enemy.enemyPos, ConsoleColor.DarkRed);
            }
            Console.SetCursorPosition(dungeonTiles.Last().Key.x, dungeonTiles.Last().Key.y);
        }
    }
}
