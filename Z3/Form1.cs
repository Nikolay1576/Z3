using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Z3
{
    public partial class y : Form
    {
        public y()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonResult_Click(object sender, EventArgs e)
        {
            double x, y;
            if(!double.TryParse(inputX.Text, out x))
            {
                MessageBox.Show($"Неверный формат: {inputX.Text}");
                return;
            }
            if (!double.TryParse(inputY.Text, out y))
            {
                MessageBox.Show($"Неверный формат: {inputY.Text}");
                return;
            }
            textResult.Text = ((5.0 * x - 3.0 * y) * 2.0).ToString();
        }
    }
}
