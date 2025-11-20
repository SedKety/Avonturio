using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dev_les_Avonturio
{
    static class Inventory
    {
        public static List<Item> items = new List<Item>();
        public static InputAction exitInventory = new InputAction()
        {
                   inputTriggers =  new string[] { "Exit", "exit" },
                   triggerMethod = RemoveExitTrigger,
                   description = "Exits the inventory",
                   name  = "exit",

        };
        #region Item Creation methods

        public static void AddItem(Item item)
        {
            items.Add(item);
            DisplayManager.Print("You have gained:  " + item.itemName + "  x" + item.quantity, ConsoleColor.Yellow);
        }

        public static void  CreateItem(string name, int quantity)
        {
            Item item = new Item();
            item.itemName = name;
            item.quantity = quantity;
            AddItem(item);
        }

        #endregion
        public static void DisplayInventory()
        {

            DisplayManager.PrintLine("Items in inventory: ");
            DisplayManager.PrintLine("------------------");
            foreach (var item in items)
            {
                DisplayManager.PrintLine(item.itemName + ":  " + item.quantity);
            }
            DisplayManager.PrintLine("------------------");
            DisplayManager.PrintLine("Type the name of any item to Use/Equip it.");
            DisplayManager.EmptyLine();
        }

        public static void UseItem(string selectedItem)
        {
            foreach (var item in items)
            {
                if (item.itemName == selectedItem)
                {
                    if (item.canBeUsed) { item.OnItemUse(); }
                    DisplayManager.PrintLine("Used: " + item.itemName + ",  " + item.quantity + " remaining");
                    break;
                }
            }
            InputManager.AddInputAction(exitInventory);

        }
        public static void RemoveExitTrigger()
        {
            InputManager.DeleteTrigger(exitInventory);
        }

        public static void AddInventoryTriggers()
        {
            string[] triggerActions = new string[] { "Inventory", "inventory" };

            InputAction actions = new InputAction(triggerActions, DisplayInventory, "Opens the inventory", "Inventory");
            InputManager.inputActions.Add(actions);
        }
    }
}
