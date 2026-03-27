using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Heritage_01
{
	internal class Animal
	{
		public DateOnly Birthdate { get; set; }
		public string Name { get; set; }

		private string _espece { get; set; }

		public string SeDecrire()
		{
			return $"Je suis un {_espece} qui se nomme {Name} et est né {Birthdate}.";
		}

		public virtual void Crier()
		{
			Console.WriteLine("Raaorr!");
		}

		public override string ToString()
		{
			return $"Animal\nName : {Name}\nBirthDate : {Birthdate}";
		}
	}
}
