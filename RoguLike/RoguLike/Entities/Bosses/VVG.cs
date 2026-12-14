using RoguLike.Entities.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.Entities.Bosses
{
    public class VVG : Goblin
    {

        public VVG()
        {

            name = "ВВГ";
            this.HP = base.HP * 2;
            this.Attack = base.Attack * 1.5;
            this.Deffence = base.Deffence * 1.2;
            this.krit_chance = base.krit_chance + base.krit_chance * 0.1;

        }

    }
}
