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
    public partial class Form8 : Form
    {
         SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form8()
        {
            InitializeComponent();
        }
       
        

        
        
    
        private void button4_Click(object sender, EventArgs e)
        {
            Form2 x = new Form2();
            x.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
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

        private void button7_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("do you want to update the data?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update pilot1 set no_of_space_hours='" + textBox3.Text + "', rank= '" + textBox2.Text + "', experience= '" + textBox4.Text + "',name ='" + textBox5.Text + "',jet_unicode = '" + comboBox1.Text
                    + "' where pilot_id='" + textBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("update sucess");
                
                con.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || comboBox1.Text == "")
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into pilot1( pilot_id,rank,no_of_space_hours,experience,name,jet_unicode) values('" + textBox1.Text + "','" + textBox2.Text + "','"
                    + textBox3.Text + "','" + textBox4.Text + "' ,'" + textBox5.Text + "' ,'" + comboBox1.Text + "')", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("insert success");
                
                con.Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form9 x = new Form9();
            x.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select * from pilot1 where pilot_id LIKE '" + textBox1.Text + "'", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                textBox2.Text = sdr["rank"].ToString();
                textBox3.Text = sdr["no_of_space_hours"].ToString();
                textBox4.Text = sdr["experience"].ToString();
                textBox5.Text = sdr["name"].ToString();
                comboBox1.Text = sdr["jet_unicode"].ToString();
                MessageBox.Show("EXisting E-jet details search sucessfull");
            }
            else
            {
                MessageBox.Show("data not found");
            }
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from pilot1 where pilot_id='" + textBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing pilot details deleted successfull", "pilot details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                
                con.Close();
            }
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
        private void E_jets()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT jet_unicode FROM E_Jet2", con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                comboBox1.Items.Clear();
                while (sdr.Read())
                {
                    comboBox1.Items.Add(sdr["jet_unicode"].ToString());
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
                MessageBox.Show("Selected jet_unicode: " + selectedCode);



            }
                
            
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            E_jets();
        }
    }
}
       

