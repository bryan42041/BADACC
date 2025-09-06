namespace FormularioDatos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtEstatura;
        private System.Windows.Forms.ComboBox cmbGenero;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Label lblEstatura;
        private System.Windows.Forms.Label lblGenero;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtEstatura = new System.Windows.Forms.TextBox();
            this.cmbGenero = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.lblEstatura = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Labels y TextBoxes
            // 
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Location = new System.Drawing.Point(20, 20);
            this.txtNombre.Location = new System.Drawing.Point(100, 20);

            this.lblApellido.Text = "Apellido:";
            this.lblApellido.Location = new System.Drawing.Point(20, 60);
            this.txtApellido.Location = new System.Drawing.Point(100, 60);

            this.lblTelefono.Text = "Teléfono:";
            this.lblTelefono.Location = new System.Drawing.Point(20, 100);
            this.txtTelefono.Location = new System.Drawing.Point(100, 100);

            this.lblEdad.Text = "Edad:";
            this.lblEdad.Location = new System.Drawing.Point(20, 140);
            this.txtEdad.Location = new System.Drawing.Point(100, 140);

            this.lblEstatura.Text = "Estatura:";
            this.lblEstatura.Location = new System.Drawing.Point(20, 180);
            this.txtEstatura.Location = new System.Drawing.Point(100, 180);

            this.lblGenero.Text = "Género:";
            this.lblGenero.Location = new System.Drawing.Point(20, 220);
            this.cmbGenero.Location = new System.Drawing.Point(100, 220);
            this.cmbGenero.Items.AddRange(new object[] { "Masculino", "Femenino", "Otro" });

            // 
            // Botones
            // 
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(50, 270);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.Location = new System.Drawing.Point(180, 270);
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(350, 350);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.lblEstatura);
            this.Controls.Add(this.txtEstatura);
            this.Controls.Add(this.lblGenero);
            this.Controls.Add(this.cmbGenero);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnBorrar);
            this.Text = "Formulario de Datos";
            this.ResumeLayout(false);
        }
    }
}
