using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi
{
    public class Dish: IComparable<Dish>
    {
        public string DishName { get; private set; }
        public string DisDescription { get; private set; }
        public List<int> TecnicVote { get; private set; }
        public List<int> FlavourVote { get; private set; }
        public AbstractChef Chef { get; private set; }
        

        public Dish(string dishName, string dishDescription, AbstractChef chef)
        {
            DishName = dishName;
            DisDescription = dishDescription;
            TecnicVote = new List<int>();
            FlavourVote = new List<int>();
            Chef = chef;
        }

        public void AddTecnicVote(int vote)
        {
            TecnicVote.Add(vote);
        }

        public void AddFlavourVote(int vote)
        {
            FlavourVote.Add(vote);
        }

        public int CompareTo(Dish? other)
        {
            int technicpoints = 0;
            int tastepoints = 0;
            int othertechnicpoints = 0;
            int othertastepoints = 0;

            for (int i = 0; i < TecnicVote.Count; i++)
            {
                technicpoints += TecnicVote[i];
                tastepoints += FlavourVote[i];
                othertechnicpoints += other.TecnicVote[i];
                othertastepoints += other.FlavourVote[i];
            }

            technicpoints /= TecnicVote.Count;
            tastepoints /= FlavourVote.Count;
            othertechnicpoints /= other.TecnicVote.Count;
            othertastepoints /= other.FlavourVote.Count;

            double value = technicpoints + tastepoints + Chef.CalcBonus();
            double othervalue = othertechnicpoints + othertastepoints + other.Chef.CalcBonus();

            if (value > othervalue)
                return -1;
            else if (value == othervalue)
                return 0;
            else
                return 1;
        }
    }
}
