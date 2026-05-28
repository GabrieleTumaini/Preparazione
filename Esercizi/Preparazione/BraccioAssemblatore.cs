using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi.Preparazione
{
    public class BraccioAssemblatore : AbstractMacchina
    {
        
        public BraccioAssemblatore(Guid serie, int produzione, int consumo) : base(serie, produzione, consumo)
        {
            HasCalibrazione = true;
            TempoCalibrazione = 15;
        }

        public override void CalcolaUsura()
        {
            Usura = ConsumoBase * 1.5;
        }
    }
}
