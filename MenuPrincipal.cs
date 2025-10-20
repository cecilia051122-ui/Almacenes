using Entidades;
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
using AlmacenesApp;
using MenuPrincipal;

namespace AlmacenesApp
{
    public partial class MenuPrincipal : Form
    {
        private Usuario _usuario;
        public MenuPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            LblUsuario.Text = _usuario.NombreUsuario;
            productosToolStripMenuItem.Enabled = false;
            usuarioToolStripMenuItem.Enabled = false;
            salirToolStripMenuItem.Enabled = true;
            foreach (var permiso in _usuario.Permisos)
            {
                if (permiso.NombreModulo.Equals("productos", StringComparison.OrdinalIgnoreCase))
                {
                    productosToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
                }
                else if (permiso.NombreModulo.Equals("usuarios", StringComparison.OrdinalIgnoreCase))
                {
                    usuarioToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
                }

            }
        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsuarios f = new FrmUsuarios(_usuario);
            f.Show();
            this.Hide();
        }
    }
}
