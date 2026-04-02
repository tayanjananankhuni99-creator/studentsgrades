using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentGrades
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        GradesDB db = new GradesDB();
        private void Dashboard_Load(object sender, EventArgs e)
        {
            DgGrades.CellClick += new DataGridViewCellEventHandler(DgGrades_CellClick);
            viewLoad();
        }

        private void viewLoad()
        {
            string query = "SELECT * FROM students";
            using (MySqlDataAdapter users = new MySqlDataAdapter(query, db.Conn))
            {
                DataTable dt = new DataTable();
                users.Fill(dt);
                DgGrades.DataSource = dt;
            }
        }

        private void DgGrades_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DgGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Clicked = DgGrades.Rows[e.RowIndex];
                txtEmail.Text = Clicked.Cells["email"].Value.ToString();
                txtFname.Text = Clicked.Cells["Fname"].Value.ToString();
                txtLname.Text = Clicked.Cells["Lname"].Value.ToString();
            }
        }

        private void BtnUpdates_Click(object sender, EventArgs e)
        {
            string updating = "UPDATE students set Fname=@dzina,Lname=@Makolo WHERE email=@email";
            using (MySqlCommand waliko = new MySqlCommand(updating, db.Conn))
            {
                db.OpenConn();
                waliko.Parameters.AddWithValue("@dzina", txtFname.Text);
                waliko.Parameters.AddWithValue("@Makolo", txtLname.Text);
                waliko.Parameters.AddWithValue("@email",txtEmail.Text);
                int tione = waliko.ExecuteNonQuery(); // returns value as 1 
                if (tione > 0) {
                    MessageBox.Show("zatheka mn");
                    viewLoad();
                }
                else
                {
                    MessageBox.Show("Mwapalatu apa");
                }
            }
        }
    }
}
