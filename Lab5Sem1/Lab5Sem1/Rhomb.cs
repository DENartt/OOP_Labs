using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5Sem1
{
    internal class Rhomb : Figure
    {
        private int _horDiagLen;
        private int _vertDiagLen;

        public Rhomb(int centerX, int centerY, int horDiagLen, int vertDiagLen) : base(centerX, centerY)
        {
            _horDiagLen = horDiagLen;
            _vertDiagLen = vertDiagLen;
        }

        private Point[] GetCurrPoints()
        {
            return new Point[] {
                new Point(centerX, centerY - _vertDiagLen / 2),
                new Point(centerX + _horDiagLen / 2, centerY),
                new Point(centerX, centerY + _vertDiagLen / 2),
                new Point(centerX - _horDiagLen / 2, centerY)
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