namespace finals_brian
{
    partial class FRMregister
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
            lblFirstName = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            lblRsi = new Label();
            button1 = new Button();
            textBox2 = new TextBox();
            textBox5 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(69, 87);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(89, 21);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name:";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 13F);
            textBox1.Location = new Point(166, 77);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(244, 31);
            textBox1.TabIndex = 6;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 13F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1A", "1B", "1C", "1D", "1E", "1F" });
            comboBox1.Location = new Point(166, 188);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(244, 31);
            comboBox1.TabIndex = 10;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 13F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "ACT", "BSOA", "CS", "HM" });
            comboBox2.Location = new Point(166, 151);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(244, 31);
            comboBox2.TabIndex = 11;
            // 
            // lblRsi
            // 
            lblRsi.AutoSize = true;
            lblRsi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRsi.Location = new Point(122, 31);
            lblRsi.Name = "lblRsi";
            lblRsi.Size = new Size(276, 21);
            lblRsi.TabIndex = 12;
            lblRsi.Text = "REGISTER STUDENTS INFORMATION";
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(166, 274);
            button1.Name = "button1";
            button1.Size = new Size(244, 45);
            button1.TabIndex = 13;
            button1.Text = "SAVE RECORD";
            button1.UseVisualStyleBackColor = false;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 13F);
            textBox2.Location = new Point(166, 225);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(244, 31);
            textBox2.TabIndex = 14;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI", 13F);
            textBox5.Location = new Point(166, 114);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(244, 31);
            textBox5.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(118, 235);
            label1.Name = "label1";
            label1.Size = new Size(40, 21);
            label1.TabIndex = 16;
            label1.Text = "Age:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(94, 198);
            label2.Name = "label2";
            label2.Size = new Size(64, 21);
            label2.TabIndex = 17;
            label2.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(96, 161);
            label6.Name = "label6";
            label6.Size = new Size(62, 21);
            label6.TabIndex = 18;
            label6.Text = "Course:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(71, 124);
            label7.Name = "label7";
            label7.Size = new Size(87, 21);
            label7.TabIndex = 19;
            label7.Text = "Last Name:";
            // 
            // FRMregister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(529, 389);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox5);
            Controls.Add(textBox2);
            Controls.Add(button1);
            Controls.Add(lblRsi);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(lblFirstName);
            ForeColor = SystemColors.ControlText;
            Name = "FRMregister";
            Text = "FRMregister";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstName;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label lblRsi;
        private Button button1;
        private TextBox textBox2;
        private TextBox textBox5;
        private Label label1;
        private Label label2;
        private Label label6;
        private Label label7;
    }
}