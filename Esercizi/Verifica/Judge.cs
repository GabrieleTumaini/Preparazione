using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi
{
    public class Judge
    {
        public Random random;
        public Judge()
        {
            random = new Random();

        }
        public int VoteTecnic()
        {
            return random.Next(1,11);
        }

        public int VoteFlavour()
        {
            return random.Next(1, 11);
        }

    }
}
