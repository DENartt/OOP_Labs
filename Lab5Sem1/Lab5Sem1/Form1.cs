namespace Lab5Sem1
{
    public partial class Form1 : Form
    {
        private Circle circle;
        private Rhomb rhomb;
        private Square square;

        public Form1()
        {
            InitializeComponent();
        }
        private void buttonCircle_Click(object sender, EventArgs e)
        {
            if (circle != null && circle.IsActive)
            {
                circle.IsActive = false;
            }
            else
            {
                circle = new Circle(60, 100, 30);
                Task.Run(circle.MoveRight);
            }
        }
        private void buttonRhomb_Click(object sender, EventArgs e)
        {
            if (rhomb != null && rhomb.IsActive)
            {
                rhomb.IsActive = false;
            }
            else
            {
                rhomb = new Rhomb(60, 180, 60, 70);
                Task.Run(rhomb.MoveRight);
            }
        }
        private void buttonSquare_Click(object sender, EventArgs e)
        {
            if (square != null && square.IsActive)
            {
                square.IsActive = false;
            }
            else
            {
                square = new Square(60, 260, 60);
                Task.Run(square.MoveRight);
            }
        }
    }
}
