using Exo_Heritage_01.Models;

namespace Exo_Heritage_01
{
	internal class Program
	{
		static void Main(string[] args)
		{
			List<Employe> employes = new List<Employe>()
			{
				new Employe() { Nom = "Samuel" },
				new Developpeur() { Nom = "Quentin", Bonus = 500 },
				new Manager() {	Nom = "Thierry", NombreDeProjets = 3 }
			};

			foreach (Employe e in employes)
			{
				Console.WriteLine($"{e.Nom} gagne {e.CalculerSalaire()} euros par mois.");
				// Pattern matching
				/*if(e is Developpeur)
				{
					Developpeur dev = (Developpeur)e;
					Console.WriteLine($"En tant que développeur, il a un bonus de {dev.Bonus}");
				}
				else if(e is Manager m)
				{
					Console.WriteLine($"En tant que manager, il a droit à un bonus de 100 euros par projets.\nIl en a {m.NombreDeProjets}.");
				}*/
				switch (e){
					case Developpeur dev:
						Console.WriteLine($"En tant que développeur, il a un bonus de {dev.Bonus}");
						break;
					case Manager m:
						Console.WriteLine($"En tant que manager, il a droit à un bonus de 100 euros par projets.\nIl en a {m.NombreDeProjets}.");
						break;
				}
			}

		}
	}
}
