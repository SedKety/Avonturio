using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsefullFunctions;

namespace Dev_les_Avonturio
{
    static class DisplayManager
    {
        public static string savedString;
        #region Console extentions
        public static void ClearConsole()
        {
            Console.Clear();
            PrintLine(savedString);
        }
        public static void FullClear()
        {
            Console.Clear();
        }
        public static void EmptyLine()
        {
            Console.Write("\n");
        }

        #region Print Overloads

        #region PrintLine
        //Prints a message with color then sets the color to standard white,
        public static void PrintLine(string messageToPrint, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(messageToPrint);
            Console.ForegroundColor = ConsoleColor.White;
        }
        //Prints and clears the entire console after
        public static void PrintLine(string messageToPrint, bool shouldClear)
        {
            if (shouldClear == true)
            {
                ClearConsole();
            }
            Console.WriteLine(messageToPrint);
        }
        //Standard printing method, uses console.log
        public static void PrintLine(string messageToPrint)
        {
            Console.WriteLine(messageToPrint);
        }
        //Prints a string array of messages
        public static void PrintLine(string[] messagesToPrint)
        {
            foreach (var message in messagesToPrint)
            {
                Console.WriteLine(message);
            }
        }
        #endregion

        #region Print
        public static void Print(string messageToPrint)
        {
            Console.Write(messageToPrint);
        }
        public static void Print(string messageToPrint, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(messageToPrint);
            Console.ForegroundColor = ConsoleColor.White;
        }
        #endregion


        #region PrintAt
        //Prints at a certain position in the console
        public static void PrintAt(string messageToPrint, Vector2Int printPos)
        {
            Console.SetCursorPosition(printPos.x, printPos.y);
            Print(messageToPrint);
        }
        public static void PrintAt(string messageToPrint, Vector2Int printPos, ConsoleColor color)
        {
            Console.SetCursorPosition(printPos.x, printPos.y);
            Print(messageToPrint, color);
        }

        #region PrintLineAt
        public static void PrintLineAt(string messageToPrint, Vector2Int printPos)
        {
            Console.SetCursorPosition(printPos.x, printPos.y);
            PrintLine(messageToPrint);
        }
        public static void PrintLineAt(string messageToPrint, Vector2Int printPos, ConsoleColor color)
        {
            Console.SetCursorPosition(printPos.x, printPos.y);
            PrintLine(messageToPrint, color);
        }
        #endregion
        //Creates an empty line in the console
        #endregion

        #endregion
        #endregion
        public static void DisplayTriggers()
        {
            DisplayManager.EmptyLine();
            DisplayManager.EmptyLine();
            Print("All commands ------>", ConsoleColor.Green);
            foreach (var input in InputManager.inputActions)
            {
                DisplayManager.EmptyLine();
                DisplayManager.PrintLine("--------->  " + input.description, ConsoleColor.Yellow);
                foreach (string inputMessage in input.inputTriggers)
                {
                    DisplayManager.PrintLine(inputMessage);
                }
            }
        }
    }
}
