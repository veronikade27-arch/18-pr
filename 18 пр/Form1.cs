using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _18_пр
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void оПрограммеToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form2 newF = new Form2();
            newF.Show();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buthClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void очисToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void buthMath_Click(object sender, EventArgs e)
        {
            try
            {
                double v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26;
                double m = double.Parse(textBox1.Text);
                double n = double.Parse(textBox2.Text);

                v1 = Math.Pow(m, 2); //возведение в степень
                v2 = v1 * n;
                v3 = Math.Sqrt(v2); //квадратный корень
                v4 = Math.Pow(n, 2);
                v5 = v4 * m;
                v6 = Math.Pow(v5, 2);
                v7 = v3 + v6;
                v8 = Math.Sqrt(v1);
                v9 = m * n;
                v10 = Math.Sqrt(v9);
                v11 = 2 * v10;
                v12 = Math.Sqrt(v4);
                v13 = v8 + v11 + v12;
                v14 = v7 / v13;
                v15 = Math.Sqrt(n);
                v16 = 2 * v15;
                v17 = m - n;
                v18 = Math.Abs(v17); //модуль
                v19 = v8 - v12;
                v20 = v18 / v19;
                v21 = v14 - v16 + v20;
                v22 = Math.Pow(m, 6);
                v23 = Math.Pow(n, 6);
                v24 = v22 + v23;
                v25 = 1 / v24;
                v26 = v21 * v25;

                textBox3.Text = ToString();
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Проверте правильность данных!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
        }

        private void программаРасчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            buthMath_Click(sender, e);
        }
    }
}
