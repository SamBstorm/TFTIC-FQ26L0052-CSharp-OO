using Demo_PolyMorphisme_01.Models;

namespace Demo_PolyMorphisme_01
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Démonstration inventaire et polymorphisme :");
			Inventaire sacADos = new Inventaire();

			ObjetInventaire loot1 = new ObjetSoin() { Nom = "Potion", PV = 20 };
			ObjetInventaire loot2 = new ObjetEquipement() { Nom = "Epée", Bonus = 5, Stat = "Attak" };
			ObjetInventaire loot3 = new ObjetTresor() { Nom = "Pepite", Valeur = 5000 };
			ObjetInventaire loot4 = new ObjetQuete() { Nom = "Clé du donjon", Effet="donner accès au donjon" };

			sacADos.AjouterObjet(loot1);
			sacADos.AjouterObjet(loot2);
			sacADos.AjouterObjet(loot3);
			sacADos.AjouterObjet(loot4);

			for (int i = 0; i < sacADos.Contenu.Length; i++)
			{
				ObjetInventaire obj = sacADos.Contenu[i];
				Console.WriteLine($"{i+1}) {obj.Nom}");
			}

			Console.WriteLine("Quel objet utiliser ?");
			int choix = int.Parse(Console.ReadLine()!);

			sacADos.Contenu[choix - 1].Utiliser();
		}
	}
}
