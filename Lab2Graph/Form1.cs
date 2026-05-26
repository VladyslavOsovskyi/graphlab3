namespace Lab2Graph
{
    public partial class Form1 : Form
    {
        List<PointF> polyPoints = new List<PointF>();
        List<PointF> randomPoints = new List<PointF>();
        public Form1()
        {
            InitializeComponent();
            List<PointF> polyPoints = new List<PointF>();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                float x1 = Convert.ToSingle(textBox1.Text);
                float y1 = Convert.ToSingle(textBox2.Text);
                float xc = Convert.ToSingle(textBox3.Text);
                float yc = Convert.ToSingle(textBox4.Text);

                float x2 = 2 * xc - x1;
                float y2 = 2 * yc - y1;


                MessageBox.Show($"Симетрична точка: x2 = {x2}, y2 = {y2}", "Результат");

                int w = pictureBox1.Width;
                int h = pictureBox1.Height;
                Bitmap bmp = new Bitmap(w, h);
                Graphics g = Graphics.FromImage(bmp);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                float cx = w / 2f;
                float cy = h / 2f;
                float scale = 10f;

                PointF ToScreen(float mathX, float mathY)
                {
                    return new PointF(cx + mathX * scale, cy - mathY * scale);
                }

                g.DrawLine(Pens.LightGray, 0, cy, w, cy);
                g.DrawLine(Pens.LightGray, cx, 0, cx, h);

                PointF p1 = ToScreen(x1, y1);
                PointF pc = ToScreen(xc, yc);
                PointF p2 = ToScreen(x2, y2);

                Pen dashedPen = new Pen(Color.Gray, 1) { DashPattern = new float[] { 5, 5 } };
                g.DrawLine(dashedPen, p1, p2);

                float r = 4;

                g.FillEllipse(Brushes.Red, p1.X - r, p1.Y - r, r * 2, r * 2);
                g.DrawString("A", new Font("Arial", 10), Brushes.Red, p1.X + 5, p1.Y - 15);

                g.FillEllipse(Brushes.Black, pc.X - r, pc.Y - r, r * 2, r * 2);
                g.DrawString("O", new Font("Arial", 10), Brushes.Black, pc.X + 5, pc.Y - 15);

                g.FillEllipse(Brushes.Blue, p2.X - r, p2.Y - r, r * 2, r * 2);
                g.DrawString("B", new Font("Arial", 10), Brushes.Blue, p2.X + 5, p2.Y - 15);

                pictureBox1.Image = bmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка вводу! Перевірте, чи ввели ви числа (користуйтеся комою для дробів).\n" + ex.Message);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {

                float x1 = Convert.ToSingle(textBox5.Text);
                float y1 = Convert.ToSingle(textBox6.Text);

                float xa = Convert.ToSingle(textBox7.Text);
                float ya = Convert.ToSingle(textBox8.Text);
                float xb = Convert.ToSingle(textBox9.Text);
                float yb = Convert.ToSingle(textBox10.Text);

                float A = yb - ya;
                float B = xa - xb;
                float C = xb * ya - xa * yb;

                float denominator = A * A + B * B;
                if (denominator == 0)
                {
                    MessageBox.Show("Точки осі симетрії не можуть співпадати!", "Помилка");
                    return;
                }

                float factor = -2 * (A * x1 + B * y1 + C) / denominator;
                float x2 = x1 + A * factor;
                float y2 = y1 + B * factor;

                MessageBox.Show($"Симетрична точка B має координати:\nx2 = {Math.Round(x2, 2)}, y2 = {Math.Round(y2, 2)}", "Результат");

                int w = pictureBoxAsym.Width;
                int h = pictureBoxAsym.Height;
                Bitmap bmp = new Bitmap(w, h);
                Graphics g = Graphics.FromImage(bmp);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                float cx = w / 2f;
                float cy = h / 2f;
                float scale = 10f;

                PointF ToScreen(float mathX, float mathY)
                {
                    return new PointF(cx + mathX * scale, cy - mathY * scale);
                }

                g.DrawLine(Pens.LightGray, 0, cy, w, cy);
                g.DrawLine(Pens.LightGray, cx, 0, cx, h);

                PointF p1 = ToScreen(x1, y1);
                PointF p2 = ToScreen(x2, y2);
                PointF pA = ToScreen(xa, ya);
                PointF pB = ToScreen(xb, yb);

                float extX1 = -1000;
                float extY1 = (B != 0) ? (-C - A * extX1) / B : ya;
                float extX2 = 1000;
                float extY2 = (B != 0) ? (-C - A * extX2) / B : ya;

                if (B == 0) { extX1 = extX2 = -C / A; extY1 = -1000; extY2 = 1000; }

                g.DrawLine(new Pen(Color.DarkGreen, 2), ToScreen(extX1, extY1), ToScreen(extX2, extY2));

                Pen dashedPen = new Pen(Color.Gray, 1) { DashPattern = new float[] { 5, 5 } };
                g.DrawLine(dashedPen, p1, p2);

                float r = 4;

                g.FillEllipse(Brushes.Red, p1.X - r, p1.Y - r, r * 2, r * 2);
                g.DrawString("A", new Font("Arial", 10), Brushes.Red, p1.X + 5, p1.Y - 15);

                g.FillEllipse(Brushes.Blue, p2.X - r, p2.Y - r, r * 2, r * 2);
                g.DrawString("B", new Font("Arial", 10), Brushes.Blue, p2.X + 5, p2.Y - 15);

                pictureBoxAsym.Image = bmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка вводу! " + ex.Message);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
        private void DrawPolygon()
        {
            Bitmap bmp = new Bitmap(pictureBoxConvexity.Width, pictureBoxConvexity.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (polyPoints.Count > 0)
            {
                foreach (var p in polyPoints)
                {
                    g.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
                }
                if (polyPoints.Count > 1)
                {
                    g.DrawPolygon(Pens.Blue, polyPoints.ToArray());
                }
            }
            pictureBoxConvexity.Image = bmp;
        }

        private void pictureBoxConvexity_MouseClick(object sender, MouseEventArgs e)
        {

            polyPoints.Add(new PointF(e.X, e.Y));

            DrawPolygon();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            polyPoints.Clear();
            listBoxPoints.Items.Clear();
            DrawPolygon();
        }


        private void btnCheckConvex_Click(object sender, EventArgs e)
        {
            int n = polyPoints.Count;
            if (n < 3)
            {
                MessageBox.Show("Потрібно мінімум 3 точки!", "Увага");
                return;
            }

            bool isConvex = true;
            int commonSign = 0;

            for (int i = 0; i < n; i++)
            {
                PointF p0 = polyPoints[i];
                PointF p1 = polyPoints[(i + 1) % n];

                PointF p2 = polyPoints[(i + 2) % n];

                float D = (p1.X - p0.X) * (p2.Y - p1.Y) - (p1.Y - p0.Y) * (p2.X - p1.X);

                int currentSign = 0;
                if (D > 0) currentSign = 1;

                else if (D < 0) currentSign = -1;

                if (currentSign != 0)
                {
                    if (commonSign == 0)
                    {
                        commonSign = currentSign;

                    }
                    else if (commonSign != currentSign)
                    {

                        isConvex = false;
                        break;
                    }
                }
            }
            if (isConvex)
            {
                string direction = commonSign > 0 ? "за годинниковою стрілкою" : "проти годинникової стрілки";
                MessageBox.Show($"Фігура ОПУКЛА!\nНапрямок обходу: {direction}.", "Результат");
            }
            else
            {
                MessageBox.Show("Фігура УВІГНУТА (не опукла).", "Результат");
            }
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddPoint_Click(object sender, EventArgs e)
        {

            try
            {
                // Читаємо координати
                float x = Convert.ToSingle(textBoxX.Text);
                float y = Convert.ToSingle(textBoxY.Text);

                // Додаємо в математичний список
                polyPoints.Add(new PointF(x, y));

                // Додаємо візуально в ListBox (щоб користувач бачив)
                listBoxPoints.Items.Add($"Точка {polyPoints.Count}: X={x}, Y={y}");

                // Малюємо фігуру
                DrawPolygon();

                // Очищаємо поля, щоб було зручно вводити наступну
                textBoxX.Clear();
                textBoxY.Clear();
                textBoxX.Focus(); // Ставимо курсор назад у поле X
            }
            catch (Exception)
            {
                MessageBox.Show("Будь ласка, введіть коректні числа!", "Помилка");
            }
        }

        private void textBoxX_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            randomPoints.Clear();
            Random rnd = new Random();

            int w = pictureBoxHull.Width;
            int h = pictureBoxHull.Height;

            for (int i = 0; i < 20; i++)
            {
                float x = rnd.Next(30, w - 30);
                float y = rnd.Next(30, h - 30);
                randomPoints.Add(new PointF(x, y));
            }

            DrawHull(new List<PointF>());
        }
        private void DrawHull(List<PointF> hull)
        {
            Bitmap bmp = new Bitmap(pictureBoxHull.Width, pictureBoxHull.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            foreach (var p in randomPoints)
            {
                g.FillEllipse(Brushes.Black, p.X - 3, p.Y - 3, 6, 6);
            }

            if (hull.Count > 1)
            {
                g.DrawPolygon(new Pen(Color.Red, 2), hull.ToArray());
            }

            pictureBoxHull.Image = bmp;
        }

        private void btnBuildHull_Click(object sender, EventArgs e)
        {
            if (randomPoints.Count < 3)
            {
                MessageBox.Show("Спочатку згенеруйте точки!", "Увага");
                return;
            }

            List<PointF> hull = new List<PointF>();

            int l = 0;
            for (int i = 1; i < randomPoints.Count; i++)
            {
                if (randomPoints[i].X < randomPoints[l].X)
                {
                    l = i;
                }
            }

            int p = l, q;
            do
            {

                hull.Add(randomPoints[p]);

                q = (p + 1) % randomPoints.Count;

                for (int i = 0; i < randomPoints.Count; i++)
                {

                    float val = (randomPoints[q].Y - randomPoints[p].Y) * (randomPoints[i].X - randomPoints[q].X) -
                                (randomPoints[q].X - randomPoints[p].X) * (randomPoints[i].Y - randomPoints[q].Y);

                    if (val < 0)
                    {
                        q = i;
                    }
                }

                p = q;

            } while (p != l);

            DrawHull(hull);
        }

        private void btnClearHull_Click(object sender, EventArgs e)
        {
            randomPoints.Clear();
            DrawHull(new List<PointF>());
        }
    }
}
