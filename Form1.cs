using Microsoft.VisualBasic.Devices;

namespace Target_Shooting_Lesson13
{

    public partial class Form1 : Form
    {
        Cannon cannon;
        Target target;
        Shell shell;
        Random rand;
        bool shooting = false;
        public Form1()
        {
            InitializeComponent();
            rand = new Random();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Graphics g;
            timer1.Enabled = false;
            using (g = this.CreateGraphics())
            {
                cannon = new Cannon(g, this.Width, this.Height);
            }
            timer2.Enabled = true;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!shooting && cannon != null)
            {
                cannon.setAngle(90 * (1 - (double)(e.Y) / (this.Height - 50)));
                Refresh();
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g;
            using (g = this.CreateGraphics())
            {
                if (cannon != null)
                    cannon.Draw(g);
                if (target != null)
                    target.Draw(g);
                if (shooting)
                    shell.Draw(g);
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            Graphics g;
            timer2.Enabled = false;
            using (g = this.CreateGraphics())
            {
                target = new Target(g, this.Width, this.Height, rand);
            }
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            if (!shooting)
            {
                double barrelX, barrelY, caliber, angle;
                Graphics g;
                shooting = true;
                cannon.getBarrel(out barrelX, out barrelY, out caliber, out angle);

                using (g = this.CreateGraphics())
                {
                    shell = new Shell(g, barrelX, barrelY, caliber, angle);
                    shell.Draw(g);
                }
                timer3.Enabled = true;
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            int x, y, r;
            Target.Result result;
            shell.Tick();
            Refresh();
            shell.getBounds(out x, out y, out r);
            result = target.shotStatus(x, y, r);

            if(result != Target.Result.uncertian)
            {
                timer3.Enabled = false;
                shooting = false;
            }

            if (result == Target.Result.hit)
            {
                timer2.Enabled = true;
                using (Graphics g = this.CreateGraphics())
                    target.Undraw(g, Color.Gold);
                MessageBox.Show("hit!!");
            }
            else if (result == Target.Result.miss)
            {
                using (Graphics g = this.CreateGraphics())
                    target.Undraw(g, Color.White);
                timer2.Enabled = true;
                MessageBox.Show("miss!!");
            }
        }
    }

}


public class Cannon
{
    int screenWidth, screenHeight;
    double angle;
    Point[] corners;
    const int barrelLength = 150, barrelWidth = 50;

    public Cannon(Graphics g, int width, int height)
    {
        screenWidth = width;
        screenHeight = height;
        angle = 0;
        corners = new Point[4];
        ComputeCorners();
        Draw(g);
    }

    public void Draw(Graphics g)
    {
        Brush b;
        using (b = new SolidBrush(Color.Black))
        {
            g.FillPolygon(b, corners);
        }
    }

    public void setAngle(double angle)
    {
        this.angle = angle;
        ComputeCorners();
    }

    public void ComputeCorners()
    {
        corners[0].X = 20;
        corners[0].Y = screenHeight - 20;

        // Convert angle to radians
        double radians = Math.PI * angle / 100;

        // Direction vector for the barrel's length
        double dxLength = barrelLength * Math.Cos(radians);
        double dyLength = barrelLength * Math.Sin(radians);

        // Direction vector for the barrel's width (perpendicular to length)
        double dxWidth = barrelWidth * Math.Cos(radians + Math.PI / 2);
        double dyWidth = barrelWidth * Math.Sin(radians + Math.PI / 2);

        // Compute the other three corners
        corners[1].X = corners[0].X + (int)dxLength;
        corners[1].Y = corners[0].Y - (int)dyLength;

        corners[3].X = corners[0].X + (int)dxWidth;
        corners[3].Y = corners[0].Y - (int)dyWidth;

        corners[2].X = corners[1].X + (int)dxWidth;
        corners[2].Y = corners[1].Y - (int)dyWidth;

        /*

        corners[0].X = 20;
        corners[0].Y = screenHeight - 20;

        corners[1].X = corners[0].X + (int)(barrelLength * Math.Cos(Math.PI * angle / 100));
        corners[1].Y = corners[0].Y - (int)(barrelLength * Math.Sin(Math.PI * angle / 100));

        corners[3].X = corners[0].X + (int)(barrelWidth * Math.Cos(Math.PI * (angle + 90) / 100));
        corners[3].Y = corners[0].Y - (int)(barrelWidth * Math.Sin(Math.PI * (angle + 90) / 100));

        corners[2].X = corners[1].X + corners[3].X - corners[0].X;
        corners[2].Y = corners[1].Y + corners[3].Y - corners[0].Y;
        */
    }

    public void getBarrel(out double barrelX, out double barrelY, out double caliber, out double angle)
    {
        caliber = barrelWidth - 2;
        angle = this.angle;
        barrelX = (corners[1].X + corners[2].X) / 2 + caliber / 2;
        barrelY = (corners[1].Y + corners[2].Y) / 2 - caliber / 2;

    }
}

public class Target
{
    int targetX, targetY, screenWidth, screenHeight;
    const int targetSize = 30;
    public enum Result { hit, miss, uncertian };
    public Target(Graphics g, int width, int height, Random rand)
    {
        targetX = width / 2 + rand.Next(width / 2 - targetSize);
        targetY = targetSize*3 + rand.Next(height -  targetSize*6);
        screenWidth = width;
        screenHeight = height;
        Draw(g);
    }

    public void Draw(Graphics g)
    {
        Pen p;
        using (p = new Pen(Color.Red, 2))
        {
            g.DrawEllipse(p, targetX - targetSize, targetY - targetSize, 2 * targetSize, 2 * targetSize);
        }
    }

    public void Undraw(Graphics g, Color c)
    {
        Pen p;
        using (p = new Pen(c, 2))
        {
            g.DrawEllipse(p, targetX - targetSize, targetY - targetSize, 2 * targetSize, 2 * targetSize);
        }
    }

    public Result shotStatus(int shellX, int shellY, int shellRaduis)
    {
        if (shellX >= screenWidth || shellY >= screenHeight)
            return Result.miss;
        if ((Math.Pow(targetX - shellX, 2) + Math.Pow(targetY - shellY, 2)) < Math.Pow(targetSize, 2))
            return Result.hit;
        return Result.uncertian;
    }

}

public class Shell
{
    int time;
    double shellX, shellY, shotX, shotY, radius, angle;
    const double velocity = 40, gravity = 0.35;

    public Shell(Graphics g, double barrelX, double barrelY, double caliber, double barrelAngle)
    {
        time = 0;
        shellX = barrelX;
        shellY = barrelY;
        radius = caliber/2;
        angle = barrelAngle;
        Draw(g);
    }
    public void Tick()
    {
        time++;
    }

    public void getBounds(out int shellX, out int shellY, out int radius)
    {
        shellX = (int)shotX;
        shellY = (int)shotY;
        radius = (int)this.radius;

    }

    public void Draw(Graphics g)
    {
        Brush b;
        shotX = shellX + velocity * time * Math.Cos(Math.PI * angle / 100);
        shotY = shellY - velocity * time * Math.Sin(Math.PI * angle / 100) + gravity * Math.Pow(time, 2);
        using (b = new SolidBrush(Color.Black))
        {
            g.FillEllipse(b, (int)(shotX - radius), (int)(shotY - radius), (int)(2 * radius), (int)(2 * radius));
        }
    }
}