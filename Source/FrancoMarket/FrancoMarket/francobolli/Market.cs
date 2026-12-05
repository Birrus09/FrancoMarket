using FrancoMarket;
using merluzzi;
using System;



namespace Market
{
    public class Squad
    {
        public List<Merluzzo> Merluzzi;
        public string name;
        public Squad(string name, List<Merluzzo> merluzzi)
        {
            this.name = name;
            this.Merluzzi = merluzzi;
        }
        public void SwapMerluzzo(int index1, int index2)
        {
            Merluzzo temp = Merluzzi[index1];
            Merluzzi[index1] = Merluzzi[index2];
            Merluzzi[index2] = temp;
        }
        public Merluzzo AddMerluzzo(Merluzzo merluzzo, int index)
        {
            Merluzzo merluzzot = Merluzzi[index];
            Merluzzi[index] = merluzzo;
            return merluzzot;
            //returns the swapped merluzzo
        }
        public Merluzzo RemoveMerluzzo(int index)
        {
            Merluzzo merluzzot = Merluzzi[index];
            Merluzzi[index] = null;
            return merluzzot;
        }
    }
    public class Utente
    {
        public int ELO;
        public List<Merluzzo> Merluzzi;
        public Collezione Collezione;
        public Squad squadra;

        public Utente(List<Merluzzo> merluzzi, Collezione Collezione, Squad squadra, int ELO = 400)
        {
            this.ELO = ELO;
            this.Merluzzi = merluzzi;
            this.Collezione = Collezione;
            this.squadra = squadra;
        }

        public string GetInput(Merluzzo merluzzo)
        {
            string input;
            input = Console.ReadLine();
            return input;
        }
    }
    public class AI : Utente
    {
        public AI(List<Merluzzo> merluzzi, Collezione Collezione, Squad squadra, int ELO = 400) : base(merluzzi, Collezione, squadra, ELO)
        {
        }

        public string GetInput(Merluzzo merluzzo)
        {
            //overloaded function for AI
            //process merluzzo and return index of used move and vector of targets;
            //temporarily return random moves with random targets


            return "0,{0}";
        }

    }


    public class Game
    {
        public Squad Squad1;
        public Squad Squad2;

        // 0    1      2
        //    3     4      5
        //index of merluzzi

        public List<Merluzzo> PriorityQueue = new List<Merluzzo>();
        public int Winner;
        public Game(Utente u1, Utente u2)
        {
            int turn = 0;
            this.Squad1 = u1.squadra;
            this.Squad2 = u2.squadra;
            this.Winner = 0;
            int squad1alive = Squad1.Merluzzi.Count();
            int squad2alive = Squad2.Merluzzi.Count();
            while (squad1alive > 0 && squad2alive > 0)
            {

                turn++;
                for (int i = 0; i < Squad1.Merluzzi.Count(); i++)
                {
                    string input = u1.GetInput(Squad1.Merluzzi[i]);
                    //parse moves and apply

                }
                for (int i = 0; i < Squad2.Merluzzi.Count(); i++)
                {
                    string input = u2.GetInput(Squad2.Merluzzi[i]);
                    //parse moves and apply
                }


                if (squad1alive == 0)
                {
                    Winner = 2;
                }
                else if (squad2alive == 0)
                {
                    Winner = 1;
                }
                else if (turn > 100)
                {
                    Winner = 0;
                }
            }


        }


    }


    public static class ELO
    {
        public static void UpdateELO(ref Utente winner, ref Utente loser, bool draw = false)
        {
            int K = 32;
            if (loser.ELO > 1400 && winner.ELO > 1400)
            {
                K = 16;
            }
            double EvaluationA = 1 / (1 + Math.Pow(10, (winner.ELO - loser.ELO) / 400));
            double EvaluationB = 1 / (1 + Math.Pow(10, (loser.ELO - winner.ELO) / 400));
            if (draw)
            {
                winner.ELO += (int)(K * (0.5f - EvaluationA));
                loser.ELO += (int)(K * (0.5f - EvaluationB));
                return;
            }
            winner.ELO += (int)(K * (1 - EvaluationA));
            loser.ELO += (int)(K * (0 - EvaluationB));
        }
    }



    public class FMarket
    {
        public List<Utente> Players;
        public List<Utente> Active_Players;


        public (int, int) Matchup(Utente p1)
        {
            Active_Players.Sort((a, b) => b.ELO.CompareTo(a.ELO));
            int index = Active_Players.FindIndex(p => p == p1);
            if (index == 0)
            {
                return (index, index + 1);
            }
            return (index, index - 1);
        }

        public void Game(int p1, int p2)
        {
            int winner = 0;
            Utente P1 = Active_Players[p1];
            Utente P2 = Active_Players[p2];

            //game



            if (winner == 1)
            {
                ELO.UpdateELO(ref P1, ref P2);

            }
            else if (winner == 2)
            {
                ELO.UpdateELO(ref P2, ref P1);

            }
            else
            {
                ELO.UpdateELO(ref P2, ref P1, true);
            }
        }
    }

}
