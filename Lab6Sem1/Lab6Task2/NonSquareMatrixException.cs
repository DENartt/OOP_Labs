using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Task2
{
    internal class NonSquareMatrixException : MatrixDimensionException
    {
        public int Height { get; }
        public int Width { get; }

        public NonSquareMatrixException(int height, int width, string message) : base(message)
        {
            Height = height;
            Width = width;
        }
    }
}
