using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exo_Heritage_01.Models
{
	internal class Developpeur : Employe
	{
		public double Bonus { get; set; }

		public override double CalculerSalaire()
		{
			//return base.CalculerSalaire() + Bonus;
			return SalaireDeBase + Bonus;
		}
	}
}
