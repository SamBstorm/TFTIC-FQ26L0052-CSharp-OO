using Exo_Banque.Models;

namespace Exo_Banque
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personne p1 = new Personne()
            {
                Nom = "Legrain",
                Prenom = "Samuel",
                DateNaiss = new DateTime(1987, 9, 27)
                //DateNaiss = DateTime.Parse("27-09-1987")
            };

            Console.WriteLine($"Personne p1 :\nNom : {p1.Nom}\nPrénom : {p1.Prenom}\nDate de naissance : {p1.DateNaiss}");

            Courant c1 = new Courant()
            {
                Numero = "BE01",
                Titulaire = p1,
                LigneDeCredit = 50
            };

            p1.Nom = "Doe";

            Console.WriteLine($"Courant c1 :\nNumero : {c1.Numero}\nSolde : {c1.Solde}\nLigne de credit : {c1.LigneDeCredit}\nTitulaire : {c1.Titulaire.Nom} {c1.Titulaire.Prenom} {c1.Titulaire.DateNaiss}");

            c1.Depot(1_000_000);
            c1.Retrait(1_000_050);
        }
    }
}
