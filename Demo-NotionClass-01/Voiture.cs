using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_NotionClass_01
{
    public class Voiture
    {
        public string couleur;
        public int km;
        public int nbRoues;

        public void Klaxonner()
        {
            Console.WriteLine("Pouet pouet!");
        }
    }
}
