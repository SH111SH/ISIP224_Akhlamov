using RoguLike.Entities.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguLike.Entities.Bosses
{
    public class ArchimagCPP : Magician
    {
        public ArchimagCPP()
        {
            name = "Архимаг С++";
            this.HP = base.HP * 1.8;
            this.Attack = base.Attack * 1.6;
            this.Deffence = base.Deffence * 1.1;
            this.freeze_chance = base.freeze_chance + base.freeze_chance * 0.1;
        }
    }
}
