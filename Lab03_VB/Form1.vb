Public Class Form1
    Private random As New Random()
    Private Const STEP_DEFAULT As Integer = 20
    Private lastColor As Color = Color.Black

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        nudStep.Minimum = 5
        nudStep.Maximum = 100
        nudStep.Value = STEP_DEFAULT

        lblMoving.Left = (Me.ClientSize.Width - lblMoving.Width) \ 2
        lblMoving.Top = (Me.ClientSize.Height - lblMoving.Height) \ 2

        lastColor = lblMoving.ForeColor

        UpdateStatus()

    End Sub
    Private Sub ChangeRandomColor()

        lastColor = Color.FromArgb(
        random.Next(256),
        random.Next(256),
        random.Next(256)
    )

        lblMoving.ForeColor = lastColor

    End Sub
    Private Sub UpdateStatus()

        lblPosition.Text = "X: " & lblMoving.Left &
                       " | Y: " & lblMoving.Top &
                       " | #" & lastColor.R.ToString("X2") &
                       lastColor.G.ToString("X2") &
                       lastColor.B.ToString("X2")

    End Sub
    Private Sub MoveLabel(dx As Integer, dy As Integer)

        Dim newX As Integer = lblMoving.Left + dx
        Dim newY As Integer = lblMoving.Top + dy

        Dim maxX As Integer = Me.ClientSize.Width - lblMoving.Width
        Dim maxY As Integer = Me.ClientSize.Height - lblMoving.Height

        If newX > maxX Then
            newX = 0
        ElseIf newX < 0 Then
            newX = maxX
        End If

        If newY > maxY Then
            newY = 0
        ElseIf newY < 0 Then
            newY = maxY
        End If

        lblMoving.Location = New Point(newX, newY)

        UpdateStatus()

    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblMoving.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnMoveX.Click

        MoveLabel(CInt(nudStep.Value), 0)
        ChangeRandomColor()
        UpdateStatus()

    End Sub
    Private Sub btnMoveY_Click(sender As Object, e As EventArgs) Handles btnMoveY.Click

        MoveLabel(0, CInt(nudStep.Value))
        ChangeRandomColor()
        UpdateStatus()

    End Sub
    Private Sub CenterLabel()

        lblMoving.Left = (Me.ClientSize.Width - lblMoving.Width) \ 2
        lblMoving.Top = (Me.ClientSize.Height - lblMoving.Height) \ 2

        UpdateStatus()

    End Sub
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click

        CenterLabel()

    End Sub
    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize

        If lblMoving IsNot Nothing AndAlso lblPosition IsNot Nothing Then
            CenterLabel()
        End If

    End Sub
End Class
