using E = Exo_Enumeration_JeuDeCarte.Enums;
using S = Exo_Enumeration_JeuDeCarte.Structs;

namespace Demo_Namespace_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            S.Carte carte = new S.Carte()
            {
                couleur = E.Couleurs.Coeur,
                valeur = E.Valeurs.As
            };
        }
    }
}
