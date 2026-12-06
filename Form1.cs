using System.Text.RegularExpressions;


namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private List<Studenti> studentet = new List<Studenti>();
        private ErrorProvider errorProvider1 = new ErrorProvider();
        private ToolTip toolTip1 = new ToolTip();
        private bool hasUnsavingData = false;
        public Form1()
        {
            InitializeComponent();
            errorProvider1.ContainerControl = this;
            this.AcceptButton = register;
            this.CancelButton = clean;
            this.FormClosing += Form1_FormClosing;

        }
        private void OnlyLetters_keyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void Emri_Mbiemri_validater(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                errorProvider1.SetError(txt, "kjo fushe eshte e dteyrueshme");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txt, "");
            }

        }
        private void onlyNumbers_keyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void age_validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (!int.TryParse(txt.Text, out int age) || age < 16 || age > 100)
            {
                errorProvider1.SetError(txt, "Mosha duhet te jete numer midis 16 dhe 100");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txt, "");
            }
        }
        private void Email_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(txt.Text, pattern))
            {
                errorProvider1.SetError(txt, "Vendosni nje email te sakte.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txt, "");
            }
        }
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            register.Enabled = checkBox4.Checked;
            UpdateProgress();
            hasUnsavingData = true;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            register.Enabled = false;

        }

        private void UpdateProgress()
        {
            int total = 7;
            int completed = 0;

               if (!string.IsNullOrWhiteSpace(txtEmri.Text))
                completed++;

            if (!string.IsNullOrWhiteSpace(txtMbiemri.Text))
                completed++;

            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                completed++;

            if (!string.IsNullOrWhiteSpace(age.Text))
                completed++;

            if (Bachelor.Checked || Master.Checked || Doktorature.Checked)
                completed++;

            int selectedInterests = 0;

            if (web.Checked) selectedInterests++;
            if (desktop.Checked) selectedInterests++;
            if (db.Checked) selectedInterests++;

            if (selectedInterests >= 2)
                completed++;

            if (checkBox4.Checked)
                completed++;

            int percentage = (completed * 100) / total;

            progressBar1.Value = percentage;
            lblProgress.Text = $"Plotesuar {percentage}%";

            if (percentage < 50)
                lblProgress.ForeColor = Color.Red;
            else if (percentage < 100)
                lblProgress.ForeColor = Color.Orange;
            else
                lblProgress.ForeColor = Color.Green;
        }
        private void Options_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProgress();
            hasUnsavingData = true;
        }
        private void ClearForm()
        {
            txtEmri.Clear();
            txtMbiemri.Clear();
            txtEmail.Clear();
            age.Clear();

            Bachelor.Checked = false;
            Master.Checked = false;
            Doktorature.Checked = false;

            web.Checked = false;
            desktop.Checked = false;
            db.Checked = false;

            checkBox4.Checked = false;

            errorProvider1.Clear();
            register.Enabled = false;

            hasUnsavingData = false;
            UpdateProgress();
        }
        private void register_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;

            int selectedInterests = 0;

            if (web.Checked) selectedInterests++;
            if (desktop.Checked) selectedInterests++;
            if (db.Checked) selectedInterests++;

            if (selectedInterests < 2)
            {
                MessageBox.Show("Duhet të zgjidhni të paktën dy interesa.");
                return;
            }

            string niveli = "";

            if (Bachelor.Checked) niveli = "Bachelor";
            else if (Master.Checked) niveli = "Master";
            else if (Doktorature.Checked) niveli = "Doktoraturë";

            if (niveli == "")
            {
                MessageBox.Show("Zgjidhni nivelin e studimeve.");
                return;
            }

            Studenti studentiRi = new Studenti
            {
                Emri = txtEmri.Text,
                Mbiemri = txtMbiemri.Text,
                Email = txtEmail.Text,
                Mosha = int.Parse(age.Text),
                NiveliStudimeve = niveli,
                Interesat = new List<string>()
            };

            if (web.Checked) studentiRi.Interesat.Add("Web");
            if (desktop.Checked) studentiRi.Interesat.Add("Desktop");
            if (db.Checked) studentiRi.Interesat.Add("Databaza");

            studentet.Add(studentiRi);

            MessageBox.Show("Studenti u regjistrua me sukses!");

            hasUnsavingData = false;
            ClearForm();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hasUnsavingData)
            {
                DialogResult result = MessageBox.Show(
                    "Ka te dhena te paruajtura . Jeni i sigurt qe doni ta mbyllkni formularin?",
                    "Konfirmim",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    e.Cancel = false;
                }
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }
        private void clean_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Jeni te sigurt qe doni te pastroni formularin?",
                "Konfirmim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                ClearForm();
            }
        }
        private void txtEmri_TextChanged(object sender, EventArgs e)
        {

        }

        private void Email_validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void Fields_TextChanged(object sender, EventArgs e)
        {

            UpdateProgress();
            hasUnsavingData = true;

        }
    }
}
