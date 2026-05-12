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

namespace A13
{
    public partial class Form1 : Form
    {
        SqlConnection konekcija = new SqlConnection
            (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\A13.mdf;Integrated Security=True");
        DataTable dt = new DataTable();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            OsveziProducente();
        }
        void OsveziProducente()
        {
            dt.Clear();
            SqlDataAdapter adapter = new SqlDataAdapter
                ("SELECT * FROM Producent", konekcija);
            try
            {
                adapter.Fill(dt);
                listBox1.Items.Clear();
                foreach (DataRow red in dt.Rows)
                {
                    listBox1.Items.Add(
                        String.Format("{0,-5} {1,-50} {2,-50}",
                        red[0].ToString(),
                        red[1].ToString(),
                        red[2].ToString()
                        ));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                adapter.Dispose();
                konekcija.Close();
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                textBox1.Text =
                    dt.Rows[listBox1.SelectedIndex][0].ToString();
                textBox2.Text =
                    dt.Rows[listBox1.SelectedIndex][1].ToString();
                textBox3.Text =
                    dt.Rows[listBox1.SelectedIndex][2].ToString();
            }
        }

        private void toolStripButtonIzmeni_Click(object sender, EventArgs e)
        {
            if(textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Niste uneli sve podatke.");
                return;
            }
            try
            {
                string upit = 
                    "UPDATE Producent " +
                    "SET Ime=@pime, Email=@pmail " +
                    "WHERE ProducentId=@pid";
                SqlCommand komanda = new SqlCommand(upit, konekcija);
                komanda.Parameters.AddWithValue("@pime", textBox2.Text);
                komanda.Parameters.AddWithValue("@pmail", textBox3.Text);
                komanda.Parameters.AddWithValue("@pid", textBox1.Text);
                konekcija.Open();
                komanda.ExecuteNonQuery();
                MessageBox.Show("Podaci su uspešno izmenjeni.");
                OsveziProducente();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                konekcija.Close();
            }
        }

        private void toolStripButtonOAplikaciji_Click(object sender, EventArgs e)
        {
            OAplikaciji forma = new OAplikaciji();
            forma.ShowDialog();
        }
    }
}
