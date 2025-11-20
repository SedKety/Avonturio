using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dev_les_Avonturio
{
    class Item
    {
        public string itemName = "";
        public int quantity = 0;

        public bool canBeUsed;
        public virtual void OnItemUse() { quantity--; }
    }
}
