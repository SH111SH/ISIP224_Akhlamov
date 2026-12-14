using RoguLike.Entities.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.Entities.Bosses
{
    public class Kovalskiy : Skeleton
    {
        public Kovalskiy()
        {
            name = "Ковальский";
            this.HP = base.HP * 2.5;
            this.Attack = base.Attack * 1.3;
            this.Deffence = base.Deffence * 1.4;
        }
    }
}
