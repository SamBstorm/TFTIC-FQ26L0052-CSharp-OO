using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_PolyMorphisme_01.Models
{
	internal class Inventaire
	{
		private List<ObjetInventaire> _contenu = new List<ObjetInventaire>();

		public ObjetInventaire[] Contenu
		{
			get
			{
				return _contenu.ToArray();
			}
		}

		public void AjouterObjet(ObjetInventaire objet)
		{
			_contenu.Add(objet);
		}
	}
}
