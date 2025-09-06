using System;
using System.IO;
using System.Windows.Forms;

namespace FormularioDatos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string telefono = txtTelefono.Text;
            string edad = txtEdad.Text;
            string estatura = txtEstatura.Text;
            string genero = cmbGenero.Text;

            string datos = $"Nombre: {nombre}, Apellido: {apellido}, Teléfono: {telefono}, Edad: {edad}, Estatura: {estatura}, Género: {genero}";

            File.AppendAllText("datos.txt", datos + Environment.NewLine);

            MessageBox.Show("Datos guardados correctamente.");
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            cmbGenero.SelectedIndex = -1;
        }
    }
}
