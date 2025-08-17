using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vistas.Formularios
{
    public partial class frmMantenimientoZapatos : Form
    {
        public frmMantenimientoZapatos()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void frmMantenimientoZapatos_Load(object sender, EventArgs e)
        {
            cargarEspecialidad();
            cargarZapatos();
        }
        private void cargarZapatos()
        {
            dgvRegistrarProductosAlmacen.DataSource = null;
            dgvRegistrarProductosAlmacen.DataSource = Zapato.cargarZapatos();

            dgvActualizarProductosAlmacen.DataSource = null;
            dgvRegistrarProductosAlmacen.DataSource = Zapato.cargarZapatos();
        }
        private void cargarEspecialidad()
        {
            cbRegistrarCategoria.DataSource = null;
            cbRegistrarCategoria.DataSource = Categorias.cargarCategoria();
            cbRegistrarCategoria.DisplayMember = "Nombre";
            cbRegistrarCategoria.ValueMember = "Id";
            
            cbRegistrarCategoria.SelectedIndex = -1;

            cbActualizarCategoria.DataSource = null;
            cbActualizarCategoria.DataSource = Categorias.cargarCategoria();
            cbActualizarCategoria.DisplayMember = "Nombre";
            cbActualizarCategoria.ValueMember = "Id";
            cbActualizarCategoria.SelectedIndex = -1;

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Zapato zap = new Zapato();
                zap.Nombre = txtRegistrarNombreZapato.Text;
                zap.Precio = double.Parse(txtRegistrarPrecio.Text);
                zap.FechaCreacion = dtpRegistrarFechaIngreso.Value;
                zap.IdCategoria = Convert.ToInt32(cbRegistrarCategoria.SelectedValue);
                zap.ImagenURL = "";
                zap.insertarZapatos();
                cargarZapatos();
                MessageBox.Show("Excelente datos registrados", "Datos correctos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error"+ex,"Error de informacion",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Zapato zapatoEliminar = new Zapato();
            int id = int.Parse(dgvRegistrarProductosAlmacen.CurrentRow.Cells[0].Value.ToString());
            string registroAEliminar = dgvRegistrarProductosAlmacen.CurrentRow.Cells[0].Value.ToString();
            DialogResult respuesta = MessageBox.Show("¿Quieres elimianr este registro?\n" + registroAEliminar, "Advertencia eliminaras un registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                if (zapatoEliminar.EliminarZapato(id)==true)
                {
                    MessageBox.Show("Registro eliminado\n" + registroAEliminar, "Eliminando", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarZapatos();
                }
            }
            else
            {
                MessageBox.Show("Registro no eliminado", "seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
