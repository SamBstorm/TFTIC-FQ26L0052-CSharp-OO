using Demo_Indexeur_01.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Indexeur_01.Models
{
	public class Carte
	{
		private Valeurs _valeur;
		public Valeurs Valeur
		{
			get
			{
				return _valeur;
			}
			set
			{
				_valeur = value;
			}
		}

		public Couleurs Couleur { get; set; }
	}
}
