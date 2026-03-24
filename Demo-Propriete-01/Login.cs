using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Propriete_01
{
    internal class Login
    {
        //propfull
        private string _email;

        public string Email
        {
            get { return _email; }
            set {
                if (string.IsNullOrWhiteSpace(value)) return;
                if (!value.Contains('@')) return;
                value = value.Trim();
                value = value.ToLower();
                _email = value;
            }
        }

        private string _password;

        public string Password
        {
            //propriété auto-calculée : propriété transformant totalement une valeur
            get
            {
                return "*******";
            }

            set
            {
                _password = value;
            }
        }
    }
}
