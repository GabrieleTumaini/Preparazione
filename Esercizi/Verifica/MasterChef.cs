using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi
{
    public class MasterChef : AbstractChef
    {
        public bool HasMichelin { get; private set; }
        public MasterChef(string name, int experience, bool hasMichelin) : base(name, experience) 
        {
            HasMichelin = hasMichelin;
        }
        
        public override double CalcBonus()
        {
            if (HasMichelin)
            {
                return 0;
            }
            return 0.25 * Experience;
        }

    }
}
