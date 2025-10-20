using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccesoDatos;
using Entidades;

namespace AlmacenesApp
{
    public partial class Datos_Usuarios : Form
    {
        private Conexion _conexion;
        private const string ConnectionStringName = "MySQLConexion";
        private Usuario _usuarioExistente;
        public Datos_Usuarios()
        {
            InitializeComponent();
            _conexion = new Conexion(ConnectionStringName);
        }

        public Datos_Usuarios(Usuario us) : this()
        {
            _usuarioExistente = us;
            TxtUsuario.Text = us.NombreUsuario;
            TxtClave.Text = us.Clave;
            TxtEmail.Text = us.Email;
        }

        private void Datos_Usuarios_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TxtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtClave_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string pet;
            if (_usuarioExistente == null)
            {
                pet = $"insert into usuarios (NombreUsuario, Clave, Email) " +
                    $"Values ('{TxtUsuario.Text}','{TxtClave.Text}','{TxtEmail.Text}')";
                _conexion.Comando(pet);
            }
            else
            {
                pet = $"update usuarios set NombreUsuario = '{TxtUsuario.Text}',Clave = '{TxtClave}'," +
                    $"Email = '{TxtEmail}' where Id = {_usuarioExistente.Id}";
            }
            
            Close();
        }
    }
}
