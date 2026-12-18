using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5Sem1
{
    internal class Square : Figure
    {
        private int _sideLength;

        public Square(int centerX, int centerY, int sideLength) : base(centerX, centerY)
        {
            _sideLength = sideLength;
        }

        private Point[] GetCurrPoints()
        {
            int halfSide = _sideLength / 2;
            return new Point[] {
                new Point(centerX - halfSide, centerY - halfSide),
                new Point(centerX - halfSide, centerY + halfSide),
                new Point(centerX + halfSide, centerY + halfSide),
                new Point(centerX + halfSide, centerY - halfSide)
            };
        }

        public override void DrawBlack()
        {
            Graphics graphics = Application.OpenForms[0].CreateGraphics();
            graphics.DrawPolygon(Pens.Black, GetCurrPoints());
        }
        public override void HideDrawingBackGround()
        {
            Graphics graphics = Application.OpenForms[0].CreateGraphics();
            graphics.DrawPolygon(new Pen(Application.OpenForms[0].BackColor), GetCurrPoints());
        }
    }
}
