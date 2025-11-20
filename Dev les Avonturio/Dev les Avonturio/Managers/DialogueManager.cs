using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Dev_les_Avonturio
{

    static class DialogueManager
    {
        
        #region StartDialogueStuff
        static string[] startDialogue = new string[]
        {
      "Welcome adventurer, To the glorious lands of GlorbGlorb",
            "Well atleast it was.",
            "The land is now ridden with vile beasts",
        "It appears as if we truly need your help",
            "Our town is overrun with goblins",
            "If you help us destroy all the monsers we will grant you all we have",
            "You will gain acces to all the resources of the town!",
            "",

        };

        static string[] beggingMessages = new string[]
        {
            "Please?",
            "Pretty please?",
            "Cmon man",
            "Oh wow, really expected something more from you",
            "Shame on you"

        };

        public static void DisplayStartDialogue()
        {
            DisplayManager.PrintLine("You encounter: Old Man", ConsoleColor.Yellow);
            DisplayDialogue(startDialogue, "Old Man", StartDialogueEnd);
        }
        public static void StartDialogueEnd()
        {
            DisplayManager.PrintLine("So what will it be? YES/NO", true);
            while (true)
            {
                string input = Console.ReadLine().ToLower();
                
                if (input == "yes")
                {
                    DisplayManager.FullClear();
                    DialogueManager.DisplayDialogue("Thank you adventurer, here take my last health potions!", "Old Man");
                    Inventory.CreateItem("Health potion", 3);


                    GameManager.ExitState(GameState.preTutorial);
                    break;
                }
                else if (input == "no")
                {
                    DisplayDialogue($"{beggingMessages[new Random().Next(0, beggingMessages.Length)]}", "Old Man");
                }
            }
        }
        public static void DisplayDialogue(string dialogue, string speaker = "Narrator")
        {
            DisplayManager.PrintLine($"({speaker}): " + dialogue);
        }
        #endregion
        public static void DisplayDialogue(string[] dialogue, string speaker = "Narrator")
        {
            DisplayManager.PrintLine("Press space to go to the next dialogue,");
            for (int i = 0; i < dialogue.Length; i++)
            {
                while (true)
                {
                    if (Console.ReadKey().Key == ConsoleKey.Spacebar)
                    {
                        DisplayManager.PrintLine($"({speaker}): " + dialogue[i]);
                        break;
                    }
                }
            }
        }
        public static void DisplayDialogue(string[] dialogue, bool dontDisplayInformation, string speaker = "Narrator")
        {
            if (!dontDisplayInformation) { DisplayManager.PrintLine("Press space to go to the next dialogue,"); }
            for (int i = 0; i < dialogue.Length; i++)
            {
                while (true)
                {
                    if (Console.ReadKey().Key == ConsoleKey.Spacebar || Console.ReadKey().Key == ConsoleKey.Spacebar)
                    {
                        DisplayManager.PrintLine($"({speaker}): " + dialogue[i]);
                        break;
                    }
                }
            }
        }

        public static void DisplayDialogue(string[] dialogue, string speaker, Action methodToCallWhenDone)
        {
            DisplayDialogue(dialogue, speaker);
            methodToCallWhenDone();
        }
    }
}

