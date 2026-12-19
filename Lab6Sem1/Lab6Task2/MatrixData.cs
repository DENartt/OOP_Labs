using Lab6Task2;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2Sem1
{
    internal partial class MyMatrix
    {
        double[,] _matrix;
        private double? _determinantCache = null;
        public MyMatrix(MyMatrix other)
        {
            if (other == null || other._matrix == null)
            {
                throw new ArgumentNullException("Source matrix cannot be null");
            }

            int rows = other.Height;
            int cols = other.Width;

            _matrix = new double[rows, cols];
            Array.Copy(other._matrix, _matrix, other._matrix.Length);
        }
        public MyMatrix(double[,] sourceArray)
        {
            if (sourceArray == null)
            {
                throw new ArgumentNullException("Source matrix cannot be null");
            }

            int rows = sourceArray.GetLength(0);
            int cols = sourceArray.GetLength(1);

            _matrix = new double[rows, cols];
            Array.Copy(sourceArray, _matrix, sourceArray.Length);
        }
        public MyMatrix(double[][] jaggedArray)
        {
            if (jaggedArray == null)
            {
                throw new ArgumentNullException("Jagged array cannot be null");
            }

            int rows = jaggedArray.Length;
            if (rows == 0)
            {
                _matrix = new double[0, 0];
                return;
            }

            int cols = jaggedArray[0]?.Length ?? 0;

            for (int i = 0; i < rows; i++)
            {
                if (jaggedArray[i] == null || jaggedArray[i].Length != cols)
                {
                    throw new MatrixDimensionException("Jagged array is not rectangular");
                }
            }

            _matrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    _matrix[i, j] = jaggedArray[i][j];
                }
            }
        }
        public MyMatrix(string[] stringRows)
        {
            if (stringRows == null)
            {
                throw new ArgumentNullException("String array cannot be null");
            }

            int rows = stringRows.Length;
            if (rows == 0)
            {
                _matrix = new double[0, 0];
                return;
            }

            double[] firstRowParsed = ParseRow(stringRows[0]);
            int cols = firstRowParsed.Length;

            _matrix = new double[rows, cols];

            for (int j = 0; j < cols; j++)
            {
                _matrix[0, j] = firstRowParsed[j];
            }

            for (int i = 1; i < rows; i++)
            {
                double[] currentRowParsed = ParseRow(stringRows[i]);
                if (currentRowParsed.Length != cols)
                {
                    throw new MatrixDimensionException("All rows must contain the same number of elements");
                }

                for (int j = 0; j < cols; j++)
                {
                    _matrix[i, j] = currentRowParsed[j];
                }
            }
        }
        public MyMatrix(string dataString) : this(SplitLines(dataString))
        {
        }

        private static string[] SplitLines(string dataString)
        {
            if (dataString == null)
            {
                throw new ArgumentNullException(nameof(dataString), "Data string cannot be null");
            }

            return dataString.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        }
        private double[] ParseRow(string row)
        {
            if (string.IsNullOrWhiteSpace(row))
            {
                return [];
            }

            string[] parts = row.Split(' ', '\t');
            double[] result = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i], CultureInfo.InvariantCulture, out result[i]))
                {
                    throw new MatrixFormatException(parts[i], $"Invalid number format: {parts[i]}");
                }
            }

            return result;
        }
        public int Height
        {
            get
            {
                return _matrix.GetLength(0);
            }
        }
        public int Width
        {
            get
            {
                return _matrix.GetLength(1);
            }
        }
        public int getHeight()
        {
            return Height;
        }

        public int getWidth()
        {
            return Width;
        }
        public double this[int row, int col]
        {
            get
            {
                ValidateIndices(row, col);
                return _matrix[row, col];
            }
            set
            {
                ValidateIndices(row, col);
                if (_matrix[row, col] != value)
                {
                    _matrix[row, col] = value;
                    _determinantCache = null;
                }
            }
        }
        private void ValidateIndices(int row, int col)
        {
            if (row < 0 || row >= Height || col < 0 || col >= Width)
            {
                throw new ArgumentOutOfRangeException("Indices are out of matrix bounds");
            }
        }
        public double getElement(int row, int col)
        {
            ValidateIndices(row, col);
            return _matrix[row, col];
        }

        public void setElement(int row, int col, double value)
        {
            ValidateIndices(row, col);
            if (_matrix[row, col] != value)
            {
                _matrix[row, col] = value;
                _determinantCache = null;
            }
        }
        public override string ToString()
        {
            int rows = Height;
            int cols = Width;
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(_matrix[i, j]);
                    if (j < cols - 1)
                    {
                        sb.Append('\t');
                    }
                }
                if (i < rows - 1)
                {
                    sb.AppendLine();
                }
            }

            return sb.ToString();
        }
    }
}