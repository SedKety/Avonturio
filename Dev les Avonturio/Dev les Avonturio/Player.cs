using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsefullFunctions;

namespace Dev_les_Avonturio
{
    static class Player
    {
        public static string playerName = "Fred";
        public static float damage = 5;
        public static float maxHp = 20;
        public static float hp = 20;

        public static Vector2Int playerPos;
        public static void TakeDamage(float damageToTake)
        {
            hp -= damageToTake;
            DisplayManager.PrintLine("The player has taken: " + damageToTake + " Damage.", ConsoleColor.DarkRed);
            DisplayManager.PrintLine("The player has: " + hp + " Left");
            if(hp <= 0)
            {
                DisplayManager.PrintLine("it appears as if you have died Loser");
                Environment.Exit(0);
            }
        }

        public static void Heal100()
        {
            hp += 100;
        }
    }
}

//public enum TileType
//{
//    water,
//    grass,
//    desert,

//}
//public struct Tile
//{
//    public List<GameObjects> adjacentTiles;
//    public TileType type;
//    public Tile()
//    {
//        if (!EntitySystem.tiles.Contains(adjacentTiles){
//            System.tiles.add(adjacentTiles);
//        }
//    }

//}
//public static class EntitySystem
//{
//    public Dictionary<TileType, Tile> tiles;

//    public Tile GetTile()
//    {
//        //check hier de tiletype, en pak dan de assigned list aan de tiles dictionary
//    }
//}