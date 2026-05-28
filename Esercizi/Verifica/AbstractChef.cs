using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi
{
    public abstract class AbstractChef
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public int Experience { get; private set; }

        public AbstractChef(string name, int experience)
        {
            Id = new Guid();
            Name = name;
            Experience = experience;
        }

        public abstract double CalcBonus();


    }
}
