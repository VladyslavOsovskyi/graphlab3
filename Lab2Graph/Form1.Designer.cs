namespace Lab2Graph
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TabControll = new TabControl();
            tabPage1 = new TabPage();
            textBox4 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            tabPage2 = new TabPage();
            button2 = new Button();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            label9 = new Label();
            label10 = new Label();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            label6 = new Label();
            pictureBoxAsym = new PictureBox();
            label5 = new Label();
            tabPage3 = new TabPage();
            listBoxPoints = new ListBox();
            btnAddPoint = new Button();
            textBoxY = new TextBox();
            textBoxX = new TextBox();
            btnClear = new Button();
            btnCheckConvex = new Button();
            pictureBoxConvexity = new PictureBox();
            tabPage4 = new TabPage();
            btnClearHull = new Button();
            btnBuildHull = new Button();
            btnGenerate = new Button();
            pictureBoxHull = new PictureBox();
            TabControll.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAsym).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxConvexity).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHull).BeginInit();
            SuspendLayout();
            // 
            // TabControll
            // 
            TabControll.Controls.Add(tabPage1);
            TabControll.Controls.Add(tabPage2);
            TabControll.Controls.Add(tabPage3);
            TabControll.Controls.Add(tabPage4);
            TabControll.Location = new Point(-2, -1);
            TabControll.Name = "TabControll";
            TabControll.SelectedIndex = 0;
            TabControll.Size = new Size(804, 453);
            TabControll.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(textBox4);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(textBox3);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(textBox2);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(pictureBox1);
            tabPage1.Controls.Add(textBox1);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(button1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(796, 420);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Csym";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(366, 73);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(92, 27);
            textBox4.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(318, 76);
            label4.Name = "label4";
            label4.Size = new Size(48, 20);
            label4.TabIndex = 8;
            label4.Text = "yc = ?";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(366, 36);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(92, 27);
            textBox3.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(318, 39);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 6;
            label3.Text = "xc = ?";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(86, 70);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(92, 27);
            textBox2.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 73);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 4;
            label2.Text = "y1 = ?";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 112);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(789, 303);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(86, 33);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(92, 27);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 36);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 1;
            label1.Text = "x1 = ?";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(670, 70);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Summary";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(textBox9);
            tabPage2.Controls.Add(textBox10);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(textBox7);
            tabPage2.Controls.Add(textBox8);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(textBox6);
            tabPage2.Controls.Add(textBox5);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(pictureBoxAsym);
            tabPage2.Controls.Add(label5);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(796, 420);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Asym";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // button2
            // 
            button2.Location = new Point(664, 61);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 13;
            button2.Text = "Summary";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(494, 87);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(101, 27);
            textBox9.TabIndex = 12;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(494, 34);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(101, 27);
            textBox10.TabIndex = 11;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(439, 90);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 10;
            label9.Text = "yb = ?";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(439, 37);
            label10.Name = "label10";
            label10.Size = new Size(50, 20);
            label10.TabIndex = 9;
            label10.Text = "xb = ?";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(292, 84);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(101, 27);
            textBox7.TabIndex = 8;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(292, 31);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(101, 27);
            textBox8.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(237, 87);
            label7.Name = "label7";
            label7.Size = new Size(49, 20);
            label7.TabIndex = 6;
            label7.Text = "ya = ?";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(237, 34);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 5;
            label8.Text = "xa = ?";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(101, 81);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(101, 27);
            textBox6.TabIndex = 4;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(101, 28);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(101, 27);
            textBox5.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(46, 84);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 2;
            label6.Text = "y1 = ?";
            label6.Click += label6_Click;
            // 
            // pictureBoxAsym
            // 
            pictureBoxAsym.Location = new Point(0, 152);
            pictureBoxAsym.Name = "pictureBoxAsym";
            pictureBoxAsym.Size = new Size(800, 272);
            pictureBoxAsym.TabIndex = 1;
            pictureBoxAsym.TabStop = false;
            pictureBoxAsym.Click += pictureBox2_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(46, 31);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 0;
            label5.Text = "x1 = ?";
            label5.Click += label5_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(listBoxPoints);
            tabPage3.Controls.Add(btnAddPoint);
            tabPage3.Controls.Add(textBoxY);
            tabPage3.Controls.Add(textBoxX);
            tabPage3.Controls.Add(btnClear);
            tabPage3.Controls.Add(btnCheckConvex);
            tabPage3.Controls.Add(pictureBoxConvexity);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(796, 420);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Convexity";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // listBoxPoints
            // 
            listBoxPoints.FormattingEnabled = true;
            listBoxPoints.Location = new Point(646, 22);
            listBoxPoints.Name = "listBoxPoints";
            listBoxPoints.Size = new Size(150, 104);
            listBoxPoints.TabIndex = 6;
            // 
            // btnAddPoint
            // 
            btnAddPoint.Location = new Point(521, 22);
            btnAddPoint.Name = "btnAddPoint";
            btnAddPoint.Size = new Size(94, 29);
            btnAddPoint.TabIndex = 5;
            btnAddPoint.Text = "Add";
            btnAddPoint.UseVisualStyleBackColor = true;
            btnAddPoint.Click += btnAddPoint_Click;
            // 
            // textBoxY
            // 
            textBoxY.Location = new Point(242, 36);
            textBoxY.Name = "textBoxY";
            textBoxY.Size = new Size(125, 27);
            textBoxY.TabIndex = 4;
            textBoxY.TextChanged += textBox12_TextChanged;
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(64, 36);
            textBoxX.Name = "textBoxX";
            textBoxX.Size = new Size(125, 27);
            textBoxX.TabIndex = 3;
            textBoxX.TextChanged += textBoxX_TextChanged;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(521, 97);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnCheckConvex
            // 
            btnCheckConvex.Location = new Point(521, 62);
            btnCheckConvex.Name = "btnCheckConvex";
            btnCheckConvex.Size = new Size(94, 29);
            btnCheckConvex.TabIndex = 1;
            btnCheckConvex.Text = "Check";
            btnCheckConvex.UseVisualStyleBackColor = true;
            btnCheckConvex.Click += btnCheckConvex_Click;
            // 
            // pictureBoxConvexity
            // 
            pictureBoxConvexity.Location = new Point(0, 133);
            pictureBoxConvexity.Name = "pictureBoxConvexity";
            pictureBoxConvexity.Size = new Size(796, 281);
            pictureBoxConvexity.TabIndex = 0;
            pictureBoxConvexity.TabStop = false;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(btnClearHull);
            tabPage4.Controls.Add(btnBuildHull);
            tabPage4.Controls.Add(btnGenerate);
            tabPage4.Controls.Add(pictureBoxHull);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(796, 420);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "LinShl";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // btnClearHull
            // 
            btnClearHull.Location = new Point(594, 107);
            btnClearHull.Name = "btnClearHull";
            btnClearHull.Size = new Size(94, 29);
            btnClearHull.TabIndex = 3;
            btnClearHull.Text = "Clear";
            btnClearHull.UseVisualStyleBackColor = true;
            btnClearHull.Click += btnClearHull_Click;
            // 
            // btnBuildHull
            // 
            btnBuildHull.Location = new Point(367, 107);
            btnBuildHull.Name = "btnBuildHull";
            btnBuildHull.Size = new Size(94, 29);
            btnBuildHull.TabIndex = 2;
            btnBuildHull.Text = "Build";
            btnBuildHull.UseVisualStyleBackColor = true;
            btnBuildHull.Click += btnBuildHull_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(133, 107);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(94, 29);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // pictureBoxHull
            // 
            pictureBoxHull.Location = new Point(0, 178);
            pictureBoxHull.Name = "pictureBoxHull";
            pictureBoxHull.Size = new Size(796, 246);
            pictureBoxHull.TabIndex = 0;
            pictureBoxHull.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TabControll);
            Name = "Form1";
            Text = "Form1";
            TabControll.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAsym).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxConvexity).EndInit();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxHull).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl TabControll;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage1;
        private Label label1;
        private Button button1;
        private TextBox textBox1;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox2;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label5;
        private Label label6;
        private PictureBox pictureBoxAsym;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox7;
        private TextBox textBox8;
        private Label label7;
        private Label label8;
        private Button button2;
        private TextBox textBox9;
        private TextBox textBox10;
        private Label label9;
        private Label label10;
        private PictureBox pictureBoxConvexity;
        private Button btnCheckConvex;
        private Button btnClear;
        private TextBox textBoxY;
        private TextBox textBoxX;
        private Button btnAddPoint;
        private ListBox listBoxPoints;
        private PictureBox pictureBoxHull;
        private Button btnClearHull;
        private Button btnBuildHull;
        private Button btnGenerate;
    }
}
