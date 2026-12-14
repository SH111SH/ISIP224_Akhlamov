using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.Entities.Enemies
{
    public class Magician : Enemy
    {

        public double freeze_chance;
        public Magician()
        {

            name = "Маг";
            this.HP = 30;
            this.Attack = 17;
            this.Deffence = 0.2;
            this.freeze_chance = 0.3;
        }
    }
}
