using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_PolyMorphisme_01.Models
{
	internal class ObjetQuete : ObjetInventaire
	{
		public string Effet { get; set; }
		public override void Utiliser()
		{
			base.Utiliser();
			Activer();
		}
		private void Activer()
		{
			Console.WriteLine($"En utilisant le {Nom}, il se passe {Effet}.");
		}
	}
}
