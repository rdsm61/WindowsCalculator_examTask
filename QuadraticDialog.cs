using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Calculator;

namespace SimpleCalculator
{
    public partial class QuadraticDialog : Form
    {
        public QuadraticEquation qe = new QuadraticEquation();

        public double a
        {
            get { return Convert.ToDouble(textBoxA.Text); }
            set { textBoxA.Text = value.ToString(); }
        }
        public double b
        {
            get { return Convert.ToDouble(textBoxB.Text); }
            set { textBoxB.Text = value.ToString(); }
        }
        public double c
        {
            get { return Convert.ToDouble(textBoxC.Text); }
            set { textBoxC.Text = value.ToString(); }
        }

        public QuadraticDialog(QuadraticEquation qe)
        {
            InitializeComponent();
            this.qe = qe;
            this.a = qe.a;
            this.b = qe.b;
            this.c = qe.c;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            qe.a = this.a;
            qe.b = this.b;
            qe.c = this.c;
        }
    }
}
