using Demo_Indexeur_01.Models;

namespace Demo_Indexeur_01
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Paquet deck = new Paquet();
			deck.Initialiser();
			Console.WriteLine(deck.NbCartes);

			for(int i = 0; i < deck.NbCartes; i++)
			{
				Carte c = deck[i];
				Console.WriteLine($"{c.Valeur} de {c.Couleur}");
			}

			int position = deck[Enums.Couleurs.Trefle, Enums.Valeurs.Neuf];
			Console.WriteLine($"{deck[position].Valeur} de {deck[position].Couleur}");

			deck = deck + new Carte() { 
				Couleur = Enums.Couleurs.Pique, 
				Valeur = Enums.Valeurs.Roi };

			Console.WriteLine(deck.NbCartes);
			for (int i = 0; i < deck.NbCartes; i++)
			{
				Carte c = deck[i];
				Console.WriteLine($"{c.Valeur} de {c.Couleur}");
			}

		}
	}
}
