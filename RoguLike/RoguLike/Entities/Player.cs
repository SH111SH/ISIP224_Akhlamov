using RoguLike.Entities.Bosses;
using RoguLike.Entities.Enemies;
using RoguLike.InventoryItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.Entities
{
    public class Player
    {
        public double HP { get; set; }
        public Weapon weapon { get; set; }
        public Armor armor { get; set; }

        public Player(double HP, Weapon weapon, Armor armor)
        {
            this.HP = HP;
            this.weapon = weapon;
            this.armor = armor;
        }


    }
}
