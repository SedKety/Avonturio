using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dev_les_Avonturio
{
    static class DungeonGenerator
    {
        public static DungeonDifficulty difficulty= DungeonDifficulty.easy;
        public static int numberOfEnemies = 3;
        public static float baseEnemyHp = 10;
        public static int baseDamage = 5;
        public static Dungeon currentDungeon;

        public static void GenerateDungeon()
        {
            if (currentDungeon == null)
            {
                DisplayManager.FullClear();
                currentDungeon = new Dungeon(difficulty, numberOfEnemies, baseEnemyHp, baseDamage);
                currentDungeon.GenerateEnemies();
                DialogueManager.DisplayDialogue("As you enter the dungeon you come face to face with the following foes: ");

                for (int i = 0; i < currentDungeon.enemies.Count; i++)
                {
                    DisplayManager.PrintLine(currentDungeon.enemies[i].enemyName);
                }
            }

            else
            {
                DisplayManager.PrintLine("Already a dungeon in progress");
            }


        }
    }
}
