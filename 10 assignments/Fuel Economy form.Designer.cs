namespace _10_assignments
{
    partial class Fuel_Economy_form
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
            this.ExitButton = new System.Windows.Forms.Button();
            this.CalculateButton = new System.Windows.Forms.Button();
            this.MpgLabel = new System.Windows.Forms.Label();
            this.OutputLabel = new System.Windows.Forms.Label();
            this.txtMiles = new System.Windows.Forms.TextBox();
            this.txtGalons = new System.Windows.Forms.TextBox();
            this.LbnGallons = new System.Windows.Forms.Label();
            this.LbnMiles = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ExitButton
            // 
            this.ExitButton.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitButton.Location = new System.Drawing.Point(425, 334);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(157, 79);
            this.ExitButton.TabIndex = 18;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // CalculateButton
            // 
            this.CalculateButton.BackColor = System.Drawing.SystemColors.ControlLight;
            this.CalculateButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CalculateButton.Location = new System.Drawing.Point(252, 334);
            this.CalculateButton.Name = "CalculateButton";
            this.CalculateButton.Size = new System.Drawing.Size(157, 79);
            this.CalculateButton.TabIndex = 17;
            this.CalculateButton.Text = "Calculate MPG";
            this.CalculateButton.UseVisualStyleBackColor = false;
            this.CalculateButton.Click += new System.EventHandler(this.CalculateButton_Click);
            // 
            // MpgLabel
            // 
            this.MpgLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.MpgLabel.Location = new System.Drawing.Point(412, 225);
            this.MpgLabel.Name = "MpgLabel";
            this.MpgLabel.Size = new System.Drawing.Size(300, 46);
            this.MpgLabel.TabIndex = 16;
            // 
            // OutputLabel
            // 
            this.OutputLabel.AutoSize = true;
            this.OutputLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OutputLabel.Location = new System.Drawing.Point(178, 233);
            this.OutputLabel.Name = "OutputLabel";
            this.OutputLabel.Size = new System.Drawing.Size(231, 32);
            this.OutputLabel.TabIndex = 15;
            this.OutputLabel.Text = "Your Car\'s MPG: ";
            // 
            // txtMiles
            // 
            this.txtMiles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMiles.Location = new System.Drawing.Point(392, 43);
            this.txtMiles.Name = "txtMiles";
            this.txtMiles.Size = new System.Drawing.Size(377, 22);
            this.txtMiles.TabIndex = 14;
            // 
            // txtGalons
            // 
            this.txtGalons.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGalons.Location = new System.Drawing.Point(413, 114);
            this.txtGalons.Name = "txtGalons";
            this.txtGalons.Size = new System.Drawing.Size(349, 22);
            this.txtGalons.TabIndex = 13;
            // 
            // LbnGallons
            // 
            this.LbnGallons.AutoSize = true;
            this.LbnGallons.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbnGallons.Location = new System.Drawing.Point(32, 107);
            this.LbnGallons.Name = "LbnGallons";
            this.LbnGallons.Size = new System.Drawing.Size(389, 32);
            this.LbnGallons.TabIndex = 12;
            this.LbnGallons.Text = "Enter the galons of gas used: ";
            // 
            // LbnMiles
            // 
            this.LbnMiles.AutoSize = true;
            this.LbnMiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbnMiles.Location = new System.Drawing.Point(44, 37);
            this.LbnMiles.Name = "LbnMiles";
            this.LbnMiles.Size = new System.Drawing.Size(352, 32);
            this.LbnMiles.TabIndex = 11;
            this.LbnMiles.Text = "Enter the number of miles: ";
            // 
            // Fuel_Economy_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitButton);
            this.Controls.Add(this.CalculateButton);
            this.Controls.Add(this.MpgLabel);
            this.Controls.Add(this.OutputLabel);
            this.Controls.Add(this.txtMiles);
            this.Controls.Add(this.txtGalons);
            this.Controls.Add(this.LbnGallons);
            this.Controls.Add(this.LbnMiles);
            this.Name = "Fuel_Economy_form";
            this.Text = "Fuel_Economy_form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.Button CalculateButton;
        private System.Windows.Forms.Label MpgLabel;
        private System.Windows.Forms.Label OutputLabel;
        private System.Windows.Forms.TextBox txtMiles;
        private System.Windows.Forms.TextBox txtGalons;
        private System.Windows.Forms.Label LbnGallons;
        private System.Windows.Forms.Label LbnMiles;
    }
}