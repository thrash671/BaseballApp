using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace BaseballApp
{
    public partial class Form1 : Form
    {

        private bool isDragging = false;
        private Point clickOffset;
        private Control currentDraggingControl = null;

        private Dictionary<Label, Point> originalLabelPositionsPlayers = new Dictionary<Label, Point>();
        private Dictionary<Label, Point> originalLabelPositionsRunners = new Dictionary<Label, Point>();
        private Dictionary<PictureBox, Point> originalPictureBoxPositionsBaseball = new Dictionary<PictureBox, Point>();

        //Move Baseball

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                clickOffset = e.Location;
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                // Calculate the new location
                Point newLocation = picBall.Location;
                newLocation.X += e.X - clickOffset.X;
                newLocation.Y += e.Y - clickOffset.Y;

                // Optionally: Keep the PictureBox within bounds of the Form
                newLocation.X = Math.Max(0, Math.Min(newLocation.X, this.ClientSize.Width - picBall.Width));
                newLocation.Y = Math.Max(0, Math.Min(newLocation.Y, this.ClientSize.Height - picBall.Height));

                picBall.Location = newLocation;
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        //Move Runner 1

        private void Control_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && sender is Control ctrl)
            {
                isDragging = true;
                clickOffset = e.Location;
                currentDraggingControl = ctrl;
                ctrl.BringToFront(); // Optional: bring to front while dragging
            }
        }

        private void Control_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && currentDraggingControl != null)
            {
                Point newLocation = currentDraggingControl.Location;
                newLocation.X += e.X - clickOffset.X;
                newLocation.Y += e.Y - clickOffset.Y;

                // Optional: constrain within form bounds
                newLocation.X = Math.Max(0, Math.Min(newLocation.X, this.ClientSize.Width - currentDraggingControl.Width));
                newLocation.Y = Math.Max(0, Math.Min(newLocation.Y, this.ClientSize.Height - currentDraggingControl.Height));

                currentDraggingControl.Location = newLocation;
            }
        }

        private void Control_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
                currentDraggingControl = null;
            }
        }


        private void Drag(Label runner)
        {
            runner.MouseDown += Control_MouseDown;
            runner.MouseMove += Control_MouseMove;
            runner.MouseUp += Control_MouseUp;
        }

        private void RegisterLabelPlayers(Label lbl)
        {
            originalLabelPositionsPlayers[lbl] = lbl.Location;
        }
        private void RegisterLabelRunners(Label lbl)
        {
            originalLabelPositionsRunners[lbl] = lbl.Location;
        }
        private void RegisterPictureBoxBaseball(PictureBox pic)
        {
            originalPictureBoxPositionsBaseball[pic] = pic.Location;
        }



        public Form1()
        {
            InitializeComponent();

            List<Label> runners = new List<Label> { lblRunner1, lblRunner2, lblRunner3, lblRunner4, };
            List<Label> players = new List<Label> { lblAce, lblBrady, lblBrody, lblCooper, lblHayes, lblHudson, lblLangston, lblRhylin, lblRidge, lblWalker, lblWarren };
            List<PictureBox> balls = new List<PictureBox> { picBall };


            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint, true);
            this.UpdateStyles();

            foreach (Label runner in runners)
            {
                Drag(runner);
            }
            foreach (Label player in players)
            {
                Drag(player);
            }

            foreach (Label player in players)
            {
                RegisterLabelPlayers(player);
            }

            foreach (Label runner in runners)
            {
                RegisterLabelRunners(runner);
            }

            foreach (PictureBox ball in balls)
            {
                RegisterPictureBoxBaseball(ball);
            }
            
        }

        private void btnResetPlayers_Click(object sender, EventArgs e)
        {
            foreach (var pair in originalLabelPositionsPlayers)
            {
                pair.Key.Location = pair.Value;
            }
            foreach (var pair in originalPictureBoxPositionsBaseball)
            {
                pair.Key.Location = pair.Value;
            }
        }

        private void btnResetRunners_Click(object sender, EventArgs e)
        {
            foreach (var pair in originalLabelPositionsRunners)
            {
                pair.Key.Location = pair.Value;
            }
            foreach (var pair in originalPictureBoxPositionsBaseball)
            {
                pair.Key.Location = pair.Value;
            }
        }
    }
}
