using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Calculator;

namespace SimpleCalculator
{
    public partial class CalcEngineer : SimpleCalculator.CalcUI
    {

        private ToolStripMenuItem PowerToolStripMenuItem;
        private ToolStripMenuItem InverseToolStripMenuItem;
        private ToolStripMenuItem SqRootToolStripMenuItem;
        private ToolStripMenuItem SquaredStripMenuItem;
        private ToolStripMenuItem CubRootToolStripMenuItem;
        private ToolStripMenuItem FactorialToolStripMenuItem;
        private ToolStripMenuItem QuadraticEqToolStripMenuItem;
        public CalcEngineer()
        {
            InitializeComponent();
            this.SimpleToolStripMenuItem.CheckState = CheckState.Unchecked;
            this.EngineerToolStripMenuItem.CheckState = CheckState.Checked;

            this.PowerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.InverseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SqRootToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SquaredStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CubRootToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FactorialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.QuadraticEqToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            this.OperationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PowerToolStripMenuItem,
            this.InverseToolStripMenuItem,
            this.SqRootToolStripMenuItem,
            this.SquaredStripMenuItem,
            this.CubRootToolStripMenuItem,
            this.FactorialToolStripMenuItem,
            this.QuadraticEqToolStripMenuItem});
            // 
            // PowerToolStripMenuItem
            // 
            this.PowerToolStripMenuItem.Name = "PowerToolStripMenuItem";
            this.PowerToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.PowerToolStripMenuItem.Text = "Возвести в степень";
            this.PowerToolStripMenuItem.Click += new System.EventHandler(this.KeyPower_Click);
            // 
            // InverseToolStripMenuItem
            // 
            this.InverseToolStripMenuItem.Name = "InverseToolStripMenuItem";
            this.InverseToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.InverseToolStripMenuItem.Text = "Обратное";
            this.InverseToolStripMenuItem.Click += new System.EventHandler(this.KeyInverse_Click);
            // 
            // SqRootToolStripMenuItem
            // 
            this.SqRootToolStripMenuItem.Name = "SqRootToolStripMenuItem";
            this.SqRootToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.SqRootToolStripMenuItem.Text = "Квадратный корень";
            this.SqRootToolStripMenuItem.Click += new System.EventHandler(this.KeySqRoot_Click);
            // 
            // SquaredStripMenuItem
            // 
            this.SquaredStripMenuItem.Name = "SquaredStripMenuItem";
            this.SquaredStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.SquaredStripMenuItem.Text = "Квадрат";
            this.SquaredStripMenuItem.Click += new System.EventHandler(this.KeySquare_Click);
            // 
            // CubRootToolStripMenuItem
            // 
            this.CubRootToolStripMenuItem.Name = "CubRootToolStripMenuItem";
            this.CubRootToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.CubRootToolStripMenuItem.Text = "Кубический корень";
            this.CubRootToolStripMenuItem.Click += new System.EventHandler(this.KeyCubRoot_Click);
            // 
            // FactorialToolStripMenuItem
            // 
            this.FactorialToolStripMenuItem.Name = "FactorialToolStripMenuItem";
            this.FactorialToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.FactorialToolStripMenuItem.Text = "Факториал";
            this.FactorialToolStripMenuItem.Click += new System.EventHandler(this.KeyFactorial_Click);
            // 
            // QuadraticEqToolStripMenuItem
            // 
            this.QuadraticEqToolStripMenuItem.Name = "QuadraticEqToolStripMenuItem";
            this.QuadraticEqToolStripMenuItem.Size = new System.Drawing.Size(164, 26);
            this.QuadraticEqToolStripMenuItem.Text = "Квадратное уравнение";
            this.QuadraticEqToolStripMenuItem.Click += new System.EventHandler(this.buttonQE_Click);

        }

         protected override void SimpleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CalcForms.calcSimple.Show();
            this.Hide();
        }

        protected override void EngineerToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CalcEngineer_FormClosing(object sender, FormClosingEventArgs e)
        {
            CalcForms.calcSimple.Close();
        }

        private void KeySquare_Click(object sender, EventArgs e)
        {
           OutputDisplay.Text = CalcEngine.CalcSquare();
           CalcEngine.CalcReset();
        }

        private void KeyInverse_Click(object sender, EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcInverse();
            CalcEngine.CalcReset();
        }

        private void KeySqRoot_Click(object sender, EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcSqRoot();
            CalcEngine.CalcReset();
        }

        private void KeyPower_Click(object sender, EventArgs e)
        {
            CalcEngine.CalcOperation(CalcEngine.Operator.ePower);
        }

        private void KeyCubRoot_Click(object sender, EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcCubRoot();
            CalcEngine.CalcReset();
        }

        private void KeyFactorial_Click(object sender, EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcFactorial();
            CalcEngine.CalcReset();
        }

        private void buttonQE_Click(object sender, EventArgs e)
        {
            QuadraticEquation qe = new QuadraticEquation();
            QuadraticDialog quadDialog = new QuadraticDialog(qe);
            if (quadDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            OutputDisplay.Text = qe.Solve();
        }
    }

    
}
