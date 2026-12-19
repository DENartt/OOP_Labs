using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Task2
{
    internal class MatrixFormatException : MatrixException
    {
        public string InvalidValue { get; }

        public MatrixFormatException(string invalidValue, string message) : base(message)
        {
            InvalidValue = invalidValue;
        }
    }
}
