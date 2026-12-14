using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.Entities.Enemies
{
    public class Skeleton : Enemy
    {

        public Skeleton()
        {

            name = "Скелет";
            this.HP = 20;
            this.Attack = 10;
            this.Deffence = 0.1;
        }
    }
}
