using Demo_Indexeur_01.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Indexeur_01.Models
{
	internal class Paquet
	{
		private List<Carte> _cartes { get; set; } = new List<Carte>();

		public ushort NbCartes
		{
			get { return (ushort)_cartes.Count; }
		}

		public Carte[] Cartes
		{
			get { return _cartes.ToArray(); }
		}

		public Carte this[int index]
		{
			get {
				return _cartes[index];
			}
			private set {
				_cartes[index] = value;
			}
		}

		public int this[Couleurs col, Valeurs val]
		{
			get
			{
				for (int i = 0; i < NbCartes; i++)
				{
					if (_cartes[i].Couleur == col && _cartes[i].Valeur == val)
					{
						return i;
					}
				}
				return -1;
			}
		}

		public void Initialiser() {
			foreach (Valeurs val in Enum.GetValues<Valeurs>())
			{
				foreach (Couleurs col in Enum.GetValues<Couleurs>())
				{
					_cartes.Add(new Carte() { Valeur = val, Couleur = col });
				}
			}
		}

		/*public void AjouterCarte(Carte carte)
		{
			_cartes.Add(carte);
		}*/

		public void AjouterCarte(Carte carte) => _cartes.Add(carte);

		public static Paquet operator +(Paquet left, Carte right)
		{
			left._cartes.Add(right);
			return left;
		}
	}
}
