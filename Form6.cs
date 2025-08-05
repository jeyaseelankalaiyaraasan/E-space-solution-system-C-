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
    public partial class Form6 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form6()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form5 x = new Form5();
            x.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedCode = comboBox1.SelectedItem.ToString();
                MessageBox.Show("Selected jet_unicode: " + selectedCode);
            }
            if (DialogResult.Yes == MessageBox.Show("Do you want jet_unicode__power_source details?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("select * from jet_unicode__power_source1 where jet_unicode LIKE '" + comboBox1.Text + "'", con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                if (sdr.Read())
                {
                    textBox1.Text = sdr["power_source"].ToString();
                    MessageBox.Show("EXisting jet_unicode__power_source details search sucessfull");
                }

                con.Close();
            }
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
        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from jet_unicode__power_source1 where jet_unicode ='" + comboBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing jet_unicode__power_source details deleted successfull", "jet_unicode__power_source details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("do you want to update the data?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update jet_unicode__power_source1 set power_source ='" + textBox1.Text + "' where jet_unicode='" + comboBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("update sucess");
                
                con.Close();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "" || textBox1.Text == "" )
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into jet_unicode__power_source1( jet_unicode,power_source) values('" + comboBox1.Text + "','" + textBox1.Text + "')", con);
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

        private void Form6_Load(object sender, EventArgs e)
        {
            E_jets();
        }
    }
}
