using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3FormsSem1
{
    internal class UsernameException : Exception
    {
        public UsernameException(string message) : base(message) { }
    }
}
