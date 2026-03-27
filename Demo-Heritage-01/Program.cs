namespace Demo_Heritage_01
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Poisson p = new Poisson()
			{
				Birthdate = new DateOnly(2026, 3, 26),
				Name = "Nemo"
			};

			Console.WriteLine(p.SeDecrire());
			p.Crier();

			Requin r = new Requin()
			{
				Birthdate = new DateOnly(2025, 1, 1),
				Name = "Bruce"
			};
			Console.WriteLine(r.SeDecrire());
			r.Crier();

			Animal a = new Animal();
			a.Crier();
			Console.WriteLine(a);
			
			Oiseau o = new Oiseau()
			{
				Name = "Titi",
				Birthdate = new DateOnly(1942, 1, 1),
				Plumage = "Court et jaune"
			};

			o.Crier();
			Console.WriteLine(o);

		}
	}
}
