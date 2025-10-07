namespace _10_assignments
{
    partial class Protein_Calculator
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtBodyWeightKg = new System.Windows.Forms.TextBox();
            this.lbn_originalPrice = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.BtnExit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.BtnCalculate = new System.Windows.Forms.Button();
            this.LbnRequiredPro = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtBodyWeightKg
            // 
            this.txtBodyWeightKg.Location = new System.Drawing.Point(482, 62);
            this.txtBodyWeightKg.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBodyWeightKg.Name = "txtBodyWeightKg";
            this.txtBodyWeightKg.Size = new System.Drawing.Size(262, 22);
            this.txtBodyWeightKg.TabIndex = 15;
            // 
            // lbn_originalPrice
            // 
            this.lbn_originalPrice.AutoSize = true;
            this.lbn_originalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbn_originalPrice.Location = new System.Drawing.Point(69, 55);
            this.lbn_originalPrice.Name = "lbn_originalPrice";
            this.lbn_originalPrice.Size = new System.Drawing.Size(407, 29);
            this.lbn_originalPrice.TabIndex = 21;
            this.lbn_originalPrice.Text = "Enter the bodu weight in killograms : ";
            this.lbn_originalPrice.Click += new System.EventHandler(this.lbn_originalPrice_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(81, 137);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(396, 29);
            this.label1.TabIndex = 23;
            this.label1.Text = "Required protien per day in grams : ";
            // 
            // BtnExit
            // 
            this.BtnExit.BackColor = System.Drawing.Color.Transparent;
            this.BtnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnExit.Location = new System.Drawing.Point(483, 256);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(117, 32);
            this.BtnExit.TabIndex = 45;
            this.BtnExit.Text = "Exit";
            this.BtnExit.UseVisualStyleBackColor = false;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Transparent;
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(323, 256);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(117, 32);
            this.btnReset.TabIndex = 44;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // BtnCalculate
            // 
            this.BtnCalculate.BackColor = System.Drawing.Color.Transparent;
            this.BtnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCalculate.Location = new System.Drawing.Point(164, 256);
            this.BtnCalculate.Name = "BtnCalculate";
            this.BtnCalculate.Size = new System.Drawing.Size(134, 32);
            this.BtnCalculate.TabIndex = 43;
            this.BtnCalculate.Text = "Calculate";
            this.BtnCalculate.UseVisualStyleBackColor = false;
            this.BtnCalculate.Click += new System.EventHandler(this.BtnCalculate_Click);
            // 
            // LbnRequiredPro
            // 
            this.LbnRequiredPro.BackColor = System.Drawing.Color.White;
            this.LbnRequiredPro.Location = new System.Drawing.Point(479, 137);
            this.LbnRequiredPro.Name = "LbnRequiredPro";
            this.LbnRequiredPro.Size = new System.Drawing.Size(208, 29);
            this.LbnRequiredPro.TabIndex = 46;
            // 
            // Protein_Calculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(747, 414);
            this.Controls.Add(this.LbnRequiredPro);
            this.Controls.Add(this.BtnExit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.BtnCalculate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtBodyWeightKg);
            this.Controls.Add(this.lbn_originalPrice);
            this.Name = "Protein_Calculator";
            this.Text = "Protein_Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtBodyWeightKg;
        private System.Windows.Forms.Label lbn_originalPrice;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnExit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button BtnCalculate;
        private System.Windows.Forms.Label LbnRequiredPro;
    }
}