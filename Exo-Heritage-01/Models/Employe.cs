using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exo_Heritage_01.Models
{
	internal class Employe
	{
		public string Nom { get; set; }
		public double SalaireDeBase { get; set; } = 3500;

		public virtual double CalculerSalaire()
		{
			return SalaireDeBase;
		}
	}
}
