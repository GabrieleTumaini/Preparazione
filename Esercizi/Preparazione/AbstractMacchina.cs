using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi.Preparazione
{
    public abstract class AbstractMacchina : IEquatable<AbstractMacchina>, IComparable<AbstractMacchina>
    {
        public Guid NumeroSerie { get; private set; }
        public int AnnoProduzione { get; private set; }
        public int ConsumoBase { get; private set; }
        public double Usura { get; set; }
        public bool HasCalibrazione { get; set; }
        public int TempoCalibrazione { get; set; }
        public AbstractMacchina(Guid serie, int produzione, int consumo)
        {
            NumeroSerie = serie;
            AnnoProduzione = produzione;
            ConsumoBase = consumo;
        }
        public abstract void CalcolaUsura();

        public bool Equals(AbstractMacchina? other)
        {
            return this.NumeroSerie == other.NumeroSerie && this.AnnoProduzione == other.AnnoProduzione;
        }

        public string Calibrazione(AbstractMacchina macchina)
        {
            if (HasCalibrazione)
            {
                return $"Tempo di calibrazione: {TempoCalibrazione} minuti";
            }
            return "La Macchina non dispone di calibrazione!";
        }

        public int CompareTo(AbstractMacchina? other)
        {
            if (other.ConsumoBase < this.ConsumoBase)
            {
                return -1;
            }
            else if (other.ConsumoBase > this.ConsumoBase)
            {
                return 1;
            }
            else
                return this.AnnoProduzione.CompareTo(other.AnnoProduzione);
            
        }
    }
}
