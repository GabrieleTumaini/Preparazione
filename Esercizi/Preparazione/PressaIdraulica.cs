using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi.Preparazione
{
    public class PressaIdraulica : AbstractMacchina
    {
        public PressaIdraulica(Guid serie, int produzione, int consumo) : base(serie, produzione, consumo) { }

        public override void CalcolaUsura()
        {
            Usura = ConsumoBase * 2.5;
        }
    }
}
