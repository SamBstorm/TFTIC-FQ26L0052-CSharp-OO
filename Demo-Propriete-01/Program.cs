namespace Demo_Propriete_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Login user1 = new Login
            {
                Email = "       samuel.legrain@bstorm.BE ",
                Password = "Test1234="
            };

            Console.WriteLine($"Utilisateur\nEmail : {user1.Email}\nMot de passe : {user1.Password}");
        }
    }
}
