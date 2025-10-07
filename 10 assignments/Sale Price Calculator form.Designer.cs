namespace _10_assignments
{
    partial class Sale_Price_Calculator_form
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
            this.Output_Lbn = new System.Windows.Forms.Label();
            this.Btn_Exit = new System.Windows.Forms.Button();
            this.Btn_Calculate = new System.Windows.Forms.Button();
            this.salesPrice_Lbn = new System.Windows.Forms.Label();
            this.txtDiscountPercentage = new System.Windows.Forms.TextBox();
            this.txtOriginalPrice = new System.Windows.Forms.TextBox();
            this.Lbn_DiscountPercentage = new System.Windows.Forms.Label();
            this.lbn_originalPrice = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Output_Lbn
            // 
            this.Output_Lbn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.Output_Lbn.Location = new System.Drawing.Point(445, 199);
            this.Output_Lbn.Name = "Output_Lbn";
            this.Output_Lbn.Size = new System.Drawing.Size(305, 26);
            this.Output_Lbn.TabIndex = 10;
            // 
            // Btn_Exit
            // 
            this.Btn_Exit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.Btn_Exit.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Exit.Location = new System.Drawing.Point(376, 329);
            this.Btn_Exit.Name = "Btn_Exit";
            this.Btn_Exit.Size = new System.Drawing.Size(139, 89);
            this.Btn_Exit.TabIndex = 11;
            this.Btn_Exit.Text = "Exit";
            this.Btn_Exit.UseVisualStyleBackColor = false;
            this.Btn_Exit.Click += new System.EventHandler(this.Btn_Exit_Click);
            // 
            // Btn_Calculate
            // 
            this.Btn_Calculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.Btn_Calculate.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Calculate.Location = new System.Drawing.Point(229, 329);
            this.Btn_Calculate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Calculate.Name = "Btn_Calculate";
            this.Btn_Calculate.Size = new System.Drawing.Size(133, 89);
            this.Btn_Calculate.TabIndex = 9;
            this.Btn_Calculate.Text = "Calculate Sales Price ";
            this.Btn_Calculate.UseVisualStyleBackColor = false;
            this.Btn_Calculate.Click += new System.EventHandler(this.Btn_Calculate_Click);
            // 
            // salesPrice_Lbn
            // 
            this.salesPrice_Lbn.AutoSize = true;
            this.salesPrice_Lbn.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salesPrice_Lbn.Location = new System.Drawing.Point(282, 193);
            this.salesPrice_Lbn.Name = "salesPrice_Lbn";
            this.salesPrice_Lbn.Size = new System.Drawing.Size(173, 32);
            this.salesPrice_Lbn.TabIndex = 12;
            this.salesPrice_Lbn.Text = "Sales Price: ";
            // 
            // txtDiscountPercentage
            // 
            this.txtDiscountPercentage.Location = new System.Drawing.Point(444, 118);
            this.txtDiscountPercentage.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDiscountPercentage.Name = "txtDiscountPercentage";
            this.txtDiscountPercentage.Size = new System.Drawing.Size(309, 22);
            this.txtDiscountPercentage.TabIndex = 8;
            // 
            // txtOriginalPrice
            // 
            this.txtOriginalPrice.Location = new System.Drawing.Point(447, 44);
            this.txtOriginalPrice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtOriginalPrice.Name = "txtOriginalPrice";
            this.txtOriginalPrice.Size = new System.Drawing.Size(306, 22);
            this.txtOriginalPrice.TabIndex = 7;
            // 
            // Lbn_DiscountPercentage
            // 
            this.Lbn_DiscountPercentage.AutoSize = true;
            this.Lbn_DiscountPercentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbn_DiscountPercentage.Location = new System.Drawing.Point(47, 107);
            this.Lbn_DiscountPercentage.Name = "Lbn_DiscountPercentage";
            this.Lbn_DiscountPercentage.Size = new System.Drawing.Size(408, 32);
            this.Lbn_DiscountPercentage.TabIndex = 14;
            this.Lbn_DiscountPercentage.Text = "Enter the discount percentage: ";
            // 
            // lbn_originalPrice
            // 
            this.lbn_originalPrice.AutoSize = true;
            this.lbn_originalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbn_originalPrice.Location = new System.Drawing.Point(47, 33);
            this.lbn_originalPrice.Name = "lbn_originalPrice";
            this.lbn_originalPrice.Size = new System.Drawing.Size(408, 32);
            this.lbn_originalPrice.TabIndex = 13;
            this.lbn_originalPrice.Text = "Enter the items\'s original price: ";
            // 
            // Sale_Price_Calculator_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Output_Lbn);
            this.Controls.Add(this.Btn_Exit);
            this.Controls.Add(this.Btn_Calculate);
            this.Controls.Add(this.salesPrice_Lbn);
            this.Controls.Add(this.txtDiscountPercentage);
            this.Controls.Add(this.txtOriginalPrice);
            this.Controls.Add(this.Lbn_DiscountPercentage);
            this.Controls.Add(this.lbn_originalPrice);
            this.Name = "Sale_Price_Calculator_form";
            this.Text = "Sale_Price_Calculator_form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Output_Lbn;
        private System.Windows.Forms.Button Btn_Exit;
        private System.Windows.Forms.Button Btn_Calculate;
        private System.Windows.Forms.Label salesPrice_Lbn;
        private System.Windows.Forms.TextBox txtDiscountPercentage;
        private System.Windows.Forms.TextBox txtOriginalPrice;
        private System.Windows.Forms.Label Lbn_DiscountPercentage;
        private System.Windows.Forms.Label lbn_originalPrice;
    }
}