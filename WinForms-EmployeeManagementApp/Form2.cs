using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace WinForms_EmployeeManagementApp
{
    public partial class Form2 : Form
    {
        //global_declaration
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MyEmployee;Integrated Security=True");

        string gender;
        public Form2(string name)
        {
            InitializeComponent();
            label1.Text = "Welcome " + name.ToUpper();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Chennai");
            comboBox1.Items.Add("Trichy");
            comboBox1.Items.Add("Salem");
            comboBox1.Items.Add("Erode");
            comboBox1.Items.Add("Coimbatore");
            comboBox1.Items.Add("Madurai");
        }

        private void label8_Click(object sender, EventArgs e)
        {
            label8.Text = "Employee Details:";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //create
            SqlCommand cmd = new SqlCommand("insert into emp values(" + textBox1.Text + ",'" + textBox2.Text + "'," + textBox3.Text + ",'" + gender + "'," + maskedTextBox1.Text + ",'" + comboBox1.Text + "')", con);
            con.Open();
            int s = cmd.ExecuteNonQuery();
            if (s > 0)
            {
                MessageBox.Show("Record Inserted");
            }
            loaddata();
            con.Close();
        }

        public void loaddata()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select * from emp", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            gender = "Male";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            gender = "Female";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //update
            SqlCommand cmd = new SqlCommand("update emp set mobileno=" + maskedTextBox1.Text + " where eid=" + textBox1.Text + "", con);
            con.Open();
            int s = cmd.ExecuteNonQuery();
            if (s > 0)
            {
                MessageBox.Show("Record Updated");
            }
            loaddata();
            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //delete
            SqlCommand cmd = new SqlCommand("delete from emp where eid=" + textBox1.Text + "", con);
            con.Open();
            int s = cmd.ExecuteNonQuery();
            if (s > 0)
            {
                MessageBox.Show("Recored Deleted");
            }
            loaddata();
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Select
            SqlCommand cmd = new SqlCommand("Select * from emp where eid =" + textBox1.Text + "", con);
            con.Open();
            SqlDataReader dr;
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                textBox2.Text = dr["ename"].ToString();
                textBox3.Text = dr["eage"].ToString();
                string gr = dr["gender"].ToString();
                if (gr == "Male")
                {
                    radioButton1.Checked = true;
                }
                else
                {
                    radioButton2.Checked = true;
                }
                maskedTextBox1.Text = dr["mobileno"].ToString();
                comboBox1.Text = dr["address"].ToString();
            }
            dr.Close();
            con.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //clear
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            maskedTextBox1.Text = " ";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            comboBox1.SelectedIndex = -1;
        }
    }
}
