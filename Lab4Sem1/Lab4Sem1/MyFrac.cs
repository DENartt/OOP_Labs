using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab4Sem1
{
    internal class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
    {
        public BigInteger Nom { get; private set; }
        public BigInteger Denom { get; private set; }
        public MyFrac(BigInteger nom, BigInteger denom)
        {
            if (denom == 0)
            {
                throw new DivideByZeroException("Fraction denominator cannot be zero");
            }

            if (denom < 0)
            {
                nom = -nom;
                denom = -denom;
            }

            BigInteger gcd = BigInteger.GreatestCommonDivisor(BigInteger.Abs(nom), denom);
            Nom = nom / gcd;
            Denom = denom / gcd;
        }
        public MyFrac(int nom, int denom) : this((BigInteger)nom, (BigInteger)denom)
        {
        }
        public MyFrac(BigInteger nom) : this(nom, BigInteger.One)
        {
        }
        public double DoubleValue()
        {
            return (double)Nom / (double)Denom;
        }
        public MyFrac Add(MyFrac that)
        {
            return new MyFrac(Nom * that.Denom + that.Nom * Denom, Denom * that.Denom);
        }
        public MyFrac Subtract(MyFrac that)
        {
            return new MyFrac(Nom * that.Denom - that.Nom * Denom, Denom * that.Denom);
        }
        public MyFrac Multiply(MyFrac that)
        {
            return new MyFrac(Nom * that.Nom,Denom * that.Denom);
        }
        public MyFrac Divide(MyFrac that)
        {
            return new MyFrac(Nom * that.Denom, Denom * that.Nom);
        }
        public static MyFrac operator +(MyFrac f1, MyFrac f2)
        {
            return f1.Add(f2);
        }
        public static MyFrac operator -(MyFrac f1, MyFrac f2)
        {
            return f1.Subtract(f2);
        }
        public static MyFrac operator *(MyFrac f1, MyFrac f2)
        {
            return f1.Multiply(f2);
        }
        public static MyFrac operator /(MyFrac f1, MyFrac f2)
        {
            return f1.Divide(f2);
        }
        public int CompareTo(MyFrac that)
        {
            if (that == null) return 1;
       
            BigInteger left = Nom * that.Denom;
            BigInteger right = that.Nom * Denom;
            return left.CompareTo(right);
        }
        public override string ToString()
        {
            if (Denom == 1) return Nom.ToString();
            return $"{Nom}/{Denom}";
        }
    }
}
