namespace Demo_Propriete_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Utilisateur user = new Utilisateur()
            {
                Firstname = "Samuel",
                Lastname = "Legrain",
                BirthDate = new DateOnly(1987, 9, 27)
            };

            Console.WriteLine($"Prénom : {user.Firstname}\nNom : {user.Lastname}\nDate Naissance : {user.BirthDate.ToString("dd/MM")}\nÂge : {user.YearsOld} an(s)");
        }
    }
}
