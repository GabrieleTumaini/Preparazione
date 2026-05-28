using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi
{
    public class SeniorChef : AbstractChef
    {
        public SeniorChef(string name, int experience) : base(name, experience) { }

        public override double CalcBonus()
        {
            return 0.75 * Experience;
        }

    }
}
