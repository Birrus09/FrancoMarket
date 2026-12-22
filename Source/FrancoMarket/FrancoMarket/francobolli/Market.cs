using FrancoMarket;
using merluzzi;
using System;
using System.DirectoryServices;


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
            //returns the swapped merluzzo
        }
    }
    public class Utente
    {
        public string nome;
        public int ELO;
        public List<Merluzzo> Merluzzi;
        public Collezione Collezione;
        public string device;
        public Squad squadra;

        public Utente(string nome, List<Merluzzo> merluzzi, Collezione Collezione, string device, Squad squadra, int ELO = 400)
        {
            this.ELO = ELO;
            this.Merluzzi = merluzzi;
            this.Collezione = Collezione;
            this.squadra = squadra;
            this.device = device;
            this.nome = nome;
        }

        public string GetInput(Merluzzo merluzzo, int squad1 = 1)
        {
            //temporaneo
            string input;
            input = Console.ReadLine();
            return input;
        }

        public string OffriScommessa(string input)
        {
            string ret = Console.ReadLine();
            return ret;
        }

        public bool checkagreeance(string offer)
        {
            return true;
        }

        public void Removef(string francobolli)
        {
            //pass
        }

        public void Addf(string francobolli)
        {
            //pass
        }
    }
    public class AI : Utente
    {
        private int LastOfferValue = 0;
        public AI(string nome, List<Merluzzo> merluzzi, Collezione Collezione, string device, Squad squadra, int ELO = 400) : base(nome, merluzzi, Collezione, device, squadra, ELO)
        {
            this.ELO = ELO;
            this.Merluzzi = merluzzi;
            this.Collezione = Collezione;
            this.squadra = squadra;
            this.device = device;
            this.nome = nome;
        }

        public string GetInput(Merluzzo merluzzo, int squad1 = 1)
        {
            //overloaded function for AI
            //process merluzzo and return index of used move and vector of targets;
            //temporarily return random moves with random targets

            string output = "";
            int seed = (int)Environment.TickCount;
            int rand = RandomGen.Interval(0, 2, ref seed);
            output += $"{rand}, ";
            switch (merluzzo.mosse[rand].type)
            {
                case 0:
                    {
                        int rand2 = RandomGen.Interval(0, 2, ref seed) + squad1 * 3;
                        output += $"{rand2}";
                        break;
                    }
                case 2:
                    {
                        int rand2 = RandomGen.Interval(0, 2, ref seed) + (1 - squad1) * 3;
                        output += $"{rand2}";
                        break;
                    }
                case 1:
                    {
                        output += $"{merluzzo.BattleIndex}";
                        break;
                    }
            }

            return output;
        }

        public string OffriScommessa(string input)
        {
            //return the codes of offered francobolli separated by comma
            //check if the AI actually got them
            //List<string> sortedIDs = new List();
            return "0";

        }

        public bool checkagreeance(string offer)
        {
            /* string[] ParsedBolli = offer.split(",");
            float PerceivedValue = 0;
            for (int i = 0; i < ParsedBolli.Length; i++){
                if (!(Collezione.posseduti.find(ParsedBolli[i]))){
                    PerceivedValue += Utility.ConvertValute(ParsedBolli[i].valuta) * 1.2f * ParsedBolli[i].valore;
                }
                else{
                    PerceivedValue += Utility.ConvertValute(ParsedBolli[i].valuta) * 0.8f * ParsedBolli[i].valore;
                }
            }
            */
            //return sigmoide offsettata -0.4 di probabilità
            return true;
        }

    }


    public class Gamec
    {
        public Squad Squad1;
        public Squad Squad2;

        // 0    1      2
        //    3     4      5
        //index of merluzzi

        public List<Merluzzo> PriorityQueue = new List<Merluzzo>();
        public int Winner;

        public Gamec(Squad squad1, Squad squad2)
        {
            Squad1 = squad1;
            Squad2 = squad2;
        }
        public int PlayGame(Utente u1, Utente u2)
        {
            int turn = 0;
            for (int i = 0; i < u1.squadra.Merluzzi.Count(); i++)
            {
                u1.squadra.Merluzzi[i].BattleIndex = i;
            }
            for (int i = 0; i < u2.squadra.Merluzzi.Count(); i++)
            {
                u2.squadra.Merluzzi[i].BattleIndex = i + 3;
            }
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
                    if (!Squad1.Merluzzi[i].isBaccala)
                    {
                        string input = u1.GetInput(Squad1.Merluzzi[i]);
                        string[] info = input.Split(',');
                        int mossaindex = Convert.ToInt32(info[0]);
                        Mossa mossausata = Squad1.Merluzzi[i].mosse[mossaindex];
                        if (mossausata.type == 0)
                        {
                            for (int j = 0; j < info.Length - 1; j++)
                            {
                                int target = Convert.ToInt32(info[j]);
                                if (target > 2)
                                {
                                    Squad2.Merluzzi[target - 3].hp -= (int)(mossausata.power * Squad1.Merluzzi[i].atk);
                                    if (Squad2.Merluzzi[target - 3].hp < 1)
                                    {
                                        Squad2.Merluzzi[target - 3].isBaccala = true;
                                        squad2alive--;
                                    }
                                }
                                else
                                {
                                    Squad1.Merluzzi[target].hp -= (int)(mossausata.power * Squad1.Merluzzi[i].atk);
                                    if (Squad1.Merluzzi[target].hp < 1)
                                    {
                                        Squad1.Merluzzi[target].isBaccala = true;
                                        squad1alive--;
                                    }
                                }
                            }
                        }
                        else if (mossausata.type == 1)
                        {
                            for (int j = 0; j < info.Length - 1; j++)
                            {
                                int target = Convert.ToInt32(info[j]);
                                if (target > 2)
                                {
                                    Squad2.Merluzzi[target - 3].hp += (int)(mossausata.power * Squad1.Merluzzi[i].atk);
                                }
                                else
                                {
                                    Squad1.Merluzzi[target].hp += (int)(mossausata.power * Squad1.Merluzzi[i].atk);
                                }
                            }

                        }
                        else
                        {
                            // future development
                        }
                    }
                }
                for (int i = 0; i < Squad2.Merluzzi.Count(); i++)
                {
                    if (!Squad2.Merluzzi[i].isBaccala)
                    {
                        string input = u2.GetInput(Squad2.Merluzzi[i]);
                        string[] info = input.Split(',');
                        int mossaindex = Convert.ToInt32(info[0]);
                        Mossa mossausata = Squad2.Merluzzi[i].mosse[mossaindex];
                        if (mossausata.type == 0)
                        {
                            for (int j = 0; j < info.Length - 1; j++)
                            {
                                int target = Convert.ToInt32(info[j]);
                                if (target > 2)
                                {
                                    Squad2.Merluzzi[target - 3].hp -= (int)(mossausata.power * Squad2.Merluzzi[i].atk);
                                    if (Squad2.Merluzzi[target - 3].hp < 1)
                                    {
                                        Squad2.Merluzzi[target - 3].isBaccala = true;
                                        squad2alive--;
                                    }
                                }
                                else
                                {
                                    Squad1.Merluzzi[target].hp -= (int)(mossausata.power * Squad2.Merluzzi[i].atk);
                                    if (Squad1.Merluzzi[target].hp < 1)
                                    {
                                        Squad1.Merluzzi[target].isBaccala = true;
                                        squad1alive--;
                                    }
                                }
                            }
                        }
                        else if (mossausata.type == 1)
                        {
                            for (int j = 0; j < info.Length - 1; j++)
                            {
                                int target = Convert.ToInt32(info[j]);
                                if (target > 2)
                                {
                                    Squad2.Merluzzi[target - 3].hp += (int)(mossausata.power * Squad2.Merluzzi[i].atk);
                                }
                                else
                                {
                                    Squad1.Merluzzi[target].hp += (int)(mossausata.power * Squad2.Merluzzi[i].atk);
                                }
                            }

                        }
                    }
                }
                if ((squad1alive == 0 && squad2alive == 0) || turn > 100)
                {
                    Winner = 0;
                }
                if (squad1alive == 0)
                {
                    Winner = 2;
                }
                else if (squad2alive == 0)
                {
                    Winner = 1;
                }

            }
            return Winner;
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
        public List<Utente> Queued_Players;


        public (int, int) Matchup(Utente p1)
        {
            Queued_Players.Sort((a, b) => b.ELO.CompareTo(a.ELO));
            int index = Queued_Players.FindIndex(p => p == p1);
            if (index == 0)
            {
                return (index, index + 1);
            }
            return (index, index - 1);
        }

        public int Game(int p1, int p2)
        {
            int winner = 0;
            Utente P1 = Queued_Players[p1];
            Utente P2 = Queued_Players[p2];

            Gamec G = new Gamec(P1.squadra, P2.squadra);
            winner = G.PlayGame(P1, P2);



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

            return winner;
        }

        public void BET(Utente u1, Utente u2, Utente USER)
        {
            //utente 1 scomette su 1, utente 2 scomette su 2
            string offer = u2.OffriScommessa("init");
            string counteroffer = "";
            bool agreed = false;
            string offerpool = "";
            while (!agreed)
            {
                counteroffer = u1.OffriScommessa(offer);
                offer = u2.OffriScommessa(counteroffer);
                if (u1.checkagreeance(offer) && u2.checkagreeance(counteroffer) == true)
                {
                    u1.Removef(counteroffer);
                    u2.Removef(offer);
                    offerpool = offer + counteroffer;
                    agreed = true;
                };
            }
            (int U1, int U2) M = Matchup(USER);
            int outcome = Game(M.U1, M.U2);
            if (outcome == 1)
            {
                u1.Addf(offerpool);
            }
            else if (outcome == 2)
            {
                u2.Addf(offerpool);
            }
            else
            {
                //refund
                u1.Addf(counteroffer);
                u2.Addf(offer);
            }
        }
    }
}
