using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using UsefullFunctions;

namespace Dev_les_Avonturio
{
    public class Enemy
    {
        public string enemyName;
        public float enemyDamage;
        public float enemyHealth;

        public Vector2Int enemyPos; 
        public Enemy(string _enemyName, float _health, float _damage, Vector2Int pos)
        {
            enemyHealth = _health;
            enemyDamage = _damage;
            enemyName = _enemyName;
            enemyPos = pos;
            EnemyManager.AddEnemy(this);
        }

        public void TakeDamage(float damage)
        {
            enemyHealth -= damage;
            Console.WriteLine(enemyName + " Has taken: " +  damage + " damage "  +  " Remaining health: " + enemyHealth, ConsoleColor.Green);
            if (enemyHealth <= 0)
            {
                Console.WriteLine(enemyName + "  Has died");
                //EnemyManager.RemoveEnemy();
                return;
            }
            DoDamage();

        }
        public void DoDamage()
        {
          Player.TakeDamage(enemyDamage);
        }
    }
}
