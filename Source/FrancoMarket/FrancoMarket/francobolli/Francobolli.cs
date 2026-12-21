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
            this.id = id;
        }

        public bool exists(float valore, string nome, string valuta, string id)
        {
            return this.valore == valore && this.nome == nome && this.valuta == valuta && this.id == id;
        }
    }
    public class Collezione {
        public List<string> posseduti;

        public Collezione()
        {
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
        public List<Francobollo> Francobolli;
        public List<Image> Sprites;
        public List<string> IDs;
        //sprite[0] is linked to IDs[0]

        public CollezioneDev()
        {
            this.Francobolli = new List<Francobollo>();
            this.posseduti = new List<string>();
            this.Sprites = new List<Image>();
        }

        //overloaded functions for more complex (developer) francobollo management
        public void save(string percorso)
        {
            List<string> lines = new List<string>();
            foreach (Francobollo f in Francobolli)
            {
                if (f.nome[0] == ' ') f.nome = f.nome.Remove(0, 1);
                if (f.id[0] == ' ') f.id = f.id.Remove(0, 1);
                if (f.valuta[0] == ' ') f.valuta = f.valuta.Remove(0, 1);
                string val = f.valore.ToString(CultureInfo.InvariantCulture);
                val = val.Replace(',', '.');

                string info = $"{{\"{f.id}\", \"{f.nome}\", {val}, \"{f.valuta}\"}}";
                lines.Add(info);
            }
            System.IO.File.WriteAllLines(percorso, lines);
        }
        public void load(string percorso)
        {
            string[] Temp = System.IO.File.ReadAllLines(percorso);
            foreach (string T in Temp)
            {
                string[] parts = T.Trim('{', '}', ' ').Replace("\"", "").Split(',');
                string val = parts[2].Replace('.', ',');
                float valore = float.Parse(val, CultureInfo.InvariantCulture);

                if (parts[1][0] == ' ') parts[1] = parts[1].Remove(0, 1);
                if (parts[0][0] == ' ') parts[0] = parts[0].Remove(0, 1);
                if (parts[3][0] == ' ') parts[3] = parts[3].Remove(0, 1);

                Francobollo f = new Francobollo(valore,parts[1],parts[3],parts[0]);
                Francobolli.Add(f);
            }
        }

        public void loadSprites(string percorso = "FileImportantissimo.txt")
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


/* example implementation for verri
 * 
 * 
 * DEVCOL = CollezioneDev()
 * DEVCOL.load(Francoinfo.txt)
 * DEVCOL.loadSprites(resources/sprites/francobolli/FileImportantissimo.txt)
 * 
 * C1 = Collezione()
 * C1.load(C1f.txt)
 * 
 * C1.posseduti sarà la lista di ID dei francobolli
 * per stamparli a schermo fai
 * 
 * DEVCOL.images[find(DEVCOL.IDs, IDFRANCOBOLLO]
 * 
 * dove IDFRANCOBOLLO è posseduti[i]
 * 
 * i Forms DEV usano CollezioneDev per designare nuovi francobolli
 * gli utenti banana usano Collezione per tenere traccia dei francobolli owned;
 * 
 * 
 */
