namespace ExpsenseTracker
{
    partial class Form1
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
            this.textBoxItem = new System.Windows.Forms.TextBox();
            this.textBoxAmount = new System.Windows.Forms.TextBox();
            this.addexpense = new System.Windows.Forms.Button();
            this.listBoxExpenseList = new System.Windows.Forms.ListBox();
            this.remove = new System.Windows.Forms.Button();
            this.totalExpenseBox = new System.Windows.Forms.ListBox();
            this.calculateButton = new System.Windows.Forms.Button();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // textBoxItem
            // 
            this.textBoxItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.25F);
            this.textBoxItem.Location = new System.Drawing.Point(160, 73);
            this.textBoxItem.Name = "textBoxItem";
            this.textBoxItem.Size = new System.Drawing.Size(253, 32);
            this.textBoxItem.TabIndex = 0;
            this.textBoxItem.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBoxAmount
            // 
            this.textBoxAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.25F);
            this.textBoxAmount.Location = new System.Drawing.Point(419, 73);
            this.textBoxAmount.Name = "textBoxAmount";
            this.textBoxAmount.Size = new System.Drawing.Size(89, 32);
            this.textBoxAmount.TabIndex = 1;
            this.textBoxAmount.TextChanged += new System.EventHandler(this.amountText_TextChanged);
            // 
            // addexpense
            // 
            this.addexpense.Location = new System.Drawing.Point(160, 111);
            this.addexpense.Name = "addexpense";
            this.addexpense.Size = new System.Drawing.Size(348, 40);
            this.addexpense.TabIndex = 2;
            this.addexpense.Text = "Add expense";
            this.addexpense.UseVisualStyleBackColor = true;
            this.addexpense.Click += new System.EventHandler(this.addexpense_Click);
            // 
            // listBoxExpenseList
            // 
            this.listBoxExpenseList.FormattingEnabled = true;
            this.listBoxExpenseList.Location = new System.Drawing.Point(160, 157);
            this.listBoxExpenseList.Name = "listBoxExpenseList";
            this.listBoxExpenseList.Size = new System.Drawing.Size(348, 95);
            this.listBoxExpenseList.TabIndex = 3;
            this.listBoxExpenseList.SelectedIndexChanged += new System.EventHandler(this.allexpenses_SelectedIndexChanged);
            // 
            // remove
            // 
            this.remove.Location = new System.Drawing.Point(160, 258);
            this.remove.Name = "remove";
            this.remove.Size = new System.Drawing.Size(348, 27);
            this.remove.TabIndex = 4;
            this.remove.Text = "remove";
            this.remove.UseVisualStyleBackColor = true;
            this.remove.Click += new System.EventHandler(this.remove_Click);
            // 
            // totalExpenseBox
            // 
            this.totalExpenseBox.FormattingEnabled = true;
            this.totalExpenseBox.Location = new System.Drawing.Point(160, 324);
            this.totalExpenseBox.Name = "totalExpenseBox";
            this.totalExpenseBox.Size = new System.Drawing.Size(348, 108);
            this.totalExpenseBox.TabIndex = 5;
            this.totalExpenseBox.SelectedIndexChanged += new System.EventHandler(this.totalExpenseBox_SelectedIndexChanged);
            // 
            // calculateButton
            // 
            this.calculateButton.Location = new System.Drawing.Point(160, 291);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(348, 27);
            this.calculateButton.TabIndex = 6;
            this.calculateButton.Text = "Calculate total";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboBoxCategory
            // 
            this.comboBoxCategory.FormattingEnabled = true;
            this.comboBoxCategory.Location = new System.Drawing.Point(160, 46);
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(348, 21);
            this.comboBoxCategory.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 444);
            this.Controls.Add(this.comboBoxCategory);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.totalExpenseBox);
            this.Controls.Add(this.remove);
            this.Controls.Add(this.listBoxExpenseList);
            this.Controls.Add(this.addexpense);
            this.Controls.Add(this.textBoxAmount);
            this.Controls.Add(this.textBoxItem);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxItem;
        private System.Windows.Forms.TextBox textBoxAmount;
        private System.Windows.Forms.Button addexpense;
        private System.Windows.Forms.ListBox listBoxExpenseList;
        private System.Windows.Forms.Button remove;
        private System.Windows.Forms.ListBox totalExpenseBox;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.ComboBox comboBoxCategory;
    }
}

