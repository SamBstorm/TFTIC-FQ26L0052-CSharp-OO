using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Propriete_02
{
    internal class Utilisateur
    {
		//Propriété classique
		//(présence d'une variable privé liée aux get et set d'une propriété)
		private string _firstname;

		public string Firstname
		{
			get { return _firstname; }
			set { _firstname = value; }
		}

		//Auto-propriété
		//(Seule rédaction d'une propriété, pas de variable, elle n'existera que pour le compilateur)
        public string Lastname { get; set; }

		private DateOnly _birthdate;

		public DateOnly BirthDate
		{
			get
			{
				return _birthdate;
			}
			set
			{
				_birthdate = value;
			}
		}

		//Propriété auto-calculé
		//(propriété n'ayant que un get permettant la transformation d'une variable en nouvelle donnée)
		public int YearsOld
		{
			get {
				TimeSpan difference = DateTime.Now - new DateTime(_birthdate, new TimeOnly());
				return new DateTime(difference.Ticks).Year-1;
			}
		}
    }
}
