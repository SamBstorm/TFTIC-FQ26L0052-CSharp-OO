namespace Demo_NotionClass_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Voiture maFerrari = new Voiture()
            {
                couleur = "Rouge",
                km = 0,
                nbRoues = 4
            };

            Console.WriteLine($"Voici ma ferrari, c'est une twingo {maFerrari.couleur}, neuve car elle a fait {maFerrari.km} km et a bien ses {maFerrari.nbRoues} roues.");

            Voiture laFraise = maFerrari;

            Console.WriteLine("Suite à un accident, ma ferrari perd une roue...");
            maFerrari.nbRoues--;
            Console.WriteLine($"Conclusion, je roule sur {maFerrari.nbRoues} roues...");
            Console.WriteLine($"Du coup, la fraise a {laFraise.nbRoues} roues...");
        }
    }
}
