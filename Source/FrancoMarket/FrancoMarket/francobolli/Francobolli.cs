using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.LinkLabel;

namespace FrancoMarket
{
    public class Francobollo
    {
        public float valore;
        public string nome;
        public string valuta;
        public string id;

        public Francobollo(float valore = 0, string nome = "aaa", string valuta = "euro", string id = "1")
        {
            this.valore = valore;
            this.nome = nome;
            this.valuta = valuta;
        }
    }
    public class Collezione {
        public List<Francobollo> Francobolli;
        public List<string> posseduti;

        public Collezione()
        {
            this.Francobolli = new List<Francobollo>();
            this.posseduti = new List<string>();
        }

        public void save(string percorso)
        {
            //decrypt file
            System.IO.File.WriteAllLines(percorso, posseduti);
        }

        public void load(string percorso)
        {
            string[] Temp = System.IO.File.ReadAllLines(percorso);
            foreach (string T in Temp)
            {
                posseduti.Add(T);
            }
            //encrypt file

        }
    
    }

    //used to design francobolli and store images in memory at runtime
    public class CollezioneDev : Collezione
    {
        public List<Image> Sprites;
        public List<string> IDs;
        //sprite[0] is linked to IDs[0]
        

        public void save(string percorso)
        {
            List<string> lines = new List<string>();
            foreach (Francobollo f in Francobolli)
            {
                string info = f.nome + f.valore.ToString() + f.valuta + f.id;
                lines.Add(info);
                System.IO.File.WriteAllLines(percorso, lines);
            }
        }
        public void load(string percorso)
        {
            string[] Temp = System.IO.File.ReadAllLines(percorso);
            foreach (string T in Temp)
            {
                string[] parts = T.Split(',');
                Francobollo f = new Francobollo(float.Parse(parts[1]), parts[0], parts[2], parts[3]);
                Francobolli.Add(f);
            }
        }

        public void loadSprites(string percorso)
        {
            string[] Temp = System.IO.File.ReadAllLines(percorso);
            foreach (string T in Temp)
            {
                IDs.Add(T);
                Sprites.Add(Image.FromFile(T));
            }
        }
    }

    

}
