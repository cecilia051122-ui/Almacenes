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
using Entidades;

namespace MenuPrincipal
{
    public partial class FrmUsuarios : Form
    {
        private Conexion _conexion;
        private const string ConnectionStringName = "MySQLConexion";
        private Usuario _usuarioExistente;
        public FrmUsuarios(Usuario usuario)
        {
            InitializeComponent();
            _conexion = new Conexion(ConnectionStringName);
            _usuarioExistente = usuario;
        }

        int fila = 0, columna = 0;

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow fila = DtgDatosUs.Rows[e.RowIndex];

                Usuario u = new Usuario
                {
                    Id = Convert.ToInt32(fila.Cells["Id"].Value),
                    NombreUsuario = fila.Cells["NombreUsuario"].Value.ToString(),
                    Clave = fila.Cells["Clave"].Value.ToString(),
                    Email = fila.Cells["Email"].Value.ToString()
                };

                Datos_Usuarios frmDU = new Datos_Usuarios(u);
                frmDU.ShowDialog();

                DtgDatosUs.DataSource = _conexion.Consultar("select * from usuarios;", "usuario").Tables[0];
            }
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            fila = e.RowIndex;
            columna = e.ColumnIndex;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            LblUsuario.Text = _usuarioExistente.NombreUsuario;
            productosToolStripMenuItem.Enabled = false;
            usuarioToolStripMenuItem.Enabled = false;
            salirToolStripMenuItem.Enabled = true;
            foreach (var permiso in _usuarioExistente.Permisos)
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
            DtgDatosUs.DataSource = _conexion.Consultar("select * from usuarios", "usuarios").Tables[0];
            DtgDatosUs.AutoResizeColumns();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if(DtgDatosUs.CurrentRow != null)
            {
                int id = Convert.ToInt32(DtgDatosUs.CurrentRow.Cells["Id"].Value);
                string nombre = DtgDatosUs.CurrentRow.Cells["NombreUsuario"].Value.ToString();

                if(id == _usuarioExistente.Id)
                {
                    MessageBox.Show("No se puede eliminar el usuario presente");
                    return;
                }

                DialogResult rs = MessageBox.Show(
                $"¿Eliminar el usuario'{nombre}'?","",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );
                
                if(rs == DialogResult.Yes)
                {
                    _conexion.Comando($"delete from usuarios where Id = {id}");
                    MessageBox.Show("Se elimino correctamente el usuario");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un usuario para eliminar");
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            Datos_Usuarios du = new Datos_Usuarios();
            du.Show();
        }
    }
}
