using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Dev_les_Avonturio
{
    public static class InputManager
    {
        public static List<InputAction> inputActions = new List<InputAction>();



        public static void AddInputAction(InputAction action)
        {
            inputActions.Add(action);
        }
        #region InputMethods
        public static void CheckForInput()
        {
            while (true)
            {
                CheckIfValidInput(Console.ReadLine().ToLower());
            }
        }

        //Checks whether or not the given string typed by the player is within the actions list, if so it will trigger the assigned method.
        public static void CheckIfValidInput(string input)
        {
            foreach (var action in inputActions)
            {
                for (int i = 0; i < action.inputTriggers.Length; i++)
                {
                    if (input == action.inputTriggers[i])
                    {
                        action.triggerMethod();
                    }
                }
            }
        }
        #endregion
        public static void AddTriggers()
        {

            string[] infoTriggers =
{
                "Info",
                "Help",
                "Commands"
};
            InputAction infoAction = new InputAction(infoTriggers, DisplayManager.DisplayTriggers, "Displays all commands", "DisplayCommands");
            AddInputAction(infoAction);

            string[] dungeonTriggers =
            {
                "Dungeon",
                "dungeon"
            };

            InputAction dungeonAction = new InputAction(dungeonTriggers, DungeonGenerator.GenerateDungeon, "Generates an dungeon for you to explore", "Dungeon");
            AddInputAction(dungeonAction);

            //ClearTriggers
            string[] clearTriggers =
            {
                "Clear",
                "Reset",
                "Fullwipe",
                "empty"
            };
            InputAction clearAction = new InputAction(clearTriggers, DisplayManager.FullClear, "Clears the console", "Clear");
            AddInputAction(clearAction);
            Inventory.AddInventoryTriggers();

            //AttackTriggers
            string[] attackTriggers =
            {
                "Attack",
                "attack"
            };
            InputAction attackAction = new InputAction(attackTriggers, CombatManager.AttackCurrentEnemy, "Attacks the current enemy", "Attack");
            AddInputAction(attackAction);


            string[] enemyInfoTriggers =
            {
                "EnemyInfo",
                "EnemyHelp",
                "EnemyStats"
            };
            InputAction enemyInfoAction = new InputAction(enemyInfoTriggers, EnemyManager.PrintEnemyStats, "Displays the current enemies stats", "DisplayEnemyInfo");
            AddInputAction(enemyInfoAction);


            string[] tempHealTriggers =
            {
                "Heal",
                "heal"
            };
            InputAction tempHealAction = new InputAction(tempHealTriggers, Player.Heal100, "Heals the player, just for debugging", "debugHeal");
            AddInputAction(tempHealAction);
        }

        public static void DeleteTrigger(InputAction action)
        {
            if (inputActions.Contains(action)) { inputActions.Remove(action); }
        }
    }
}
