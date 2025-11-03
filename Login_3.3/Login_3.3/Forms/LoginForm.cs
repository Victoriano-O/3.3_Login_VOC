using Login_3._3.Forms;
using MySql.Data.MySqlClient;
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
using Login_3._3.Security;
using Login_3._3.Data;



namespace Login_3._3
{
    
    public partial class LoginForm : Form
    {
        string connectionString = "server=localhost;database=Login;user=root;password=Root6033;";
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            EstilizarBotones();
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show("Por favor, ingresa usuario y contraseña");
                return;
            }

            var repo = new UserRepository();
            var (storedHash, storedSalt) = repo.GetHashAndSaltByUsername(usuario);

            if (storedHash == null)
            {
                MessageBox.Show("Usuario no encontrado ❌");
                return;
            }

            bool ok = PasswordHasher.VerifyPassword(contrasena, storedHash, storedSalt);
            if (ok)
            {
                MessageBox.Show("Inicio de sesión exitoso 🎉");
                this.Hide();
                new MenuForm().Show();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta");
            }
        }
    }
}
