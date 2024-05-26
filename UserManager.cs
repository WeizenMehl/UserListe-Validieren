using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace UserListe_Validieren
{
    internal class UserManager
    {
        private List<User> _list;

        public UserManager(List<User> list)
        {
            _list = list;
        }

        public void AddUser(User user)
        {
            if (user.IsValidEmail())
            {
                _list.Add(user);
            }
            else
            {
                throw new InvalidEmailException();
            }
        }

        public void RemoveUser(string username)
        {
            foreach (User user in _list)
            {
                if (user._name == username)
                {
                    _list.Remove(user);
                    break;
                }
            }
        }

        public override string ToString()
        {
            string s = string.Empty;

            foreach (User user in _list)
            {
                s += user.ToString();
            }
            return s;
        }

    }
}
