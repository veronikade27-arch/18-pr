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
               
                    double v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21;
                    double m = double.Parse(textBox1.Text);
                    double n = double.Parse(textBox2.Text);

                    v1 = Math.Pow(m * n * n, 1.0 / 3.0);
                    v2 = Math.Pow(m * m * n, 1.0 / 3.0); 
                    v3 = Math.Pow(m * m, 1.0 / 3.0);     
                    v4 = Math.Pow(m * n, 1.0 / 3.0);     
                    v5 = Math.Pow(n * n, 1.0 / 3.0);    

                    v6 = v1 + v2;                        
                    v7 = v3 + 2 * v4 + v5;               
                    v8 = v6 / v7;                        

                    v9 = Math.Pow(n, 1.0 / 3.0);         
                    v10 = 2 * v9;                       

                    v11 = m - n;
                    v12 = Math.Abs(v11);                 

                    v13 = Math.Pow(n * n, 1.0 / 3.0);    
                    v14 = v3 - v13;                      
                    v15 = v12 / v14;                    

                    v16 = v8 - v10 + v15;                

                    v17 = Math.Pow(m, 1.0 / 6.0);        
                    v18 = Math.Pow(n, 1.0 / 6.0);        
                    v19 = v17 + v18;                     
                    v20 = 1.0 / v19;                    

                    v21 = v16 * v20;                     

                    textBox3.Text = v21.ToString();
                }
                catch (FormatException)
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
