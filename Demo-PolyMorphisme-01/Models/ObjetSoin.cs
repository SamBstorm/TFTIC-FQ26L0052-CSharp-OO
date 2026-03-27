using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_PolyMorphisme_01.Models
{
	internal class ObjetSoin : ObjetInventaire
	{
		public int PV { get; set; }

		public override void Utiliser()
		{
			base.Utiliser();
			Soigner();
		}
		private void Soigner()
		{
			Console.WriteLine($"Le joueur re-gagne ses {PV} PV!");
		}
	}
}
