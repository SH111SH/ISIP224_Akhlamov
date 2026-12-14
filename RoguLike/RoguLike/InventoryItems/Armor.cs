using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.InventoryItems
{
    public class Armor
    {
        public string Name { get; private set; }
        public double Deffense { get; private set; }


        public static List<Armor> armors = new List<Armor>(){new Armor("boots", 0.6), new Armor("Scheild", 0.75), new Armor("helmet", 0.9)};
        public Armor(string Name, double Deffense)
        {
            this.Name = Name;
            this.Deffense = Deffense;
        }
    }
}
