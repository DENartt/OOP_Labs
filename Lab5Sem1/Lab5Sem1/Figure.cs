using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5Sem1
{
    abstract class Figure
    {
        protected int centerX;
        protected int centerY;
        public bool IsActive { get; set; }

        public Figure(int centerX, int centerY)
        {
            this.centerX = centerX;
            this.centerY = centerY;
        }

        public abstract void DrawBlack();
        public abstract void HideDrawingBackGround();

        public void MoveRight()
        {
            IsActive = true;
            while (IsActive)
            {
                DrawBlack();
                Thread.Sleep(100);
                HideDrawingBackGround();

                centerX += 3;
                if (Application.OpenForms.Count > 0 && centerX > Application.OpenForms[0].ClientSize.Width)
                {
                    centerX = 60;
                }
            }
        }
    }
}