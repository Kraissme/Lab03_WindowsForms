using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_Karpunkova
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            double x, y, result;

            if (!double.TryParse(txtX.Text, out x))
            {
                MessageBox.Show("В поле X введено неверное число!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtX.Focus();
                return;
            }

            if (!double.TryParse(txtY.Text, out y))
            {
                MessageBox.Show("В поле Y введено неверное число!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtY.Focus();
                return;
            }

            result = (3 * x + 12 * y) / 3;
            lblResult.Text = result.ToString("F2");
        }
    }
}
