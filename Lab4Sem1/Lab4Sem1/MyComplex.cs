using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4Sem1
{
    public class MyComplex : IMyNumber<MyComplex>
    {
        public double Re { get; private set; }
        public double Im { get; private set; }

        public MyComplex(double re, double im)
        {
            Re = re;
            Im = im;
        }

        public MyComplex(double re) : this(re, 0.0)
        {
        }
        public MyComplex Add(MyComplex that)
        {
            return new MyComplex(Re + that.Re, Im + that.Im);
        }

        public MyComplex Subtract(MyComplex that)
        {
            return new MyComplex(Re - that.Re, Im - that.Im);
        }

        public MyComplex Multiply(MyComplex that)
        {
            return new MyComplex(Re * that.Re - Im * that.Im, Re * that.Im + Im * that.Re);
        }

        public MyComplex Divide(MyComplex that)
        {
            double denom = that.Re * that.Re + that.Im * that.Im;

            if (denom == 0.0)
            {
                throw new DivideByZeroException("Division by a zero complex number");
            }

            return new MyComplex((Re * that.Re + Im * that.Im) / denom,
                                 (Im * that.Re - Re * that.Im) / denom);
        }

        public static MyComplex operator +(MyComplex c1, MyComplex c2)
        {
            return c1.Add(c2);
        }
        public static MyComplex operator -(MyComplex c1, MyComplex c2)
        {
            return c1.Subtract(c2);
        }
        public static MyComplex operator *(MyComplex c1, MyComplex c2)
        {
            return c1.Multiply(c2);
        }
        public static MyComplex operator /(MyComplex c1, MyComplex c2)
        {
            return c1.Divide(c2);
        }

        public override string ToString()
        {
            if (Im >= 0) return $"{Re}+{Im}i";
            else return $"{Re}{Im}i";
        }
    }
}