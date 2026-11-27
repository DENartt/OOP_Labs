using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3FormsSem1
{
    internal class PasswordException : Exception
    {
        public PasswordException(string message) : base(message) { }
    }
}
