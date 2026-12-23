using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FrancoMarket;

namespace merluzzi
{
    public class Mossa
    {

        public string name;
        public int type; //0 offensive, 1 defensive, 2 support
        public float accuracy;
        public float power;
        public List<string> status;


        public Mossa(string name, int type, float accuracy, float power, List<string> status)
        {
            this.name = name;
            this.type = type;
            this.accuracy = accuracy;
            this.power = power;
            this.status = status;
        }


    }


    public class Merluzzo
    {
        public string Nome;
        public float lunghezza;
        public float peso;
        public float omega3; //growth rate -0.1 - 0.7
        public int numerator;
        public int lvl;
        public int xptresh;
        public int xp;
        public int hpmax;
        public int hp;
        public int atk;
        public List<Mossa> mosse;
        public bool isBaccala = false;
        public int BattleIndex = 0;
        public string sprite;

        public Merluzzo(List<Mossa> mosse, string nome, float lunghezza, float peso, float omega3, int n, int hpmax, int lvl = 1, int xptresh = 100, int xp = 0, int atk = 0, string sprite = "/resources/sprites/merluzzi/merluzzo.jpg")
        {
            Nome = nome;
            this.lunghezza = lunghezza;
            this.peso = peso;
            this.omega3 = omega3;
            numerator = n;
            this.lvl = lvl;
            this.xptresh = xptresh;
            this.xp = xp;
            this.hpmax = hpmax;
            this.hp = hpmax;
            this.atk = atk;
            this.mosse = mosse;
            this.sprite = sprite;
        }
        public void updateData(string nome, float lunghezza, float peso, int req, float omega3)
        {
            Nome = nome;
            this.lunghezza = lunghezza;
            this.peso = peso;
            this.omega3 = omega3;
            this.numerator = req;
        }

        public void DetStats()
        {
            hpmax = (int)((Math.Log((lvl * lvl + 1) * Math.Log(lvl * lvl)) * 3.6f) * peso);
            if (hpmax < 3) hpmax = 3;
            xptresh = (int)(Math.Pow(lvl, 2.7 / (1 - omega3)) * 10 + 100);
            atk = (int)((lunghezza / (Math.Abs(lunghezza) + 10) + 1) * lunghezza);
            return;
        }
        private void LevelUp()
        {
            lvl++;
            xp = 0;
            DetStats();
            return;
        }
        public void UpdateRefresh()
        {
            if (xp >= xptresh) LevelUp();
            else DetStats();
            //eventual checks go here

            hp = hpmax;
            return;
        }
    }
    public static class Utility
    {
        public static List<Mossa> ParseMoveFile(string filename)
        {
            List<Mossa> ret = new List<Mossa>();
            string[] lines = System.IO.File.ReadAllLines(filename);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                parts[2] = parts[1].Replace('.', ',');
                parts[3] = parts[1].Replace('.', ',');
                string name = parts[0].Trim(' ');
                int type = int.Parse(parts[1]);
                float accuracy = float.Parse(parts[2]);
                float power = float.Parse(parts[3]);

                List<string> status = new List<string>();
                for (int i = 4; i < parts.Length; i++)
                {
                    status.Add(parts[i]);
                }
                ret.Add(new Mossa(name, type, accuracy, power, status));
            }
            return ret;
        }

