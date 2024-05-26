using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace UserListe_Validieren
{
    internal class User
    {
        private string _name = string.Empty;
        private string _email = string.Empty;

        public User(string name, string email) 
        {
            _name = name;
            _email = email;
        }

        public bool IsValidEmail()
        {
            Regex x = new Regex(@".*\@.*\..*");

            if (x.IsMatch(_email)) 
                return true;
            else 
                return false;
        }

    }
}
