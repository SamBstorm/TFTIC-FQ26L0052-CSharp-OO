using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Heritage_01
{
	internal class Poisson : Animal
	{
		public override void Crier()
		{
			Console.WriteLine("Blup blup");
		}
	}
}
