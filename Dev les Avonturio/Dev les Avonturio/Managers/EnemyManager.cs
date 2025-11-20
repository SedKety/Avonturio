using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Dev_les_Avonturio
{
    static class EnemyManager
    {
        public static List<Enemy> enemies = new List<Enemy>();

        public static void AddEnemy(Enemy enemy)
        {
            enemies.Add(enemy);
        }
        public static void RemoveEnemy(Enemy enemy)
        {
            enemies.Remove(enemy);
        }
        public static bool TryGetFirstEnemy(out Enemy enemy)
        {
            Vector2 playerPos = new Vector2(Player.playerPos.x, Player.playerPos.y);
            foreach (Enemy attemptedEnemy in enemies) 
            {
                Vector2 enemyPos = new Vector2(attemptedEnemy.enemyPos.x, attemptedEnemy.enemyPos.y);
                DisplayManager.PrintLine(Vector2.Distance(enemyPos, playerPos).ToString());
                if (Vector2.Distance(enemyPos, playerPos) <= 1)
                {
                    enemy = attemptedEnemy;
                    return true;
                }
            }
            enemy = null;
            return false;
        }

        public static void PrintEnemyStats()
        {
            if (enemies.Count <= 0) { DisplayManager.PrintLine("Currently not fighting an enemy"); return; }
            Enemy enemy = null;
            if(EnemyManager.TryGetFirstEnemy(out enemy))
            {
                DisplayManager.PrintLine("Current enemy =  " + enemy.enemyName);
                DisplayManager.PrintLine("Health remaining = " + enemy.enemyHealth);
                DisplayManager.PrintLine("Enemy damage = " + enemy.enemyDamage);
            }
        }
    }
}
