using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserListe_Validieren;

namespace UserListe_Validieren
{
    internal class InvalidEmailException : Exception
    {

        public InvalidEmailException()
            : base("Invalid Email")
        { 
        }
    }
}
