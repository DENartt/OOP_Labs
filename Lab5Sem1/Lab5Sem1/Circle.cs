using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5Sem1
{
    internal class Circle : Figure
    {
        private int _radius;
        public Circle(int centerX, int centerY, int radius) : base(centerX, centerY)
        {
            _radius = radius;
        }

        public override void DrawBlack()
        {
            Graphics graphics = Application.OpenForms[0].CreateGraphics();
            graphics.DrawEllipse(Pens.Black, centerX - _radius, centerY - _radius, 2 * _radius, 2 * _radius);
        }

        public override void HideDrawingBackGround()
        {
            Graphics graphics = Application.OpenForms[0].CreateGraphics();
            graphics.DrawEllipse(new Pen(Application.OpenForms[0].BackColor), centerX - _radius, centerY - _radius, 2 * _radius, 2 * _radius);
        }
    }
}