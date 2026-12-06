namespace Lab03_CS;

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
        lblMoving = new Label();
        btnMoveX = new Button();
        btnMoveY = new Button();
        lblStep = new Label();
        nudStep = new NumericUpDown();
        btnReset = new Button();
        lblPosition = new Label();
        ((System.ComponentModel.ISupportInitialize)nudStep).BeginInit();
        SuspendLayout();
        // 
        // lblMoving
        // 
        lblMoving.AutoSize = true;
        lblMoving.BackColor = Color.LightBlue;
        lblMoving.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblMoving.Location = new Point(50, 67);
        lblMoving.Name = "lblMoving";
        lblMoving.Size = new Size(56, 37);
        lblMoving.TabIndex = 0;
        lblMoving.Text = "FTI";
        lblMoving.Click += label1_Click;
        // 
        // btnMoveX
        // 
        btnMoveX.Location = new Point(551, 306);
        btnMoveX.Name = "btnMoveX";
        btnMoveX.Size = new Size(94, 29);
        btnMoveX.TabIndex = 1;
        btnMoveX.Text = "Leviz X";
        btnMoveX.UseVisualStyleBackColor = true;
        btnMoveX.Click += btnMoveX_Click;
        // 
        // btnMoveY
        // 
        btnMoveY.Location = new Point(651, 306);
        btnMoveY.Name = "btnMoveY";
        btnMoveY.Size = new Size(94, 29);
        btnMoveY.TabIndex = 2;
        btnMoveY.Text = "Leviz Y";
        btnMoveY.UseVisualStyleBackColor = true;
        btnMoveY.Click += btnMoveY_Click;
        // 
        // lblStep
        // 
        lblStep.AutoSize = true;
        lblStep.Location = new Point(551, 264);
        lblStep.Name = "lblStep";
        lblStep.Size = new Size(70, 20);
        lblStep.TabIndex = 3;
        lblStep.Text = "Hapi(px):";
        // 
        // nudStep
        // 
        nudStep.Location = new Point(628, 264);
        nudStep.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
        nudStep.Name = "nudStep";
        nudStep.Size = new Size(150, 27);
        nudStep.TabIndex = 4;
        nudStep.Value = new decimal(new int[] { 20, 0, 0, 0 });
        // 
        // btnReset
        // 
        btnReset.Location = new Point(629, 358);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(94, 29);
        btnReset.TabIndex = 5;
        btnReset.Text = "Rivendos";
        btnReset.UseVisualStyleBackColor = true;
        btnReset.Click += Form1_Resize;
        // 
        // lblPosition
        // 
        lblPosition.AutoSize = true;
        lblPosition.Location = new Point(600, 231);
        lblPosition.Name = "lblPosition";
        lblPosition.Size = new Size(127, 20);
        lblPosition.TabIndex = 6;
        lblPosition.Text = "X: 0, Y: 0, #000000";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(782, 453);
        Controls.Add(lblPosition);
        Controls.Add(btnReset);
        Controls.Add(nudStep);
        Controls.Add(lblStep);
        Controls.Add(btnMoveY);
        Controls.Add(btnMoveX);
        Controls.Add(lblMoving);
        KeyPreview = true;
        Name = "Form1";
        Text = "Laboratori 3 - C#";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)nudStep).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblMoving;
    private Button btnMoveX;
    private Button btnMoveY;
    private Label lblStep;
    private NumericUpDown nudStep;
    private Button btnReset;
    private Label lblPosition;
}
