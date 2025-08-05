using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApplication8
{
    public partial class Form12 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form12()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form10 x = new Form10();
            x.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select * from dependent where mars_colonization_id LIKE '" + comboBox1.Text + "'", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                textBox1.Text = sdr["name"].ToString();
                textBox2.Text = sdr["age"].ToString();
                textBox3.Text = sdr["relationship"].ToString();
                textBox4.Text = sdr["gender"].ToString();
                textBox5.Text = sdr["date_of_birth"].ToString();
                MessageBox.Show("EXisting E-jet details search sucessfull");
            }
            else
            {
                MessageBox.Show("data not found");
            }
            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from dependent where mars_colonization_id='" + comboBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing dependent details deleted successfull", "dependent details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("do you want to update the data?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update dependent set relationship='" + textBox3.Text + "', age= '" + textBox2.Text + "', gender= '" + textBox4.Text + "',date_of_birth ='" + textBox5.Text + "',name = '" + textBox1.Text
                    + "' where mars_colonization_id='" + comboBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("update sucess");

                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "" || textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "")
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into dependent( mars_colonization_id,name,age,relationship,gender,date_of_birth) values('" + comboBox1.Text + "','" + textBox1.Text + "','"
                    + textBox2.Text + "','" + textBox3.Text + "' ,'" + textBox4.Text + "' ,'" + textBox5.Text + "')", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("insert success");

                con.Close();
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void colonists()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT mars_colonization_id FROM mars_colonization_id__conduct_no", con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                comboBox1.Items.Clear();
                while (sdr.Read())
                {
                    comboBox1.Items.Add(sdr["mars_colonization_id"].ToString());
                }
                sdr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedCode = comboBox1.SelectedItem.ToString();
                MessageBox.Show("Selected mars_colonization_id: " + selectedCode);
            }
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            colonists();
        }
    }
}
