using Lab6Task2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2Sem1
{
    internal partial class MyMatrix
    {
        public static MyMatrix operator +(MyMatrix matrix1, MyMatrix matrix2)
        {
            if (matrix1.Height != matrix2.Height || matrix1.Width != matrix2.Width)
            {
                throw new MatrixDimensionException("Matrices must have the same dimensions for addition");
            }

            int rows = matrix1.Height;
            int cols = matrix1.Width;
            double[,] resultData = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    resultData[i, j] = matrix1._matrix[i, j] + matrix2._matrix[i, j];
                }
            }

            return new MyMatrix(resultData);
        }
        public static MyMatrix operator *(MyMatrix matrix1, MyMatrix matrix2)
        {
            if (matrix1.Width != matrix2.Height)
            {
                throw new MatrixDimensionException("The number of columns of the first matrix must equal the number of rows of the second matrix for multiplication");
            }

            int rows1 = matrix1.Height;
            int cols1 = matrix1.Width;
            int cols2 = matrix2.Width;

            double[,] resultData = new double[rows1, cols2];

            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < cols2; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < cols1; k++)
                    {
                        sum += matrix1._matrix[i, k] * matrix2._matrix[k, j];
                    }
                    resultData[i, j] = sum;
                }
            }

            return new MyMatrix(resultData);
        }
        protected double[,] GetTransponedArray()
        {
            int rows = Height;
            int cols = Width;

            double[,] transponed = new double[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    transponed[j, i] = _matrix[i, j];
                }
            }

            return transponed;
        }
        public MyMatrix GetTransponedCopy()
        {
            double[,] transponedArray = GetTransponedArray();

            return new MyMatrix(transponedArray);
        }
        public void TransposeMe()
        {
            _matrix = GetTransponedArray();
        }
        public double CalcDeterminant()
        {
            if (Height != Width)
            {
                throw new NonSquareMatrixException(Height, Width, $"Determinant can only be calculated for square matrices (got {Height}x{Width})");
            }

            if (_determinantCache.HasValue)
            {
                return _determinantCache.Value;
            }

            int n = Height;
            double[,] matrixCopy = (double[,])_matrix.Clone();
            double det = 1;
            double eps = 1e-9;

            for (int i = 0; i < n; i++)
            {
                int k = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (Math.Abs(matrixCopy[j, i]) > Math.Abs(matrixCopy[k, i]))
                    {
                        k = j;
                    }
                }

                if (Math.Abs(matrixCopy[k, i]) < eps)
                {
                    return 0;
                }

                if (k != i)
                {
                    for (int j = 0; j < n; j++)
                    {
                        double temp = matrixCopy[i, j];
                        matrixCopy[i, j] = matrixCopy[k, j];
                        matrixCopy[k, j] = temp;
                    }
                    det = -det;
                }

                for (int j = i + 1; j < n; j++)
                {
                    double factor = matrixCopy[j, i] / matrixCopy[i, i];
                    for (int m = i; m < n; m++)
                    {
                        matrixCopy[j, m] -= factor * matrixCopy[i, m];
                    }
                }
                det *= matrixCopy[i, i];
            }

            _determinantCache = det;
            return det;
        }
    }
}