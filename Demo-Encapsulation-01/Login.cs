using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Encapsulation_01
{
    internal class Login
    {
        public string email;
        private string _password;

        public void SavePassword(string newPassword)
        {
            _password = newPassword;
        }

        public bool CheckPassword(string email, string password)
        {
            return this.email == email && _password == password;
        }
    }
}
