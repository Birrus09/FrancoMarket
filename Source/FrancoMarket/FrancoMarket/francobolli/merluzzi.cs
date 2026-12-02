using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace merluzzi
{
    public class Mossa{

    }


    public class Merluzzo
    {
        public string Nome;
        public float lunghezza;
        public float peso;
        public float omega3; //growth rate 0.7 - 0.85
        public int numerator;
        public int lvl;
        public int xptresh;
        public int xp;
        public int hpmax;
        public int hp;
        public int atk;
        public List<Mossa> mosse;

        public Merluzzo(string nome, float lunghezza, float peso, float omega3,int n, int hpmax, int lvl = 1, int xptresh = 100, int xp = 0, int atk = 0, List<Mossa> mosse = new List<Mossa>())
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
        }
        public void DetStats(){
            hpmax = (int)(log((lvl * lvl + 1)*log(lvl*lvl))*3.6f) * peso;
            if (hpmax < 3) hpmax = 3;
            xptresh =  (int)(pow(lvl, 2.7 / (10 - omega3 * 10)) * 10 + 100);
            atk = (int)(0.5 * (lunghezza / (abs(lunghezza) + 10) + 1)) * lunghezza;
            return;
        }
        private void LevelUp(){
            lvl++;
            xp = 0;
            DetStats();
            return;
        }
        public void UpdateRefresh(){
            if (xp >= xptresh) LevelUp();
            //eventual checks go here

            hp = hpmax;
            return;
        }
    }
}
