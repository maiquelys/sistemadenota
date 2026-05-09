using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace sistemadenota
{
    // form principal

    public partial class Form1 : Form
    {
        private string[] nombres = new string[5];
        private double[] notas = new double[5];
        private int contador = 0;
        private string connectionString = "Server=localhost;Database=Clasificador;Integrated Security=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
            cboAccion.SelectedIndex = 0;

        }
        //conexion de BS
        private void GuardarEnBD(string estudiante, int nota, string letra, string estado, string beca)

        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                // insertar registro en tabla
                string query = "INSERT INTO Notas (Estudiante, Nota, Letra, Estado, Beca) VALUES (@Estudiante, @Nota, @Letra, @Estado, @Beca)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // parametros 
                    cmd.Parameters.AddWithValue("@Estudiante", estudiante);
                    cmd.Parameters.AddWithValue("@Nota", nota);
                    cmd.Parameters.AddWithValue("@Letra", letra);
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.Parameters.AddWithValue("@Beca", beca);
                    cmd.ExecuteNonQuery();
                }
            }

        }
        
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //if --> (a-f) valida y clasifica nota
            if (contador >= 5)
            {
                MessageBox.Show("Ya se registraron 5 estudiantes. Usa 'Limpiar todo' para reiniciar.",
       "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingresa el nombre del estudiante.",
      "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtNota.Text, out double nota))
            {
                MessageBox.Show("La nota debe ser un número válido.",
       "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (nota < 0 || nota > 100)
            {
                MessageBox.Show("La nota debe estar entre 0 y 100.",
                    "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }
            nombres[contador] = nombre;
            notas[contador] = nota;
            contador++;

            string letraBD;
            if (nota >= 90) letraBD = "A - Excelente";
            else if (nota >= 80) letraBD = "B - Muy Vueno";
            else if (nota >= 70) letraBD = "C - Bueno";
            else if (nota >= 60) letraBD = "D - Suficiente";
            else letraBD = "F - Reprobado";

            //actualiza el bar
            progressBar1.Value = contador;

            //confirma
            lblResultado.Text = $"✅ {nombre} registrado con nota {nota}.";
            lblResultado.ForeColor = Color.DarkGreen;

            txtNombre.Clear();
            txtNota.Clear();
            txtNombre.Clear();
        }

        private void btnEjecutar_Click(object sender, EventArgs e)
        {
            //switch
            switch (cboAccion.SelectedIndex)
            {
                case 0: //ingresar nota
                    txtNombre.Focus();
                    lblResultado.Text = "Ingresa el nombre y la nota, luego presiona Agregar.";
                    lblResultado.ForeColor = Color.DarkBlue;
                    break;

                case 1: // ver reporte
                    lstNotas.Items.Clear();
                    if (contador == 0)
                    {
                        lblResultado.Text = "No hay estudiantes registrados.";
                        lblResultado.ForeColor = Color.Red;
                        break;
                    }
                    // for --> recorre los estudiantes y agrega al ListBox
                    for (int i = 0; i < contador; i++)
                    {
                        // if --> clasifica la nota en por letra
                        string letra;
                        if (notas[i] >= 90) letra = "A - Excelente";
                        else if (notas[i] >= 80) letra = "B - Muy Bueno";
                        else if (notas[i] >= 70) letra = "C - Bueno";
                        else if (notas[i] >= 60) letra = "D - Suficiente";
                        else letra = "F - Reprobado";

                        string estado = notas[i] >= 70 ? "APROBADO ✅" : "REPROBADO ❌";
                        lstNotas.Items.Add($"{nombres[i],-20} Nota: {notas[i],5}  {letra,-15}  {estado}");
                    }
                    lblResultado.Text = $"Reporte generado: {contador} estudiante(s).";
                    lblResultado.ForeColor = Color.DarkBlue;
                    break;

                case 2: // estadísticas
                    if (contador == 0)
                    {
                        lblResultado.Text = "No hay estudiantes registrados.";
                        lblResultado.ForeColor = Color.Red;
                        break;
                    }
                    // for --> calcula máximo, mínimo y promedio
                    double max = notas[0];
                    double min = notas[0];
                    double suma = 0;
                    for (int i = 0; i < contador; i++)
                    {
                        if (notas[i] > max) max = notas[i];
                        if (notas[i] < min) min = notas[i];
                        suma += notas[i];
                    }
                    double promedio = suma / contador;
                    lblEstadisticas.Text = $"Máximo: {max}  |  Mínimo: {min}  |  Promedio: {promedio:F2}  |  Estudiantes: {contador}/5";
                    lblResultado.Text = "Estadísticas calculadas.";
                    lblResultado.ForeColor = Color.DarkBlue;
                    break;

                case 3: // limpiar todo
                    nombres = new string[5];
                    notas = new double[5];
                    contador = 0;
                    lstNotas.Items.Clear();
                    progressBar1.Value = 0;
                    lblResultado.Text = "Sistema limpiado.";
                    lblResultado.ForeColor = Color.DarkBlue;
                    lblEstadisticas.Text = "Estadísticas:";
                    txtNombre.Clear();
                    txtNota.Clear();
                    break;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void grpAcciones_Enter(object sender, EventArgs e)
        {

        }

        private void cboAccion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstNotas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNota_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }

        private void grpIngreso_Enter(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void lblEstadisticas_Click(object sender, EventArgs e)
        {

        }
    }
}

