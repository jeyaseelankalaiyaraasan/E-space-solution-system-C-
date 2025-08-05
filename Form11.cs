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
    public partial class Form11 : Form
    {
         SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form11()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form10 x = new Form10();
            x.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into mars_colonization_id__conduct_no( mars_colonization_id,conduct_no) values('" + comboBox1.Text + "','" + textBox2.Text + "')", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("insert success");

                con.Close();
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("do you want to update the data?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update mars_colonization_id__conduct_no set conduct_no ='" + textBox2.Text + "' where mars_colonization_id='" + comboBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("update sucess");

                con.Close();

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedCode = comboBox1.SelectedItem.ToString();
                MessageBox.Show("Selected mars_colonization_id: " + selectedCode);
            }
            SqlCommand cmd = new SqlCommand("select * from mars_colonization_id__conduct_no where mars_colonization_id LIKE '" + comboBox1.Text + "'", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                textBox2.Text = sdr["conduct_no"].ToString();

                MessageBox.Show("EXisting mars_colonization_id__conduct_no details search sucessfull");
            }
    
            con.Close();

        }
        private void colonists()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT mars_colonization_id FROM colonist", con);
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

        private void Form11_Load(object sender, EventArgs e)
        {
            colonists();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from mars_colonization_id__conduct_no where mars_colonization_id='" + comboBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing mars_colonization_id__conduct_no details deleted successfull", "mars_colonization_id__conduct_no details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                
                
                con.Close();
            }

        }
        }
        }

      
        


    

