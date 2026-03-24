using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exo_Banque.Models
{
    internal class Courant
    {
        public string Numero { get; set; }
        public double Solde { get; private set; }

        private double _ligneDeCredit;

        public double LigneDeCredit
        {
            get { return _ligneDeCredit; }
            set {
                if (value < 0) return;  //Remplacer par un message d'erreur
                _ligneDeCredit = value;
            }
        }

        public Personne Titulaire { get; set; }

        public void Depot(double montant)
        {
            if (montant <= 0) return; //Remplacer par un message d'erreur
            Solde += montant;
        }

        public void Retrait(double montant)
        {
            if (montant <= 0) return; //Remplacer par un message d'erreur
            if (montant > Solde + LigneDeCredit) return;  //Remplacer par un message d'erreur
            Solde -= montant;
        }
    }
}
