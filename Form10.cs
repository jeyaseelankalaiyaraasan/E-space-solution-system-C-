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
    public partial class Form10 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form10()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form11 x = new Form11();
            x.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form12 x = new Form12();
            x.Show();
            this.Hide();
        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
        
        private void textBox12_TextChanged(object sender, EventArgs e)
        {
             
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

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
        
        public void clearMethod()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            
            textBox10.Clear();
            textBox11.Clear();
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            clearMethod();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form2 x = new Form2();
            x.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select * from colonist where mars_Colonization_id LIKE '" + textBox1.Text + "'", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                textBox2.Text = sdr["age"].ToString();
                textBox3.Text = sdr["sure_name"].ToString();
                textBox4.Text = sdr["first_name"].ToString();
                textBox5.Text = sdr["Middle_name"].ToString();
                textBox6.Text = sdr["gender"].ToString();
                textBox7.Text = sdr["Civil_stauts"].ToString();
                textBox8.Text = sdr["Qualification"].ToString();
                textBox9.Text = sdr["Date_of_birth"].ToString();
                textBox10.Text = sdr["earth_address"].ToString();
                textBox11.Text = sdr["relationship"].ToString();
                comboBox1.Text = sdr["trip_id"].ToString();
                comboBox2.Text = sdr["Colony_lot_No"].ToString();
                MessageBox.Show("EXisting house details search sucessfull");
            }
            else
            {
                MessageBox.Show("data not found");
            }
            con.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from colonist where mars_Colonization_id='" + textBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing colonist details deleted successfull", "colonist details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                
                
                clearMethod();
                con.Close();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("do you want to update the data?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update colonist set sure_name='" + textBox3.Text + "', age= '" + textBox2.Text + "', first_name= '" + textBox4.Text + "',Middle_name ='" + textBox5.Text + "', gender= '" + textBox6.Text + "', Civil_stauts= '" + textBox7.Text + "',Qualification ='" + textBox8.Text + "', Date_of_birth= '" + DateTime.Parse(textBox9.Text) + "', earth_address= '" + textBox10.Text + "',relationship ='" + textBox11.Text + "',trip_id ='" + comboBox1.Text + "',Colony_lot_No = '" + comboBox2.Text
                    + "' where mars_Colonization_id='" + textBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("update sucess");
                clearMethod();
                
               
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "" || textBox8.Text == "" || textBox9.Text == "" || textBox10.Text == "" || textBox11.Text == "" || comboBox1.Text ==""|| comboBox2.Text == "")
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into colonist( mars_Colonization_id,age,sure_name,first_name,Middle_name,gender,Civil_stauts,Qualification,Date_of_birth,earth_address,relationship,trip_id,Colony_lot_No) values('" + textBox1.Text + "','" + textBox2.Text + "','"
                    + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','"+ textBox7.Text + "','" + textBox8.Text + "','" +DateTime.Parse(textBox9.Text) + "','" + textBox10.Text + "','"
                    + textBox11.Text + "','" + comboBox1.Text + "','" + comboBox2.Text + "')", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("insert success");
                clearMethod();
                con.Close();
                Form14 x = new Form14();
                x.Show();
                this.Hide();

            }

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form10_Load(object sender, EventArgs e)
        {
            house();
            trip();
        }
        private void house()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT Colony_lot_No FROM house1", con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                comboBox2.Items.Clear();
                while (sdr.Read())
                {
                    comboBox2.Items.Add(sdr["Colony_lot_No"].ToString());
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
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedCode = comboBox2.SelectedItem.ToString();
                MessageBox.Show("Selected Colony_lot_No: " + selectedCode);
            }
        }
        private void trip()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT trip_id FROM trip", con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                comboBox1.Items.Clear();
                while (sdr.Read())
                {
                    comboBox1.Items.Add(sdr["trip_id"].ToString());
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
                MessageBox.Show("Selected trip_id: " + selectedCode);
            }
        }

        private void textBox9_ValueChanged(object sender, EventArgs e)
        {


        }
    }
}
