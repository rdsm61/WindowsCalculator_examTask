
namespace SimpleCalculator
{
    partial class CalcEngineer
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.KeySquare = new System.Windows.Forms.Button();
            this.KeyInverse = new System.Windows.Forms.Button();
            this.KeySqRoot = new System.Windows.Forms.Button();
            this.KeyPower = new System.Windows.Forms.Button();
            this.toolTipPower = new System.Windows.Forms.ToolTip(this.components);
            this.KeyFactorial = new System.Windows.Forms.Button();
            this.KeyCubRoot = new System.Windows.Forms.Button();
            this.buttonQE = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // VersionInfo
            // 
            this.VersionInfo.Size = new System.Drawing.Size(358, 24);
            // 
            // KeyExit
            // 
            this.KeyExit.Location = new System.Drawing.Point(310, 217);
            // 
            // KeyDate
            // 
            this.KeyDate.Location = new System.Drawing.Point(310, 161);
            // 
            // OutputDisplay
            // 
            this.OutputDisplay.Size = new System.Drawing.Size(358, 30);
            // 
            // KeyClear
            // 
            this.KeyClear.Location = new System.Drawing.Point(310, 106);
            // 
            // KeyEqual
            // 
            this.KeyEqual.Location = new System.Drawing.Point(310, 272);
            this.KeyEqual.Size = new System.Drawing.Size(68, 101);
            // 
            // KeySquare
            // 
            this.KeySquare.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.KeySquare.ForeColor = System.Drawing.Color.Red;
            this.KeySquare.Location = new System.Drawing.Point(251, 272);
            this.KeySquare.Name = "KeySquare";
            this.KeySquare.Size = new System.Drawing.Size(48, 46);
            this.KeySquare.TabIndex = 23;
            this.KeySquare.Text = "x^2";
            this.toolTipPower.SetToolTip(this.KeySquare, "Квадрат числа");
            this.KeySquare.UseVisualStyleBackColor = false;
            this.KeySquare.Click += new System.EventHandler(this.KeySquare_Click);
            // 
            // KeyInverse
            // 
            this.KeyInverse.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.KeyInverse.ForeColor = System.Drawing.Color.Red;
            this.KeyInverse.Location = new System.Drawing.Point(251, 217);
            this.KeyInverse.Name = "KeyInverse";
            this.KeyInverse.Size = new System.Drawing.Size(48, 46);
            this.KeyInverse.TabIndex = 24;
            this.KeyInverse.Text = "1/x";
            this.toolTipPower.SetToolTip(this.KeyInverse, "Обратное значение");
            this.KeyInverse.UseVisualStyleBackColor = false;
            this.KeyInverse.Click += new System.EventHandler(this.KeyInverse_Click);
            // 
            // KeySqRoot
            // 
            this.KeySqRoot.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.KeySqRoot.ForeColor = System.Drawing.Color.Red;
            this.KeySqRoot.Location = new System.Drawing.Point(251, 162);
            this.KeySqRoot.Name = "KeySqRoot";
            this.KeySqRoot.Size = new System.Drawing.Size(48, 46);
            this.KeySqRoot.TabIndex = 25;
            this.KeySqRoot.Text = "√x";
            this.toolTipPower.SetToolTip(this.KeySqRoot, "Квадратный корень");
            this.KeySqRoot.UseVisualStyleBackColor = false;
            this.KeySqRoot.Click += new System.EventHandler(this.KeySqRoot_Click);
            // 
            // KeyPower
            // 
            this.KeyPower.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.KeyPower.ForeColor = System.Drawing.Color.Red;
            this.KeyPower.Location = new System.Drawing.Point(251, 106);
            this.KeyPower.Name = "KeyPower";
            this.KeyPower.Size = new System.Drawing.Size(48, 46);
            this.KeyPower.TabIndex = 26;
            this.KeyPower.Text = "x^y";
            this.toolTipPower.SetToolTip(this.KeyPower, "Возвести в степень");
            this.KeyPower.UseVisualStyleBackColor = false;
            this.KeyPower.Click += new System.EventHandler(this.KeyPower_Click);
            // 
            // KeyFactorial
            // 
            this.KeyFactorial.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.KeyFactorial.ForeColor = System.Drawing.Color.Red;
            this.KeyFactorial.Location = new System.Drawing.Point(193, 327);
            this.KeyFactorial.Name = "KeyFactorial";
            this.KeyFactorial.Size = new System.Drawing.Size(48, 46);
            this.KeyFactorial.TabIndex = 27;
            this.KeyFactorial.Text = "x!";
            this.KeyFactorial.UseVisualStyleBackColor = false;
            this.KeyFactorial.Click += new System.EventHandler(this.KeyFactorial_Click);
            // 
            // KeyCubRoot
            // 
            this.KeyCubRoot.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.KeyCubRoot.ForeColor = System.Drawing.Color.Red;
            this.KeyCubRoot.Location = new System.Drawing.Point(251, 327);
            this.KeyCubRoot.Name = "KeyCubRoot";
            this.KeyCubRoot.Size = new System.Drawing.Size(48, 46);
            this.KeyCubRoot.TabIndex = 28;
            this.KeyCubRoot.Text = "³√x";
            this.KeyCubRoot.UseVisualStyleBackColor = false;
            this.KeyCubRoot.Click += new System.EventHandler(this.KeyCubRoot_Click);
            // 
            // buttonQE
            // 
            this.buttonQE.Font = new System.Drawing.Font("Courier New", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonQE.ForeColor = System.Drawing.Color.Red;
            this.buttonQE.Location = new System.Drawing.Point(20, 327);
            this.buttonQE.Name = "buttonQE";
            this.buttonQE.Size = new System.Drawing.Size(163, 46);
            this.buttonQE.TabIndex = 29;
            this.buttonQE.Text = "Квадратное уравнение";
            this.buttonQE.UseVisualStyleBackColor = false;
            this.buttonQE.Click += new System.EventHandler(this.buttonQE_Click);
            // 
            // CalcEngineer
            // 
            this.ClientSize = new System.Drawing.Size(393, 380);
            this.Controls.Add(this.buttonQE);
            this.Controls.Add(this.KeyCubRoot);
            this.Controls.Add(this.KeyFactorial);
            this.Controls.Add(this.KeyPower);
            this.Controls.Add(this.KeySqRoot);
            this.Controls.Add(this.KeyInverse);
            this.Controls.Add(this.KeySquare);
            this.Name = "CalcEngineer";
            this.Text = "Engineer Calculator";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CalcEngineer_FormClosing);
            this.Controls.SetChildIndex(this.KeySquare, 0);
            this.Controls.SetChildIndex(this.KeyInverse, 0);
            this.Controls.SetChildIndex(this.KeySqRoot, 0);
            this.Controls.SetChildIndex(this.KeyPower, 0);
            this.Controls.SetChildIndex(this.KeyFactorial, 0);
            this.Controls.SetChildIndex(this.KeyCubRoot, 0);
            this.Controls.SetChildIndex(this.VersionInfo, 0);
            this.Controls.SetChildIndex(this.OutputDisplay, 0);
            this.Controls.SetChildIndex(this.KeyExit, 0);
            this.Controls.SetChildIndex(this.KeyClear, 0);
            this.Controls.SetChildIndex(this.KeyDate, 0);
            this.Controls.SetChildIndex(this.KeyEqual, 0);
            this.Controls.SetChildIndex(this.buttonQE, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button KeySquare;
        private System.Windows.Forms.Button KeyInverse;
        private System.Windows.Forms.Button KeySqRoot;
        private System.Windows.Forms.Button KeyPower;
        private System.Windows.Forms.ToolTip toolTipPower;
        private System.Windows.Forms.Button KeyFactorial;
        private System.Windows.Forms.Button KeyCubRoot;
        private System.Windows.Forms.Button buttonQE;
    }
}
