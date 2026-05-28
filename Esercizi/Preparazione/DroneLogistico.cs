using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi.Preparazione
{
    public class DroneLogistico : AbstractMacchina
    {
        public DroneLogistico(Guid serie, int produzione, int consumo) : base(serie, produzione, consumo) 
        {
            HasCalibrazione = true;
            TempoCalibrazione = 5;
        }

        public override void CalcolaUsura()
        {
            Usura = ConsumoBase * 0.8;
        }
    }
}
