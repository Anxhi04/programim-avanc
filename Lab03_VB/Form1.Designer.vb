<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblMoving = New Label()
        btnMoveX = New Button()
        btnMoveY = New Button()
        lblStep = New Label()
        nudStep = New NumericUpDown()
        lblPosition = New Label()
        btnReset = New Button()
        CType(nudStep, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblMoving
        ' 
        lblMoving.AutoSize = True
        lblMoving.BackColor = Color.LightBlue
        lblMoving.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblMoving.Location = New Point(101, 93)
        lblMoving.Name = "lblMoving"
        lblMoving.Size = New Size(56, 37)
        lblMoving.TabIndex = 0
        lblMoving.Text = "FTI"
        ' 
        ' btnMoveX
        ' 
        btnMoveX.Location = New Point(484, 353)
        btnMoveX.Name = "btnMoveX"
        btnMoveX.Size = New Size(94, 29)
        btnMoveX.TabIndex = 1
        btnMoveX.Text = "Leviz X"
        btnMoveX.UseVisualStyleBackColor = True
        ' 
        ' btnMoveY
        ' 
        btnMoveY.Location = New Point(608, 353)
        btnMoveY.Name = "btnMoveY"
        btnMoveY.Size = New Size(94, 29)
        btnMoveY.TabIndex = 2
        btnMoveY.Text = "Leviz Y"
        btnMoveY.UseVisualStyleBackColor = True
        ' 
        ' lblStep
        ' 
        lblStep.AutoSize = True
        lblStep.Location = New Point(484, 312)
        lblStep.Name = "lblStep"
        lblStep.Size = New Size(74, 20)
        lblStep.TabIndex = 3
        lblStep.Text = "Hapi (px):"
        ' 
        ' nudStep
        ' 
        nudStep.Location = New Point(576, 310)
        nudStep.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        nudStep.Name = "nudStep"
        nudStep.Size = New Size(150, 27)
        nudStep.TabIndex = 4
        nudStep.Value = New Decimal(New Integer() {20, 0, 0, 0})
        ' 
        ' lblPosition
        ' 
        lblPosition.AutoSize = True
        lblPosition.Location = New Point(484, 275)
        lblPosition.Name = "lblPosition"
        lblPosition.Size = New Size(127, 20)
        lblPosition.TabIndex = 5
        lblPosition.Text = "X: 0, Y: 0, #000000"
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(584, 400)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(94, 29)
        btnReset.TabIndex = 7
        btnReset.Text = "Rivendos"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(782, 453)
        Controls.Add(btnReset)
        Controls.Add(lblPosition)
        Controls.Add(nudStep)
        Controls.Add(lblStep)
        Controls.Add(btnMoveY)
        Controls.Add(btnMoveX)
        Controls.Add(lblMoving)
        Name = "Form1"
        Text = "lqb 3"
        CType(nudStep, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblMoving As Label
    Friend WithEvents btnMoveX As Button
    Friend WithEvents btnMoveY As Button
    Friend WithEvents lblStep As Label
    Friend WithEvents nudStep As NumericUpDown
    Friend WithEvents lblPosition As Label
    Friend WithEvents btnReset As Button

End Class
