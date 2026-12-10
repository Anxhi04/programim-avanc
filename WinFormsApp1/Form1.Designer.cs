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
            pnlCalculator = new Panel();
            btnInverse = new Button();
            btnSquare = new Button();
            btnSqrt = new Button();
            btnPercent = new Button();
            btnSign = new Button();
            lstHistory = new ListBox();
            btnMMinus = new Button();
            btnMPlus = new Button();
            btnMR = new Button();
            btnMC = new Button();
            btnBackspace = new Button();
            btnClear = new Button();
            btnCE = new Button();
            btnEquals = new Button();
            btnDivide = new Button();
            btnMultiply = new Button();
            btnSubtract = new Button();
            btnAdd = new Button();
            btnDecimal = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btn0 = new Button();
            txtDisplay = new TextBox();
            pnlCalculator.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCalculator
            // 
            pnlCalculator.Controls.Add(btnInverse);
            pnlCalculator.Controls.Add(btnSquare);
            pnlCalculator.Controls.Add(btnSqrt);
            pnlCalculator.Controls.Add(btnPercent);
            pnlCalculator.Controls.Add(btnSign);
            pnlCalculator.Controls.Add(lstHistory);
            pnlCalculator.Controls.Add(btnMMinus);
            pnlCalculator.Controls.Add(btnMPlus);
            pnlCalculator.Controls.Add(btnMR);
            pnlCalculator.Controls.Add(btnMC);
            pnlCalculator.Controls.Add(btnBackspace);
            pnlCalculator.Controls.Add(btnClear);
            pnlCalculator.Controls.Add(btnCE);
            pnlCalculator.Controls.Add(btnEquals);
            pnlCalculator.Controls.Add(btnDivide);
            pnlCalculator.Controls.Add(btnMultiply);
            pnlCalculator.Controls.Add(btnSubtract);
            pnlCalculator.Controls.Add(btnAdd);
            pnlCalculator.Controls.Add(btnDecimal);
            pnlCalculator.Controls.Add(btn9);
            pnlCalculator.Controls.Add(btn8);
            pnlCalculator.Controls.Add(btn7);
            pnlCalculator.Controls.Add(btn6);
            pnlCalculator.Controls.Add(btn5);
            pnlCalculator.Controls.Add(btn4);
            pnlCalculator.Controls.Add(btn3);
            pnlCalculator.Controls.Add(btn2);
            pnlCalculator.Controls.Add(btn1);
            pnlCalculator.Controls.Add(btn0);
            pnlCalculator.Controls.Add(txtDisplay);
            pnlCalculator.Location = new Point(20, 20);
            pnlCalculator.Name = "pnlCalculator";
            pnlCalculator.Size = new Size(450, 550);
            pnlCalculator.TabIndex = 0;
            // 
            // btnInverse
            // 
            btnInverse.Location = new Point(336, 205);
            btnInverse.Name = "btnInverse";
            btnInverse.Size = new Size(94, 29);
            btnInverse.TabIndex = 30;
            btnInverse.Text = "1/x";
            btnInverse.UseVisualStyleBackColor = true;
            btnInverse.Click += ExtraButtons_Click;
            // 
            // btnSquare
            // 
            btnSquare.Location = new Point(234, 205);
            btnSquare.Name = "btnSquare";
            btnSquare.Size = new Size(94, 29);
            btnSquare.TabIndex = 29;
            btnSquare.Text = "x²";
            btnSquare.UseVisualStyleBackColor = true;
            btnSquare.Click += ExtraButtons_Click;
            // 
            // btnSqrt
            // 
            btnSqrt.Location = new Point(134, 205);
            btnSqrt.Name = "btnSqrt";
            btnSqrt.Size = new Size(94, 29);
            btnSqrt.TabIndex = 28;
            btnSqrt.Text = "√";
            btnSqrt.UseVisualStyleBackColor = true;
            btnSqrt.Click += ExtraButtons_Click;
            // 
            // btnPercent
            // 
            btnPercent.Location = new Point(22, 205);
            btnPercent.Name = "btnPercent";
            btnPercent.Size = new Size(94, 29);
            btnPercent.TabIndex = 27;
            btnPercent.Text = "%";
            btnPercent.UseVisualStyleBackColor = true;
            btnPercent.Click += ExtraButtons_Click;
            // 
            // btnSign
            // 
            btnSign.Location = new Point(20, 275);
            btnSign.Name = "btnSign";
            btnSign.Size = new Size(94, 29);
            btnSign.TabIndex = 26;
            btnSign.Text = "+-";
            btnSign.UseVisualStyleBackColor = true;
            btnSign.Click += ExtraButtons_Click;
            // 
            // lstHistory
            // 
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(22, 473);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(406, 44);
            lstHistory.TabIndex = 25;
            lstHistory.SelectedIndexChanged += lstHistory_SelectedIndexChanged;
            // 
            // btnMMinus
            // 
            btnMMinus.Location = new Point(336, 240);
            btnMMinus.Name = "btnMMinus";
            btnMMinus.Size = new Size(94, 29);
            btnMMinus.TabIndex = 24;
            btnMMinus.Text = "M-";
            btnMMinus.UseVisualStyleBackColor = true;
            // 
            // btnMPlus
            // 
            btnMPlus.Location = new Point(234, 240);
            btnMPlus.Name = "btnMPlus";
            btnMPlus.Size = new Size(94, 29);
            btnMPlus.TabIndex = 23;
            btnMPlus.Text = "M+";
            btnMPlus.UseVisualStyleBackColor = true;
            // 
            // btnMR
            // 
            btnMR.Location = new Point(134, 240);
            btnMR.Name = "btnMR";
            btnMR.Size = new Size(94, 29);
            btnMR.TabIndex = 22;
            btnMR.Text = "MR";
            btnMR.UseVisualStyleBackColor = true;
            // 
            // btnMC
            // 
            btnMC.Location = new Point(20, 240);
            btnMC.Name = "btnMC";
            btnMC.Size = new Size(94, 29);
            btnMC.TabIndex = 21;
            btnMC.Text = "MC";
            btnMC.UseVisualStyleBackColor = true;
            // 
            // btnBackspace
            // 
            btnBackspace.Location = new Point(336, 275);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(94, 29);
            btnBackspace.TabIndex = 20;
            btnBackspace.Text = "⌫";
            btnBackspace.UseVisualStyleBackColor = true;
            btnBackspace.Click += btnBackspace_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(234, 275);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 19;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnCE
            // 
            btnCE.Location = new Point(134, 275);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(94, 29);
            btnCE.TabIndex = 18;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = true;
            btnCE.Click += btnCE_Click;
            // 
            // btnEquals
            // 
            btnEquals.Location = new Point(334, 434);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(94, 29);
            btnEquals.TabIndex = 17;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = true;
            btnEquals.Click += btnEquals_Click;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(234, 434);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(94, 29);
            btnDivide.TabIndex = 16;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += btnDivide_Click_2;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(334, 380);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(94, 29);
            btnMultiply.TabIndex = 15;
            btnMultiply.Text = "*";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += btnMultiply_Click_1;
            // 
            // btnSubtract
            // 
            btnSubtract.Location = new Point(334, 345);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(94, 29);
            btnSubtract.TabIndex = 14;
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += btnSubtract_Click_1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(336, 310);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnDecimal
            // 
            btnDecimal.Location = new Point(20, 434);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(94, 29);
            btnDecimal.TabIndex = 12;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = true;
            btnDecimal.Click += btnDecimal_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(234, 310);
            btn9.Name = "btn9";
            btn9.Size = new Size(94, 29);
            btn9.TabIndex = 10;
            btn9.Tag = "9";
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += numberButton_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(134, 310);
            btn8.Name = "btn8";
            btn8.Size = new Size(94, 29);
            btn8.TabIndex = 9;
            btn8.Tag = "8";
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += numberButton_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(20, 310);
            btn7.Name = "btn7";
            btn7.Size = new Size(94, 29);
            btn7.TabIndex = 8;
            btn7.Tag = "7";
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += numberButton_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(234, 345);
            btn6.Name = "btn6";
            btn6.Size = new Size(94, 29);
            btn6.TabIndex = 7;
            btn6.Tag = "6";
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += numberButton_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(134, 345);
            btn5.Name = "btn5";
            btn5.Size = new Size(94, 29);
            btn5.TabIndex = 6;
            btn5.Tag = "5";
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += numberButton_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(20, 345);
            btn4.Name = "btn4";
            btn4.Size = new Size(94, 29);
            btn4.TabIndex = 5;
            btn4.Tag = "4";
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += numberButton_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(234, 380);
            btn3.Name = "btn3";
            btn3.Size = new Size(94, 29);
            btn3.TabIndex = 4;
            btn3.Tag = "3";
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += numberButton_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(134, 380);
            btn2.Name = "btn2";
            btn2.Size = new Size(94, 29);
            btn2.TabIndex = 3;
            btn2.Tag = "2";
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += numberButton_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(20, 380);
            btn1.Name = "btn1";
            btn1.Size = new Size(94, 29);
            btn1.TabIndex = 2;
            btn1.Tag = "1";
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += numberButton_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(134, 434);
            btn0.Name = "btn0";
            btn0.Size = new Size(94, 29);
            btn0.TabIndex = 1;
            btn0.Tag = "0";
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += numberButton_Click;
            // 
            // txtDisplay
            // 
            txtDisplay.Font = new Font("Segoe UI", 22F);
            txtDisplay.Location = new Point(30, 25);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(400, 56);
            txtDisplay.TabIndex = 0;
            txtDisplay.Text = "0";
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 603);
            Controls.Add(pnlCalculator);
            KeyPreview = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Makina llogaritese";
            Load += Form1_Load;
            pnlCalculator.ResumeLayout(false);
            pnlCalculator.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCalculator;
        private Button btn0;
        private TextBox txtDisplay;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnEquals;
        private Button btnDivide;
        private Button btnMultiply;
        private Button btnSubtract;
        private Button btnAdd;
        private Button btnDecimal;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btnMMinus;
        private Button btnMPlus;
        private Button btnMR;
        private Button btnMC;
        private Button btnBackspace;
        private Button btnClear;
        private Button btnCE;
        private ListBox lstHistory;
        private Button btnSign;
        private Button btnInverse;
        private Button btnSquare;
        private Button btnSqrt;
        private Button btnPercent;
    }
}
