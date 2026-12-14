using RoguLike.Entities.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.Entities.Bosses
{
    public class Pestov : Skeleton
    {
        public double freeze_chance;
        public Pestov()
        {
            name = "Пестов С--";
            this.HP = base.HP * 1.3;
            this.Attack = base.Attack * 1.8;
            this.Deffence = base.Deffence * 0.6;
            this.freeze_chance = 0.3;
        }
    }
}
