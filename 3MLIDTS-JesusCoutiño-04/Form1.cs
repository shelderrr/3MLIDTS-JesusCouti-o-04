using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; //Para acceder a archivos

namespace _3MLIDTS_JesusCoutiño_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string numero = txtNumero.Text;
            string estatura = txtEstatura.Text;
            string edad = txtEdad.Text;
            string genero = "";
            if (rbMasculino.Checked)
                genero = "Hombre";
            else if (rbFemenino.Checked)
                genero = "Mujer";
            if (!string.IsNullOrEmpty(txtApellido.Text) || !string.IsNullOrEmpty(txtNumero.Text) || !string.IsNullOrEmpty(txtEdad.Text) || !string.IsNullOrEmpty(txtEstatura.Text) || !string.IsNullOrEmpty(txtNombre.Text))
            {
                string datos = $"Nombres: {nombre}\r\nApellidos: {apellido}\r\nTeléfono: {numero}\r\nEstatura: {estatura}\r\n" +
                    $"Edad: {edad}\r\nGénero: {genero}";
                MessageBox.Show(datos, "Información de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //Establecer ruta para guardar los datos
                string ruta = "C://Users//jrobe//Documents/practica.txt";
                //Validar si exite la ruta
                bool ValidarRuta = File.Exists(ruta);

                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (ValidarRuta)
                        writer.WriteLine();
                    writer.WriteLine(datos);
                }
            }
            else
                MessageBox.Show("Ingrese los valores solicitados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtApellido.Clear();
            txtNombre.Clear();
            txtEdad.Clear();
            txtNumero.Clear();
            txtEstatura.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }
    }
}
