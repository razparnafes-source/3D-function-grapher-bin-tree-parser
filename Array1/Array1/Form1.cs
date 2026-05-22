using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Array1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double alpha;
        bool mousedown = false;
        Point prevp;
        double zoom;
        double[,] zp;
        double d;
        double diff;
        const double e = Math.E;
        const double pi = Math.PI;
        double b;
        int s; double big; double small;
        private BinTreeNode<string> BinTreeBuilder(string s)
        {
            BinTreeNode<string> tr = null;
            int k;

            k = 0;
            for (int i = s.Length - 1; i >= 0; i--)
            {
                if (s[i] == ')')
                    k++;

                if (s[i] == '(')
                    k--;

                if (k == 0)//its inside the ()
                {
                    if (s[i] == '+' && tr == null)
                    {
                        tr = new BinTreeNode<string>("+");//sets node info
                        tr.SetLeft(BinTreeBuilder(s.Substring(0, i)));//divides the string
                        tr.SetRight(BinTreeBuilder(s.Substring(i + 1)));

                    }
                    if (s[i] == '-' && tr == null)
                    {
                        tr = new BinTreeNode<string>("-");
                        tr.SetLeft(BinTreeBuilder(s.Substring(0, i)));
                        tr.SetRight(BinTreeBuilder(s.Substring(i + 1)));

                    }
                }

            }
            k = 0;
            for (int i = s.Length - 1; i >= 0; i--)
            {
                if (s[i] == ')')
                    k++;
                if (s[i] == '(')
                    k--;
                if (k == 0)
                {
                    if (s[i] == '*' && tr == null)
                    {
                        tr = new BinTreeNode<string>("*");
                        tr.SetLeft(BinTreeBuilder(s.Substring(0, i)));
                        tr.SetRight(BinTreeBuilder(s.Substring(i + 1)));

                    }
                }
            }
            k = 0;
            for (int i = s.Length - 1; i >= 0; i--)
            {
                if (s[i] == ')')
                    k++;
                if (s[i] == '(')
                    k--;
                if (k == 0)
                {
                    if (s[i] == '/' && tr == null)
                    {
                        tr = new BinTreeNode<string>("/");
                        tr.SetLeft(BinTreeBuilder(s.Substring(0, i)));
                        tr.SetRight(BinTreeBuilder(s.Substring(i + 1)));

                    }
                }

            }
            k = 0;
            for (int i = s.Length - 1; i >= 0; i--)
            {
                if (s[i] == ')')
                    k++;
                if (s[i] == '(')
                    k--;
                if (k == 0)
                {
                    if (s[i] == '^' && tr == null)
                    {
                        tr = new BinTreeNode<string>("^");
                        tr.SetLeft(BinTreeBuilder(s.Substring(0, i)));
                        tr.SetRight(BinTreeBuilder(s.Substring(i + 1)));

                    }
                }

            }


            if (tr == null && s[0] == '(' && s[s.Length - 1] == ')')
            {
                s = s.Substring(1, s.Length - 2);
                tr = BinTreeBuilder(s);
            }

            k = 0;
            if (char.IsLetter(s[0]) && tr == null)
            {
                int i;
                for (i = 0; i < s.Length; i++)
                {
                    if (s[i] == '(')
                    {
                        tr = new BinTreeNode<string>(s.Substring(0, i));
                        tr.SetLeft(BinTreeBuilder(s.Substring(i)));
                        break;
                    }
                }
                if (tr == null)
                {
                    tr = new BinTreeNode<string>(s);
                }

            }


            if (tr == null && k == 0)
                tr = new BinTreeNode<string>(s);
            return tr;

        }
        static double calc(BinTreeNode<string> t, double x, double y)
        {
            t.SetInfo(t.GetInfo().ToLower());
            if (t.GetInfo() == "+")
                return calc(t.GetLeft(), x, y) + calc(t.GetRight(), x, y);
            else if (t.GetInfo() == "-")
                return calc(t.GetLeft(), x, y) - calc(t.GetRight(), x, y);
            else if (t.GetInfo() == "*")
                return calc(t.GetLeft(), x, y) * calc(t.GetRight(), x, y);
            else if (t.GetInfo() == "/")
                return calc(t.GetLeft(), x, y) / calc(t.GetRight(), x, y);
            else if (t.GetInfo() == "^")
                return Math.Pow(calc(t.GetLeft(), x, y), calc(t.GetRight(), x, y));
            else if (t.GetInfo() == "sin")
                return Math.Sin(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "cos")
                return Math.Cos(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "tan")
                return Math.Tan(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "sqrt")
                return Math.Sqrt(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "log")
                return Math.Log(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "abs")
                return Math.Abs(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "asin")
                return Math.Asin(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "acos")
                return Math.Acos(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "atan")
                return Math.Atan(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "sign")
                return Math.Sign(calc(t.GetLeft(), x, y));
            else if (t.GetInfo() == "e")
                return e;
            else if (t.GetInfo() == "pi")
                return pi;
            else if (t.GetInfo() == "x")
                return x;
            else if (t.GetInfo() == "y")
                return y;
            else
                return double.Parse(t.GetInfo());
        }
        private void Draw()
        {
            Bitmap bm = new Bitmap(panel1.Width, panel1.Height);
            panel1.Refresh();
            int trans = 255;
            Graphics g = Graphics.FromImage(bm);//panel1.CreateGraphics();//
            double[,] xp = new double[s, s];
            double[,] yp = new double[s, s];
            int h = int.Parse(textBox5.Text);
            int color = 0;
            PointF[] point = new PointF[4];
            SolidBrush brush = new SolidBrush(Color.FromArgb(trans,0, 0, color));
            
            for (int i = 0; i < s; i++)
            {
                for (int j = 0; j < s; j++)
                {
                    xp[i, j] = (((j - s / 2) + 0.5 * (i - s / 2) * Math.Cos(alpha)) * d * zoom) + panel1.Width / 2;
                    yp[i, j] = -((zp[i, j] + 0.5 * (i - s / 2) * Math.Sin(-alpha) * d) * zoom) + panel1.Height / 2;
                }
            }
            if (checkBox3.Checked == true)
            {
                trans = 200;
            }
            if (checkBox7.Checked == true)
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            }
            int red = 0, green = 0, blue = 0;
            for (int i = 1; i < s; i++)
            {
                for (int j = 1; j < s; j++)
                {       
                    if (checkBox2.Checked == true)
                    {
                        point[0] = new PointF { X = (float)xp[i, j], Y = (float)yp[i, j] };
                        point[1] = new PointF { X = (float)xp[i - 1, j], Y = (float)yp[i - 1, j] };
                        point[3] = new PointF { X = (float)xp[i, j - 1], Y = (float)yp[i, j - 1] };
                        point[2] = new PointF { X = (float)xp[i - 1, j - 1], Y = (float)yp[i - 1, j - 1] };
                        color = (int)((diff * (zp[i, j] + zp[i - 1, j] + zp[i, j - 1] + zp[i - 1, j - 1]) / 4) + b);
                        if (color>255)
                        {
                            color = 255;
                        }
                        if(color<0)
                        {
                            color = 0;
                        }
                        if(checkBox4.Checked==true)
                        {
                            red = color;
                        }
                        if (checkBox5.Checked == true)
                        {
                            green = color;
                        }
                        if (checkBox6.Checked == true)
                        {
                            blue = color;
                        }
                        brush = new SolidBrush(Color.FromArgb(trans,red, green, blue));
                        if ((Double.IsNaN(point[0].X) != true && Double.IsNaN(point[1].X) != true && Double.IsNaN(point[2].X) != true && Double.IsNaN(point[3].X) != true && Double.IsNaN(point[0].Y) != true && Double.IsNaN(point[1].Y) != true && Double.IsNaN(point[2].Y) != true && Double.IsNaN(point[3].Y) != true) && (Double.IsInfinity(point[0].X) != true && Double.IsInfinity(point[1].X) != true && Double.IsInfinity(point[2].X) != true && Double.IsInfinity(point[3].X) != true && Double.IsInfinity(point[0].Y) != true && Double.IsInfinity(point[1].Y) != true && Double.IsInfinity(point[2].Y) != true && Double.IsInfinity(point[3].Y) != true))
                        {
                            g.FillPolygon(brush, point);
                        }                    
                    }
                    if (checkBox1.Checked == true)
                    {
                        if ((Double.IsNaN(xp[i - 1, j]) != true && Double.IsNaN(yp[i - 1, j]) != true && Double.IsNaN(xp[i, j]) != true && Double.IsNaN(yp[i, j]) != true && Double.IsNaN(xp[i, j - 1]) != true && Double.IsNaN(yp[i, j - 1]) != true && Double.IsNaN(xp[i, j]) != true && Double.IsNaN(yp[i, j]) != true) && (Double.IsInfinity(xp[i - 1, j]) != true && Double.IsInfinity(yp[i - 1, j]) != true && Double.IsInfinity(xp[i, j]) != true && Double.IsInfinity(yp[i, j]) != true && Double.IsInfinity(xp[i, j - 1]) != true && Double.IsInfinity(yp[i, j - 1]) != true && Double.IsInfinity(xp[i, j]) != true && Double.IsInfinity(yp[i, j]) != true))
                        {
                            g.DrawLine(Pens.Black, (float)xp[i - 1, j], (float)yp[i - 1, j], (float)xp[i, j], (float)yp[i, j]);//make colors from top screen to bottom screen
                            g.DrawLine(Pens.Black, (float)xp[i, j - 1], (float)yp[i, j - 1], (float)xp[i, j], (float)yp[i, j]);
                        }
                        
                    }
                }
            }
            panel1.BackgroundImage = bm;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            alpha = double.Parse(textBox4.Text) /180 * Math.PI;
            zoom = double.Parse(textBox2.Text);
            big = -1000000000000000000;
            small = 10000000000000000000;
            diff = 0;
            b = 0;
            s = int.Parse(textBox1.Text);
            d = (double.Parse(textBox6.Text) - double.Parse(textBox5.Text)) / s;           
            zp = new double[s, s];
            BinTreeNode<string> bt = BinTreeBuilder(comboBox1.Text);
            panel1.MouseDown += Panel1_MouseDown;
            panel1.MouseEnter += Panel1_MouseEnter;
            panel1.MouseUp += Panel1_MouseUp;
            panel1.MouseWheel += Panel1_MouseWheel;
            panel1.MouseMove += Panel1_MouseMove;
            for (int x = 0; x < s; x++)
            {
                for (int y = 0; y < s; y++)
                {
                    double x1 = (x - s / 2) * d;
                    double y1 = (y - s / 2) * d;
                    if (comboBox1.Text == "sin(x)cos(y)")
                    {
                        zp[x, y] = Math.Sin(x1) * Math.Cos(y1);
                    }
                    else if (comboBox1.Text == "cos(x^2+y^2)")
                    {
                        zp[x, y] = Math.Cos(x1 * x1 + y1 * y1);
                    }
                    else if (comboBox1.Text == "cos(x*y)")
                    {
                        zp[x, y] = Math.Cos(x1 * y1);
                    }
                    else if (comboBox1.Text == "cos(abs(x) + abs(y))")
                    {
                        zp[x, y] = Math.Cos(Math.Abs(x1) + Math.Abs(y1));
                    }
                    else
                    {
                        zp[x, y] = calc(bt, x1, y1);
                    }
                    
                    if (zp[x, y] > big)
                    {
                        big = zp[x, y];
                    }
                    if (zp[x, y] < small)
                    {
                        small = zp[x, y];
                    }
                }
            }
            if (big != small)
            {
                diff = big - small;
                diff = 255 / diff;
                b = (255 * small) / (small - big);
            }
            if (big == small)
            {
                diff = 0;
                b = small;
            }
            Draw();
        }
        private void Panel1_MouseEnter(object sender, EventArgs e)
        {
            panel1.Focus();
        }
        private void Panel1_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
            {
                zoom++;
            }
            else if (e.Delta<0)
            {
                zoom--;
            }
            textBox2.Text = ("" + zoom);
            Draw();
        }
        private void Panel1_MouseMove(object sender, MouseEventArgs e)
        {           
            if (mousedown==true)
            {
                Point p = panel1.PointToClient(Cursor.Position);
                alpha = alpha + (p.Y - prevp.Y)/zoom;
                alpha = alpha + (p.X - prevp.X) / zoom;
                prevp = p;
                textBox4.Text = (""+alpha/ Math.PI *180);
                Draw();
            }
        }
        private void Panel1_MouseUp(object sender, MouseEventArgs e)
        {
            mousedown = false;
        }
        private void Panel1_MouseDown(object sender, MouseEventArgs e)
        {
            prevp = panel1.PointToClient(Cursor.Position);
            mousedown = true;
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (textBox5.Text!=null&& textBox5.Text.Length>1)
            textBox6.Text = textBox5.Text.Substring(1);
        }
        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            if (textBox6.Text != null)
                textBox5.Text = "-"+textBox6.Text;
        }
    }
}