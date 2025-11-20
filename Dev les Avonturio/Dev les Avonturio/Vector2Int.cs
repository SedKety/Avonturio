using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsefullFunctions
{
    public struct Vector2Int
    {
        public int x;
        public int y;
        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }


    public struct Vector3Int
    {
        public int x;
        public int z;
        public int y;
        public Vector3Int(int x, int y, int z)
        {
            this.x = x;
            this.z = z;
            this.y = y;
        }
    }




}
