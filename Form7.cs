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
    public partial class Form7 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form7()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 x = new Form2();
            x.Show();
            this.Hide();
        }
        public void gridviewUpdate()
        {
            string select = "SELECT * from trip";
            SqlDataAdapter di = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            di.Fill(ds, "trip");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "trip";
        }

        private void button5_Click(object sender, EventArgs e)
        {
                        if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into trip( trip_id,return_date,jet_unicode,launch_date) values('" + textBox1.Text + "','" + DateTime.Parse(textBox2.Text) + "','"
                    + textBox3.Text + "','" + DateTime.Parse(textBox4.Text) + "')", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("insert success");
                clearMethod();
                gridviewUpdate();
                con.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
              if (DialogResult.Yes == MessageBox.Show("do you want to update the data?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update trip set jet_unicode ='" + textBox3.Text + "', return_date= '" + DateTime.Parse(textBox2.Text) + "', launch_date= '" + DateTime.Parse(textBox4.Text)
                    + "' where trip_id='" + textBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("update sucess");
                gridviewUpdate();
                clearMethod();
                con.Close();

            }
        }
        public void clearMethod()
        {
            textBox1.Clear();
            
           
            
            
        }
        private void button3_Click(object sender, EventArgs e)
        {
             clearMethod();
            MessageBox.Show("Data also clear");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select * from trip where trip_id LIKE '" + textBox1.Text + "'", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                textBox2.Text = sdr["return_date"].ToString();
                textBox3.Text = sdr["jet_unicode"].ToString();
                textBox4.Text = sdr["launch_date"].ToString();
                MessageBox.Show("EXisting trip details search sucessfull");
            }
            else
            {
                MessageBox.Show("data not found");
            }
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
             if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from trip where trip_id='" + textBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing trip details deleted successfull", "trip details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                clearMethod();
                gridviewUpdate();
                con.Close();
            }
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
                textBox3.Items.Clear();
                while (sdr.Read())
                {
                    textBox3.Items.Add(sdr["jet_unicode"].ToString());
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

        private void textBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (textBox3.SelectedItem != null)
            {
                string selectedCode = textBox3.SelectedItem.ToString();
                MessageBox.Show("Selected jet_unicode: " + selectedCode);



            }
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            E_jets();
        }

    }
}
