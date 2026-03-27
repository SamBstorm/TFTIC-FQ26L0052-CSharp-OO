using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exo_Heritage_01.Models
{
	internal class Manager : Employe
	{
		public ushort NombreDeProjets { get; set; }

		public override double CalculerSalaire()
		{
			return base.CalculerSalaire() + (NombreDeProjets * 100);
		}
	}
}
