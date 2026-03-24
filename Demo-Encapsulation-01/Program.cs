namespace Demo_Encapsulation_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Login user1 = new Login()
            {
                email = "samuel.legrain@bstorm.be"
            };
            Console.WriteLine($"Utilisateur ({user1.email}) Veuillez changer votre mot de passe :");
            string newPassword = Console.ReadLine()!;
            user1.SavePassword(newPassword);

            Console.Clear();
            Console.WriteLine($"Mon login correspond à :\nEmail : {user1.email}");
            Console.ReadLine();
            Console.Clear();
            Console.WriteLine("Veuillez vous connecter :");
            Console.Write("Email : ");
            string userMail = Console.ReadLine()!;
            Console.Write("Mot de passe : ");
            string userPwd = Console.ReadLine()!;
            if(user1.CheckPassword(userMail, userPwd))
            {
                Console.WriteLine("Bienvenue utilisateur!");
            }
            else
            {
                Console.WriteLine("Erreur veuillez réessayer...");
            }



        }
    }
}
