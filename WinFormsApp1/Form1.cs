namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        private Calculator calculator = new Calculator();
        private decimal firstNumber = 0;
        private decimal memory = 0;
        private string currentOperator = "";
        private bool hasResult = false;
        public Form1()
        {
            InitializeComponent();
        }
        private void AddDigit(string digit)
        {
            if (hasResult)
            {
                txtDisplay.Text = "0";
                hasResult = false;
            }
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = digit;

            }
            else
            {
                txtDisplay.Text += digit;
            }
        }
        //allow only one decimal point
        private void AddDecimal()
        {
            if (hasResult)
            {
                txtDisplay.Text = "0";
                hasResult = false;
            }
            string separator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            if (!txtDisplay.Text.Contains(separator))
            {
                txtDisplay.Text += separator;
            }
        }

        private void numberButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            AddDigit(button.Tag.ToString());
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        //merr nr ne textbox dhe e kthen ne deciml
        private decimal GetCurrentNumber()
        {
            return decimal.Parse(
                txtDisplay.Text,
                System.Globalization.CultureInfo.CurrentCulture
            );
        }
        private void CalculateResult(string buttonName = "")
        {
            decimal secondNumber = GetCurrentNumber();
            decimal result = 0;
            string operation;

            switch (buttonName)
            {
                case "btnPercent":
                    result = calculator.Perqindje(secondNumber);
                    operation = $"{secondNumber} %";
                    break;

                case "btnSign":
                    result = calculator.NdryshoShenjen(secondNumber);
                    operation = $"± {secondNumber}";
                    break;

                case "btnSqrt":
                    result = calculator.RrenjaKatrore(secondNumber);
                    operation = $"√ {secondNumber}";
                    break;

                case "btnSquare":
                    result = calculator.Katrori(secondNumber);
                    operation = $"{secondNumber}²";
                    break;

                case "btnInverse":
                    result = calculator.Inversi(secondNumber);
                    operation = $"1 / {secondNumber}";
                    break;

                default:
                    switch (currentOperator)
                    {
                        case "+":
                            result = calculator.Shto(firstNumber, secondNumber);
                            break;
                        case "-":
                            result = calculator.Zbrit(firstNumber, secondNumber);
                            break;
                        case "*":
                            result = calculator.Shumezo(firstNumber, secondNumber);
                            break;
                        case "/":
                            result = calculator.Pjesto(firstNumber, secondNumber);
                            break;
                        default:
                            return;
                    }

                    operation = $"{firstNumber} {currentOperator} {secondNumber}";

                    firstNumber = result;
                    currentOperator = "";
                    break;
            }

            lstHistory.Items.Add($"{operation} = {result}");

            txtDisplay.Text = result.ToString(
                System.Globalization.CultureInfo.CurrentCulture
            );

            hasResult = true;
        }
        private void btnDecimal_Click(object sender, EventArgs e)
        {
            AddDecimal();
        }
        //fhi vtm nr qe po shkr aktl
        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            hasResult = false;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            currentOperator = "";
            hasResult = false;
        }
        //kthen nr ne deciml dhe e ruan ate 
        private void SetOperator(string op)
        {
            firstNumber = decimal.Parse(
                txtDisplay.Text,
                System.Globalization.CultureInfo.CurrentCulture
            );

            currentOperator = op;
            hasResult = true;
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            else
            {
                txtDisplay.Text = "0";
            }

        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            try
            {
                CalculateResult();
            }
            catch (ArithmeticException ex)
            {
                MessageBox.Show(ex.Message, "Gabim");
                txtDisplay.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gabim");
            }
        }
        private void ExtraButtons_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            try
            {
                CalculateResult(button.Name);
            }
            catch (ArithmeticException ex)
            {
                MessageBox.Show(ex.Message, "Gabim");
                txtDisplay.Text = "0";
            }
        }
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            SetOperator("+");


        }

        private void btnSubtract_Click_1(object sender, EventArgs e)
        {
            SetOperator("-");

        }

        private void btnMultiply_Click_1(object sender, EventArgs e)
        {
            SetOperator("*");

        }


        private void btnDivide_Click_2(object sender, EventArgs e)
        {
            SetOperator("/");

        }

        private void lstHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstHistory.SelectedItem == null)
                return;

            string selectedEntry = lstHistory.SelectedItem.ToString();

            string[] parts = selectedEntry.Split('=');

            if (parts.Length == 2)
            {
                txtDisplay.Text = parts[1].Trim();

                if (decimal.TryParse(
                    txtDisplay.Text,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out decimal result))
                {
                    firstNumber = result;
                    currentOperator = "";
                    hasResult = true;
                }
            }
        }
    }

}
