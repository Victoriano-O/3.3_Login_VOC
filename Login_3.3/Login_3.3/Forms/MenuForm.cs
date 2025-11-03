using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Login_3._3.Forms
{
    public partial class MenuForm : Form
    {
        string connectionString = "server=localhost;database=Login;user=root;password=Root6033;";
        public MenuForm()
        {
            InitializeComponent();
        }

        private void MenuForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void MenuForm_Load(object sender, EventArgs e)
        {
            this.FormClosed += MenuForm_FormClosed;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            EstilizarBotones();
            EstilizarGrid();
        }
        private void EstilizarBotones()
        {
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.BackColor = Color.FromArgb(50, 150, 250);
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI Semibold", 10);
                btn.Cursor = Cursors.Hand;
                btn.Height = 30;
                btn.Width = 120;
            }
        }
        private void EstilizarGrid()
        {
            dgvUsuarios.BackgroundColor = Color.FromArgb(40, 40, 40);
            dgvUsuarios.ForeColor = Color.White;
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUsuarios.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 130, 180);
            dgvUsuarios.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string usuarioBuscar = txtBuscar.Text.Trim();

            if (usuarioBuscar == "")
            {
                MessageBox.Show("Por favor ingresa un nombre de usuario para buscar");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id, firstname, lastname, email, usuario FROM usuarios WHERE usuario LIKE @usuario";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@usuario", usuarioBuscar);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvUsuarios.DataSource = table;

                    MessageBox.Show("Usuario encontrado exitosamente");
                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontró ningún usuario con ese nombre");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar usuario: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarUsuarioForm addForm = new AgregarUsuarioForm();
            addForm.ShowDialog();
        }
    }
}