        public static List<Merluzzo> ParseMerluzzoFile(string filename, List<Mossa> moves)
        {
            List<Merluzzo> ret = new List<Merluzzo>();
            string[] lines = System.IO.File.ReadAllLines(filename);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                string length = parts[1].Replace('.', ',');
                string weight = parts[2].Replace('.', ',');
                string omega = parts[3].Replace('.', ',');
                string nome = parts[0];
                float lunghezza = float.Parse(length);
                float peso = float.Parse(weight);
                float omega3 = float.Parse(omega);
                int n = int.Parse(parts[4]);
                int hpmax = int.Parse(parts[5]);
                for (int i = 6; i < parts.Length; i++)
                {
                    string moveName = parts[i];
                    Mossa move = moves.Find(m => m.name == moveName);
                    if (move != null)
                    {
                        ret.Last().mosse.Add(move);
                    }
                }
                Merluzzo mret = new Merluzzo(new List<Mossa>(), nome, lunghezza, peso, omega3, n, hpmax);
                mret.DetStats();
                ret.Add(mret);
            }
            return ret;
        }

        public static void SaveMerluzzoFile(string filename, List<Merluzzo> merluzzos)
        {
            List<string> lines = new List<string>();
            foreach (Merluzzo m in merluzzos)
            {
                string weight = m.peso.ToString().Replace(',', '.');
                string length = m.lunghezza.ToString().Replace(',', '.');
                string omega = m.omega3.ToString().Replace(',', '.');

                string line = $"{m.Nome},{length},{weight},{omega},{m.numerator},{m.hpmax}";
                foreach (Mossa move in m.mosse)
                {
                    line += $",{move.name}";
                }
                lines.Add(line);
            }
            System.IO.File.WriteAllLines(filename, lines);
        }

        public static void SaveMoveFile(string filename, List<Mossa> moves)
        {
            List<string> lines = new List<string>();
            foreach (Mossa m in moves)
            {
                string accuracy = m.accuracy.ToString().Replace(',', '.');
                string power = m.power.ToString().Replace(',', '.');
                string line = $"{m.name},{m.type},{accuracy},{power}";
                foreach (string status in m.status)
                {
                    line += $",{status}";
                }
                lines.Add(line);
            }
            System.IO.File.WriteAllLines(filename, lines);
        }


        public static Merluzzo GenerateMerluzzo(int ELO)
        {
            int seed = Environment.TickCount;
            string[] names = System.IO.File.ReadAllText("../resources/merluzziname.txt").Split(",");
            

            List<Mossa> Mosse = new List<Mossa>();
            
            string[] Mnames = System.IO.File.ReadAllText("../resources/mosse/name.txt").Split(",");
            string[] Mtypes = System.IO.File.ReadAllText("../resources/mosse/type.txt").Split(",");
            List<int> Mtype = new List<int>();
            foreach (string Mp in Mtypes)
            {
                Mtype.Add(int.Parse(Mp));
            }
            string[] Mpows = System.IO.File.ReadAllText("../resources/mosse/power.txt").Split(",");
            List<int> Mpow = new List<int>();
            foreach (string Mp in Mpows)
            {
                Mpow.Add(int.Parse(Mp));
            }
            string[] Maccs = System.IO.File.ReadAllText("../resources/mosse/accuracy.txt").Split(",");
            List<float> Macc = new List<float>();
            foreach (string Ma in Maccs)
            {
                Macc.Add(float.Parse(Ma));
            }

            List<List<string>> Mstat = new List<List<string>>();
            int counter = 0;
            foreach (string linea in System.IO.File.ReadAllLines("../resources/mosse/status")){
                string[] lines = linea.Split(",");
                int counter2 = 0;
                foreach (string lineb in lines)
                {
                    Mstat[counter][counter2] = lineb;
                    counter2++;
                }
                counter++;
            }


            for (int i = 0; i < 2 + (int)(RandomGen.IntervalF((float)(ELO/(2*ELO)), ELO/(ELO + 3000.0f), ref seed)* 2); i++)
            {
                int Randomindex = RandomGen.Interval(0, Mnames.Length, ref seed);
                Mosse.Add(new Mossa(Mnames[Randomindex], Mtype[Randomindex], Mpow[Randomindex], Macc[Randomindex], Mstat[Randomindex]));
            }


            //distribuzione gaussiana polarizzata verso ELO/ELOMAX * NMOSSE per selezionare le mosse di un merluzzo
            //TODO in v 0.3




            //                                                                                                                                                                                                  i'll fix this in v3.0                                  
            Merluzzo Mer = new Merluzzo(Mosse, names[RandomGen.Interval(0, names.Length, ref seed)], RandomGen.IntervalF(1.0f, (float)Math.Log2(ELO), ref seed), RandomGen.IntervalF(2.0f, (float)Math.Log2(ELO) * 2.0f, ref seed), 0.5f, seed, 0);
            Mer.DetStats();

            return Mer;
        }

    }
}
