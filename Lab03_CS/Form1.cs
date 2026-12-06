namespace Lab03_CS;

public partial class Form1 : Form
{
    private readonly Random random = new Random();
    private const int STEP_DEFAULT = 20;
    private Color lastColor = Color.Black;
    public Form1()
    {
        InitializeComponent();
    }
    private void Form1_Load(object sender, EventArgs e)
    {
        nudStep.Minimum = 5;
        nudStep.Maximum = 100;
        nudStep.Value = STEP_DEFAULT;

        lblMoving.Left = (this.ClientSize.Width - lblMoving.Width) / 2;
        lblMoving.Top = (this.ClientSize.Height - lblMoving.Height) / 2;

        lastColor = lblMoving.ForeColor;

        UpdateStatus();
    }
    private void ChangeRandomColor()
    {
        lastColor = Color.FromArgb(
            random.Next(256),
            random.Next(256),
            random.Next(256)
        );

        lblMoving.ForeColor = lastColor;
    }
    private void UpdateStatus()
    {
        lblPosition.Text = "X: " + lblMoving.Left +
                           " | Y: " + lblMoving.Top +
                           " | #" + lastColor.R.ToString("X2") +
                           lastColor.G.ToString("X2") +
                           lastColor.B.ToString("X2");
    }
    private Point CalculateNewPosition(int dx, int dy)
    {
        int newX = lblMoving.Left + dx;
        int newY = lblMoving.Top + dy;

        int maxX = this.ClientSize.Width - lblMoving.Width;
        int maxY = this.ClientSize.Height - lblMoving.Height;

        if (newX > maxX)
            newX = 0;
        else if (newX < 0)
            newX = maxX;

        if (newY > maxY)
            newY = 0;
        else if (newY < 0)
            newY = maxY;

        return new Point(newX, newY);
    }
    private void MoveLabel(int dx, int dy)
    {
        lblMoving.Location = CalculateNewPosition(dx, dy);

        UpdateStatus();
    }
    private void btnMoveX_Click(object sender, EventArgs e)
    {
        MoveLabel((int)nudStep.Value, 0);
        ChangeRandomColor();
        UpdateStatus();
    }
    private void btnMoveY_Click(object sender, EventArgs e)
    {
        MoveLabel(0, (int)nudStep.Value);
        ChangeRandomColor();
        UpdateStatus();
    }
    private void CenterLabel()
    {
        lblMoving.Left = (this.ClientSize.Width - lblMoving.Width) / 2;
        lblMoving.Top = (this.ClientSize.Height - lblMoving.Height) / 2;

        UpdateStatus();
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        CenterLabel();
    }
    private void Form1_Resize(object sender, EventArgs e)
    {
        if (lblMoving != null && lblPosition != null)
        {
            CenterLabel();
        }
    }
    private void label1_Click(object sender, EventArgs e)
    {

    }
}
