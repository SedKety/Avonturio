using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dev_les_Avonturio
{
    static class CombatManager
    {
        public static void AttackCurrentEnemy()
        {
            if (EnemyManager.TryGetFirstEnemy(out var enemy))
            {
                enemy.TakeDamage(Player.damage);
            }
            else
            {
                DisplayManager.PrintLine("No current enemy found");
            }
        }
    }
}
