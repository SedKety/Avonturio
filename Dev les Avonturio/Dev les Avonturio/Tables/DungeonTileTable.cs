using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsefullFunctions;
public class DungeonTile
{
    public char tileChar { get; private set; }
    public string tileName { get; private set; }
    public bool isWalkable { get; private set; }
    public ConsoleColor tileColor { get; private set; }

    public DungeonTile(char tileChar, string tileName, bool isWalkable, ConsoleColor tileColor)
    {
        this.tileChar = tileChar;
        this.tileName = tileName;
        this.isWalkable = isWalkable;
        this.tileColor = tileColor;
    }
}


namespace Dev_les_Avonturio.Tables
{
    public static class DungeonTileTable
    {



    }
}
