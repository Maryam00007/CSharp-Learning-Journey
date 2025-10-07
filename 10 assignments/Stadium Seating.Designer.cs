namespace _10_assignments
{
    partial class Stadium_Seating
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
            this.BtnExit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.BtnCalculate = new System.Windows.Forms.Button();
            this.Ingredients = new System.Windows.Forms.GroupBox();
            this.txtClassC = new System.Windows.Forms.TextBox();
            this.txt3 = new System.Windows.Forms.Label();
            this.txtClassB = new System.Windows.Forms.TextBox();
            this.txt = new System.Windows.Forms.Label();
            this.txtClassA = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbnClasssA = new System.Windows.Forms.Label();
            this.lbnClasssB = new System.Windows.Forms.Label();
            this.lbnClasssC = new System.Windows.Forms.Label();
            this.lbn = new System.Windows.Forms.Label();
            this.LbnTotal = new System.Windows.Forms.Label();
            this.Ingredients.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnExit
            // 
            this.BtnExit.BackColor = System.Drawing.Color.Transparent;
            this.BtnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnExit.Location = new System.Drawing.Point(750, 556);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(117, 54);
            this.BtnExit.TabIndex = 20;
            this.BtnExit.Text = "E&xit";
            this.BtnExit.UseVisualStyleBackColor = false;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Transparent;
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(559, 556);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(117, 54);
            this.btnReset.TabIndex = 19;
            this.btnReset.Text = "R&eset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // BtnCalculate
            // 
            this.BtnCalculate.BackColor = System.Drawing.Color.Transparent;
            this.BtnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCalculate.Location = new System.Drawing.Point(383, 556);
            this.BtnCalculate.Name = "BtnCalculate";
            this.BtnCalculate.Size = new System.Drawing.Size(133, 54);
            this.BtnCalculate.TabIndex = 18;
            this.BtnCalculate.Text = "&Calculate";
            this.BtnCalculate.UseVisualStyleBackColor = false;
            this.BtnCalculate.Click += new System.EventHandler(this.BtnCalculate_Click);
            // 
            // Ingredients
            // 
            this.Ingredients.BackColor = System.Drawing.Color.Transparent;
            this.Ingredients.Controls.Add(this.label1);
            this.Ingredients.Controls.Add(this.txtClassC);
            this.Ingredients.Controls.Add(this.txt3);
            this.Ingredients.Controls.Add(this.txtClassB);
            this.Ingredients.Controls.Add(this.txt);
            this.Ingredients.Controls.Add(this.txtClassA);
            this.Ingredients.Controls.Add(this.label2);
            this.Ingredients.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ingredients.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Ingredients.Location = new System.Drawing.Point(109, 12);
            this.Ingredients.Name = "Ingredients";
            this.Ingredients.Size = new System.Drawing.Size(448, 441);
            this.Ingredients.TabIndex = 17;
            this.Ingredients.TabStop = false;
            this.Ingredients.Text = "Tickets Sold";
            // 
            // txtClassC
            // 
            this.txtClassC.Location = new System.Drawing.Point(218, 295);
            this.txtClassC.Name = "txtClassC";
            this.txtClassC.Size = new System.Drawing.Size(177, 27);
            this.txtClassC.TabIndex = 7;
            this.txtClassC.TextChanged += new System.EventHandler(this.txtClassC_TextChanged);
            // 
            // txt3
            // 
            this.txt3.AutoSize = true;
            this.txt3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt3.Location = new System.Drawing.Point(109, 291);
            this.txt3.Name = "txt3";
            this.txt3.Size = new System.Drawing.Size(108, 29);
            this.txt3.TabIndex = 6;
            this.txt3.Text = "Class C: ";
            this.txt3.Click += new System.EventHandler(this.txtClassC_Click);
            // 
            // txtClassB
            // 
            this.txtClassB.Location = new System.Drawing.Point(218, 228);
            this.txtClassB.Name = "txtClassB";
            this.txtClassB.Size = new System.Drawing.Size(177, 27);
            this.txtClassB.TabIndex = 5;
            // 
            // txt
            // 
            this.txt.AutoSize = true;
            this.txt.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt.Location = new System.Drawing.Point(109, 224);
            this.txt.Name = "txt";
            this.txt.Size = new System.Drawing.Size(107, 29);
            this.txt.TabIndex = 4;
            this.txt.Text = "Class B: ";
            // 
            // txtClassA
            // 
            this.txtClassA.Location = new System.Drawing.Point(215, 164);
            this.txtClassA.Name = "txtClassA";
            this.txtClassA.Size = new System.Drawing.Size(177, 27);
            this.txtClassA.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(109, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 29);
            this.label2.TabIndex = 3;
            this.label2.Text = "Class A:";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(79, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(354, 108);
            this.label1.TabIndex = 8;
            this.label1.Text = "Enter the number of tickets sold for each class seat.";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.LbnTotal);
            this.groupBox1.Controls.Add(this.lbn);
            this.groupBox1.Controls.Add(this.lbnClasssC);
            this.groupBox1.Controls.Add(this.lbnClasssB);
            this.groupBox1.Controls.Add(this.lbnClasssA);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.groupBox1.Location = new System.Drawing.Point(591, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(390, 441);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Revenue Generated";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(39, 216);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 29);
            this.label4.TabIndex = 6;
            this.label4.Text = "Class C: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(39, 149);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 29);
            this.label5.TabIndex = 4;
            this.label5.Text = "Class B: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(39, 89);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 29);
            this.label6.TabIndex = 3;
            this.label6.Text = "Class A:";
            // 
            // lbnClasssA
            // 
            this.lbnClasssA.BackColor = System.Drawing.Color.White;
            this.lbnClasssA.Location = new System.Drawing.Point(145, 89);
            this.lbnClasssA.Name = "lbnClasssA";
            this.lbnClasssA.Size = new System.Drawing.Size(170, 38);
            this.lbnClasssA.TabIndex = 7;
            // 
            // lbnClasssB
            // 
            this.lbnClasssB.BackColor = System.Drawing.Color.White;
            this.lbnClasssB.Location = new System.Drawing.Point(145, 149);
            this.lbnClasssB.Name = "lbnClasssB";
            this.lbnClasssB.Size = new System.Drawing.Size(170, 38);
            this.lbnClasssB.TabIndex = 8;
            // 
            // lbnClasssC
            // 
            this.lbnClasssC.BackColor = System.Drawing.Color.White;
            this.lbnClasssC.Location = new System.Drawing.Point(145, 215);
            this.lbnClasssC.Name = "lbnClasssC";
            this.lbnClasssC.Size = new System.Drawing.Size(170, 38);
            this.lbnClasssC.TabIndex = 9;
            // 
            // lbn
            // 
            this.lbn.AutoSize = true;
            this.lbn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbn.Location = new System.Drawing.Point(69, 291);
            this.lbn.Name = "lbn";
            this.lbn.Size = new System.Drawing.Size(68, 29);
            this.lbn.TabIndex = 10;
            this.lbn.Text = "Total";
            // 
            // LbnTotal
            // 
            this.LbnTotal.BackColor = System.Drawing.Color.White;
            this.LbnTotal.Location = new System.Drawing.Point(143, 282);
            this.LbnTotal.Name = "LbnTotal";
            this.LbnTotal.Size = new System.Drawing.Size(170, 38);
            this.LbnTotal.TabIndex = 11;
            // 
            // Stadium_Seating
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1313, 714);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.BtnExit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.BtnCalculate);
            this.Controls.Add(this.Ingredients);
            this.Name = "Stadium_Seating";
            this.Load += new System.EventHandler(this.Stadium_Seating_Load);
            this.Ingredients.ResumeLayout(false);
            this.Ingredients.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtnExit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button BtnCalculate;
        private System.Windows.Forms.GroupBox Ingredients;
        private System.Windows.Forms.TextBox txtClassC;
        private System.Windows.Forms.Label txt3;
        private System.Windows.Forms.TextBox txtClassB;
        private System.Windows.Forms.Label txt;
        private System.Windows.Forms.TextBox txtClassA;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbnClasssB;
        private System.Windows.Forms.Label lbnClasssA;
        private System.Windows.Forms.Label lbnClasssC;
        private System.Windows.Forms.Label lbn;
        private System.Windows.Forms.Label LbnTotal;
    }
}