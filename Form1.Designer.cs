namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.  
        /// </summary>
        private void InitializeComponent()
        {

            Emri = new Label();
            label1 = new Label();
            txtMbiemri = new TextBox();
            label2 = new Label();
            label3 = new Label();
            age = new TextBox();
            groupBox1 = new GroupBox();
            Doktorature = new RadioButton();
            Master = new RadioButton();
            Bachelor = new RadioButton();
            groupBox2 = new GroupBox();
            db = new CheckBox();
            desktop = new CheckBox();
            web = new CheckBox();
            checkBox4 = new CheckBox();
            progressBar1 = new ProgressBar();
            lblProgress = new Label();
            register = new Button();
            clean = new Button();
            txtEmri = new TextBox();
            txtEmail = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // Emri
            // 
            Emri.AutoSize = true;
            Emri.Location = new Point(87, 31);
            Emri.Name = "Emri";
            Emri.Size = new Size(42, 20);
            Emri.TabIndex = 1;
            Emri.Text = "Emri:";
            Emri.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(87, 82);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 2;
            label1.Text = "Mbiemri:";
            label1.Click += label1_Click_1;
            // 
            // txtMbiemri
            // 
            txtMbiemri.Location = new Point(170, 75);
            txtMbiemri.Name = "txtMbiemri";
            txtMbiemri.Size = new Size(164, 27);
            txtMbiemri.TabIndex = 1;
            txtMbiemri.TextChanged += Fields_TextChanged;
            txtMbiemri.KeyPress += OnlyLetters_keyPress;
            txtMbiemri.Validating += Emri_Mbiemri_validater;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 130);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 4;
            label2.Text = "Email:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(87, 168);
            label3.Name = "label3";
            label3.Size = new Size(56, 20);
            label3.TabIndex = 6;
            label3.Text = "Mosha:";
            label3.Click += label3_Click;
            // 
            // age
            // 
            age.Location = new Point(170, 165);
            age.Name = "age";
            age.Size = new Size(164, 27);
            age.TabIndex = 3;
            age.TextChanged += Fields_TextChanged;
            age.KeyPress += onlyNumbers_keyPress;
            age.Validating += age_validating;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Doktorature);
            groupBox1.Controls.Add(Master);
            groupBox1.Controls.Add(Bachelor);
            groupBox1.Location = new Point(87, 207);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 125);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Niveli i studimeve:";
            // 
            // Doktorature
            // 
            Doktorature.AutoSize = true;
            Doktorature.Location = new Point(6, 86);
            Doktorature.Name = "Doktorature";
            Doktorature.Size = new Size(110, 24);
            Doktorature.TabIndex = 7;
            Doktorature.TabStop = true;
            Doktorature.Text = "Doktorature";
            Doktorature.UseVisualStyleBackColor = true;
            Doktorature.CheckedChanged += Options_CheckedChanged;
            // 
            // Master
            // 
            Master.AutoSize = true;
            Master.Location = new Point(6, 56);
            Master.Name = "Master";
            Master.Size = new Size(75, 24);
            Master.TabIndex = 6;
            Master.TabStop = true;
            Master.Text = "Master";
            Master.TextAlign = ContentAlignment.MiddleCenter;
            Master.UseVisualStyleBackColor = true;
            Master.CheckedChanged += Options_CheckedChanged;
            // 
            // Bachelor
            // 
            Bachelor.AutoSize = true;
            Bachelor.Location = new Point(6, 26);
            Bachelor.Name = "Bachelor";
            Bachelor.Size = new Size(88, 24);
            Bachelor.TabIndex = 5;
            Bachelor.TabStop = true;
            Bachelor.Text = "Bachelor";
            Bachelor.UseVisualStyleBackColor = true;
            Bachelor.CheckedChanged += Options_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(db);
            groupBox2.Controls.Add(desktop);
            groupBox2.Controls.Add(web);
            groupBox2.Location = new Point(399, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 125);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Interesat";
            // 
            // db
            // 
            db.AutoSize = true;
            db.Location = new Point(12, 86);
            db.Name = "db";
            db.Size = new Size(95, 24);
            db.TabIndex = 11;
            db.Text = "Databaze";
            db.UseVisualStyleBackColor = true;
            db.CheckedChanged += Options_CheckedChanged;
            // 
            // desktop
            // 
            desktop.AutoSize = true;
            desktop.Location = new Point(12, 56);
            desktop.Name = "desktop";
            desktop.Size = new Size(86, 24);
            desktop.TabIndex = 10;
            desktop.Text = "Desktop";
            desktop.UseVisualStyleBackColor = true;
            desktop.CheckedChanged += Options_CheckedChanged;
            // 
            // web
            // 
            web.AutoSize = true;
            web.Location = new Point(12, 25);
            web.Name = "web";
            web.Size = new Size(61, 24);
            web.TabIndex = 9;
            web.Text = "Web";
            web.UseVisualStyleBackColor = true;
            web.CheckedChanged += Options_CheckedChanged;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(402, 176);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(124, 24);
            checkBox4.TabIndex = 12;
            checkBox4.Text = "Pranoj kushtet";
            checkBox4.UseVisualStyleBackColor = true;
            checkBox4.CheckedChanged += checkBox4_CheckedChanged;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(402, 220);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(247, 24);
            progressBar1.TabIndex = 12;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Location = new Point(404, 252);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(94, 20);
            lblProgress.TabIndex = 13;
            lblProgress.Text = "Plotesuar 0%";
            lblProgress.Click += label4_Click_1;
            // 
            // register
            // 
            register.Location = new Point(540, 293);
            register.Name = "register";
            register.Size = new Size(94, 29);
            register.TabIndex = 14;
            register.Text = "Regjistrohu";
            register.UseVisualStyleBackColor = true;
            register.Click += register_Click;
            // 
            // clean
            // 
            clean.Location = new Point(399, 291);
            clean.Name = "clean";
            clean.Size = new Size(94, 29);
            clean.TabIndex = 13;
            clean.Text = "Pastro";
            clean.UseVisualStyleBackColor = true;
            clean.Click += clean_Click;
            // 
            // txtEmri
            // 
            txtEmri.Location = new Point(170, 26);
            txtEmri.Name = "txtEmri";
            txtEmri.Size = new Size(164, 27);
            txtEmri.TabIndex = 0;
            txtEmri.TextChanged += Fields_TextChanged;
            txtEmri.KeyPress += OnlyLetters_keyPress;
            txtEmri.Validating += Emri_Mbiemri_validater;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(170, 123);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(164, 27);
            txtEmail.TabIndex = 2;
            txtEmail.TextChanged += Fields_TextChanged;
            txtEmail.Validating += Email_Validating;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(clean);
            Controls.Add(register);
            Controls.Add(lblProgress);
            Controls.Add(progressBar1);
            Controls.Add(checkBox4);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(age);
            Controls.Add(label3);
            Controls.Add(txtEmail);
            Controls.Add(label2);
            Controls.Add(txtMbiemri);
            Controls.Add(label1);
            Controls.Add(Emri);
            Controls.Add(txtEmri);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Label Emri;
        private Label label1;
        private TextBox txtEmri;
        private TextBox txtMbiemri;
        private Label label2;
        private TextBox txtEmail;
        private Label label3;
        private TextBox age;

        private GroupBox groupBox1;
        private RadioButton Bachelor;
        private RadioButton Master;
        private RadioButton Doktorature;

        private GroupBox groupBox2;
        private CheckBox web;
        private CheckBox desktop;
        private CheckBox db;
        private CheckBox checkBox4;

        private ProgressBar progressBar1;
        private Label lblProgress;
        private Button register;
        private Button clean;

    }
}
