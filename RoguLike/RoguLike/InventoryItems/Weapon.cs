using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.InventoryItems
{
    public class Weapon
    {
        public string Name { get; private set; }
        public double Attack { get; private set; }

        public Weapon(string Name, double Attack)
        {
            this.Name = Name;
            this.Attack = Attack;
        }

        public static List<Weapon> weapons = new List<Weapon>() { new Weapon("spair", 20), new Weapon("Bow", 30), new Weapon("pistol", 50) };
    }
}
