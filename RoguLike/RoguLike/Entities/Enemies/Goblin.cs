using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.Entities.Enemies
{
    public class Goblin : Enemy
    {
        public double krit_chance;

        public Goblin()
        {

            name = "Гоблин";
            this.HP = 40;
            this.Attack = 15;
            this.Deffence = 0.2;
            this.krit_chance = 0.15;
        }
    }
}
