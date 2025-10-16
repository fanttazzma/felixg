using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.MySqlClient;
using System.Drawing.Text;

namespace felixg
{
    public partial class Form1 : Form
    {
        string conexionSQL = "Server=localhost;Port=3306;Database=test;Uid=root;pwd=";
        public Form1()
        {
            InitializeComponent();
            tbNombres.TextChanged += validarNombre;
            tbApellidos.TextChanged += validarApellidos;
            tbEstatura.TextChanged += validarEstatura;
            tbEdad.TextChanged += validarEdad;
            tbTelefono.Leave += validarTelefono;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void InsertarRegistro(string nombre, string apellidos, int edad, decimal estatura, string telefono, string genero)
        {
            using (MySqlConnection conection = new MySqlConnection(conexionSQL))
            {
                conection.Open();
                string query = "INSERT INTO registro (nombre, apellidos,telefono,estatura,edad,genero) " +
                    "VALUES (@nombre, @apellidos,@telefono, @estatura, @edad, @genero)";
                using (MySqlCommand command = new MySqlCommand(query, conection))
                {
                    command.Parameters.AddWithValue("@nombre", nombre);
                    command.Parameters.AddWithValue("@apellidos", apellidos);
                    command.Parameters.AddWithValue("@telefono", telefono);
                    command.Parameters.AddWithValue("@estatura", estatura);
                    command.Parameters.AddWithValue("@edad", edad);
                    command.Parameters.AddWithValue("@genero", genero);

                    command.ExecuteNonQuery();
                }
                conection.Close();
            }
        }
        private void validarNombre(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos para el nombre", "Error Nombre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }
        }
        private bool EsTextoValido(string texto)
        {

            return Regex.IsMatch(texto, @"^[a-zA-Z\s]+$");
        }
        private void validarApellidos(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos para el apellidos", "Error Apellido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }
        }
        private bool EstaturaValida(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out _);
            //return false;
        }
        private bool EdadValida(string valor)
        {
            int resultado;
            return int.TryParse(valor, out _);
            //return false;
        }
        private void validarEstatura(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if (!EstaturaValida(textbox.Text))
            {
                MessageBox.Show("Ingrese un valor decimal valido para la estatura", "ErrorEstatura", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                //textbox.Clear();
            }
        }
        private void validarEdad(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if (!EdadValida(textbox.Text))
            {
                MessageBox.Show("Ingrese un valor entero valido para la edad",
                "Error Edad", MessageBoxButtons.YesNo,
               MessageBoxIcon.Error);
                //textbox.Clear();
            }
        }
        private void validarTelefono(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if (textbox.Text.Length == 10 && EsEnteroValido10Digitos
            (textbox.Text))
            {
                textbox.BackColor = Color.Green;
            }
            else
            {
                textbox.BackColor = Color.Red;
                MessageBox.Show("Ingrese un telefono de 10 digitos", "Error telefono",
               MessageBoxButtons.OK, MessageBoxIcon.Error);
                //textbox.Clear();
            }
        }
        private bool EsEnteroValido10Digitos(string valor)
        {
            //long resultado;
            //return long.TryParse(valor, out resultado) && valor.Length ==  10;
            return valor.Length == 10 && valor.All(char.IsDigit) &&
           long.TryParse(valor, out _);
            //string formato = @"^\d{10}$";
            //return Regex.IsMatch(valor, formato);
        }

        private void btGuardar_Click(object sender, EventArgs e)
        {
            //Obtener los datos de los textbox
            string nombres = tbNombres.Text;
            string apellidos = tbApellidos.Text;
            string tel = tbTelefono.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string genero = "";
            if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            if (!string.IsNullOrEmpty(tbApellidos.Text) && !
             string.IsNullOrEmpty(tbNombres.Text) &&
             !string.IsNullOrEmpty(tbEdad.Text) && !string.IsNullOrEmpty
             (tbEstatura.Text)
             && !string.IsNullOrEmpty(tbTelefono.Text))
            {
                string datos = $"Nombre : {nombres}\r\nApellidos : {apellidos} \r\nEstatura: +" + $"{estatura}\r\nTelefono : {tel}\r\nEdad : {edad}\r\nGenero: {genero}";
                //MessageBox.Show(datos,"Información de Registro",MessageBoxButtons.OK,MessageBoxIcon.Information);
                //string ruta = "C:/Users/Gabriel/Downloads/ 3ODatosAgosto2025.txt";
                //string ruta = "C:\\Users\\Gabriel\\Downloads\\3ODatosAgosto2025.txt";
                string ruta = @"C:\Users\fantt\Downloads\3ODatosAgosto2025.txt";

                bool archivoExiste = File.Exists(ruta);
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoExiste)
                    {
                        writer.WriteLine();
                        InsertarRegistro(nombres, apellidos, int.Parse(edad), decimal.Parse(estatura), tel, genero);
                        MessageBox.Show("Datos ingresados correctamente");
                    }
                    writer.WriteLine(datos);
                }
                MessageBox.Show(datos, "Información de Registro",
               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ingrese valores a los textBox", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombres.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }
    }
}
