namespace WinForms_EmployeeManagementApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == string.Empty && textBox2.Text == string.Empty)
            {
                errorProvider1.SetError(textBox1, "Username is required");
                errorProvider1.SetError(textBox2, "Password is required");
            }
            else
            {
                if (textBox1.Text == "Admin" && textBox2.Text == "12345")
                {
                    Form2 f2 = new Form2(textBox1.Text);
                    f2.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Login");
                }
            }
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = " ";
            textBox2.Text = " ";
        }
    }
}
