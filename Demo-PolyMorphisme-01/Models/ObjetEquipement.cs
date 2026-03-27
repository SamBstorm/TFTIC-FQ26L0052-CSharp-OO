using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_PolyMorphisme_01.Models
{
	internal class ObjetEquipement : ObjetInventaire
	{
		public int Bonus { get; set; }
		public string Stat { get; set; }
		public override void Utiliser()
		{
			base.Utiliser();
			Equiper();
		}
		private void Equiper()
		{
			Console.WriteLine($"Le joueur s'équipe de son {Nom}. Il gagne {Bonus} en {Stat}");
		}
	}
}
