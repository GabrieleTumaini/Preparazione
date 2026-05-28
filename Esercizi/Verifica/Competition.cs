using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercizi
{
    public class Competition
    {
        public List<Judge> Judges = new List<Judge>();
        public List<AbstractChef> Chefs = new List<AbstractChef>();

        public Competition()
        {
            Judges = new List<Judge>();
            Chefs = new List<AbstractChef>();
        }

        public void AddJudge(Judge adding)
        {
            Judges.Add(adding);
        }

        public void AddChef(AbstractChef adding)
        {
            Chefs.Add(adding);
        }

        public List<Dish> NewCompetition()
        {
            List<Dish> Dishes = new List<Dish>();
            for (int i = 0; i < Chefs.Count; i++)
            {
                Dishes.Add(new Dish("", "", Chefs[i]));
            }
            for (int j = 0; j < Dishes.Count; j++)
            {
                for (int k = 0; k < Judges.Count; k++)
                {
                    Dishes[j].AddTecnicVote(Judges[k].VoteTecnic());
                    Dishes[j].AddFlavourVote(Judges[k].VoteFlavour());
                }
            }
            Dishes.Sort();
            return Dishes;
        }




    }
}
