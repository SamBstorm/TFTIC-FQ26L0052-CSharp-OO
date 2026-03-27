using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_PolyMorphisme_01.Models
{
	internal class ObjetTresor : ObjetInventaire
	{
		public int Valeur;
		public override void Utiliser()
		{
			base.Utiliser();
			Vendre();
		}
		private void Vendre()
		{
			Console.WriteLine($"Le joueur vend le {Nom} pour  {Valeur}!");
		}
	}
}
