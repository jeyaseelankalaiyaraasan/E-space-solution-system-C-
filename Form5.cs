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
    public partial class Form5 : Form
    {
          SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form5()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form6 x = new Form6();
            x.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form2 x = new Form2();
            x.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "")
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into E_Jet2( jet_unicode,e_jet_type,passengers_seats,weight,nuclear_engine_power,made_year) values('" + textBox1.Text + "','" + textBox2.Text + "','"
                    + textBox3.Text + "','" + textBox4.Text+"' ,'" +textBox5.Text + "','" + textBox6.Text+ "')", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("insert success");
                clearMethod();
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from E_Jet2 where jet_unicode='" + textBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing E_Jet details deleted successfull", "E_Jet details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                clearMethod();                
                con.Close();
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select * from E_Jet2 where jet_unicode LIKE '" + textBox1.Text + "'", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                textBox2.Text = sdr["e_jet_type"].ToString();
                textBox3.Text = sdr["passengers_seats"].ToString();
                textBox4.Text = sdr["weight"].ToString();
                textBox5.Text = sdr["nuclear_engine_power"].ToString();
                textBox6.Text = sdr["made_year"].ToString();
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
            if (DialogResult.Yes == MessageBox.Show("do you want to update the data?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update E_Jet2 set passengers_seats='" + textBox3.Text + "', e_jet_type= '" + textBox2.Text + "', weight= '" + textBox4.Text + "',nuclear_engine_power ='" + textBox5.Text + "',made_year = '" + textBox6.Text
                    + "' where jet_unicode='" + textBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("update sucess");
                clearMethod();
                con.Close();
            }
        }
        public void clearMethod()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            clearMethod();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
