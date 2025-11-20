using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dev_les_Avonturio
{
    [Flags]
    public enum GameState : byte
    {
        preTutorial,
        tutorial,
        game,

    }
    static class GameManager
    {
        public static GameState gameState;
        public static void ExitState(GameState state)
        {
            switch (state)
            {
                case GameState.preTutorial:
                    ExitPreTutorial();
                    break;

                case GameState.tutorial:
                    break;

                case GameState.game:
                    break;
            }

        }
        public static void ExitPreTutorial()
        {
            DisplayManager.EmptyLine();
            DialogueManager.DisplayDialogue("You have finished the conversation with the old man, you can now use the following commands:");
            InputManager.AddTriggers();
            DisplayManager.DisplayTriggers();
        }
    }
}
