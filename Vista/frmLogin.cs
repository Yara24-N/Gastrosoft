using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logica;

namespace Vista
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text)) //para que el usuario no este vacio
            {
                MessageBox.Show("Debe ingresar un usuario.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContraasena.Text))
            {
                MessageBox.Show("Debe ingresar una contraseña.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtContraasena.Focus();
                return;
            }


            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContraasena.Text.Trim();
            
             Validardatos validardatos = new Validardatos();

            if(!validardatos.Validar(usuario, contrasena))
            {
                MessageBox.Show("Usuario no encontrado","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else 
            {
           

            }
        }

        private void frmLogin_Load(object sender, EventArgs e){

            txtContraasena.UseSystemPasswordChar = true; 

            checkContra.Checked = false;

            }




        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            frmRegistro frmRegistro = new frmRegistro(this);
            frmRegistro.Show();
            this.Hide();
        }

        private void checkContra_CheckedChanged(object sender, EventArgs e)
        {
            if (checkContra.Checked)
            {

                txtContraasena.UseSystemPasswordChar = false;

            }
            else
            {
                txtContraasena.UseSystemPasswordChar= true;
            }
               
        }
    }
}
