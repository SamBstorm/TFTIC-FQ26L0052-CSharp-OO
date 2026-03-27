using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_PolyMorphisme_01.Models
{
	internal class ObjetInventaire
	{
		public string Nom { get; set; }

		public virtual void Utiliser()
		{
			Console.WriteLine($"Le joueur utilise {Nom}");
		}
	}
}
