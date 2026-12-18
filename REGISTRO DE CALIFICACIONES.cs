namespace RegistroDeCalificaciones
{
    public partial class Form1 : Form
    {
        private int estudiantes = 0;
        private int aprobados = 0;
        private int reprobados = 0;
        private decimal sumaPromedios = 0m;
        private decimal promedioMayor = 0m;

        public Form1()
        {
            InitializeComponent();
            errorProvider1 = new ErrorProvider(components);
            errorProvider1.ContainerControl = this;
        }

        private void ca_Enter(object sender, EventArgs e)
        {
        }

        private void btnRegistar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out decimal nota1, out decimal nota2, out decimal nota3))
                return;

            decimal promedio = (nota1 + nota2 + nota3) / 3m;
            bool aprobo = promedio >= 70m;

            lblpromedio.Text = "Promedio: " + promedio.ToString("F2");
            lblestado.Text = aprobo ? "Estado: Aprobado" : "Estado: Reprobado";

            estudiantes++;
            sumaPromedios += promedio;

            if (aprobo)
                aprobados++;
            else
                reprobados++;

            if (estudiantes == 1 || promedio > promedioMayor)
                promedioMayor = promedio;

            ActualizarEstadisticas();
            btnRegistar.Enabled = false;

            if (!aprobo)
            {
                MessageBox.Show("El promedio es menor de 70.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnnNuevo_Click(object sender, EventArgs e)
        {
            txtmatricula.Clear();
            txtNombre.Clear();
            txtnota1.Clear();
            txtnota2.Clear();
            txtnota3.Clear();

            errorProvider1.Clear();
            lblpromedio.Text = "Promedio:";
            lblestado.Text = "Estado:";
            btnRegistar.Enabled = true;

            ActualizarEstadisticas();
            txtmatricula.Focus();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }

        private void ActualizarEstadisticas()
        {
            lblAprobados.Text = "Aprobados: " + aprobados;
            lblReprobados.Text = "Reprobados: " + reprobados;
            lblpromediocurso.Text = estudiantes == 0
                ? "Promedio del curso: 0.00"
                : "Promedio del curso: " + (sumaPromedios / estudiantes).ToString("F2");
            lblMayor.Text = "Promedio mayor: " + promedioMayor.ToString("F2");
        }

        private bool TryLeerNota(TextBox campo, out decimal nota)
        {
            string texto = campo.Text.Trim().Replace(',', '.');

            bool esNumero = decimal.TryParse(
                texto,
                System.Globalization.NumberStyles.AllowLeadingSign |
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture,
                out nota
            );

            return esNumero && nota >= 0 && nota <= 100;
        }

        private bool ValidarCampos(
            out decimal nota1,
            out decimal nota2,
            out decimal nota3)
        {
            nota1 = nota2 = nota3 = 0;
            errorProvider1.Clear();
            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtmatricula.Text))
            {
                errorProvider1.SetError(txtmatricula, "La matrícula es obligatoria.");
                valido = false;
            }

            string nombre = txtNombre.Text.Trim();

            if (nombre.Length == 0 ||
                !nombre.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                errorProvider1.SetError(txtNombre, "Escriba un nombre válido.");
                valido = false;
            }

            if (!TryLeerNota(txtnota1, out nota1))
            {
                errorProvider1.SetError(txtnota1, "Ingrese un número entre 0 y 100.");
                valido = false;
            }

            if (!TryLeerNota(txtnota2, out nota2))
            {
                errorProvider1.SetError(txtnota2, "Ingrese un número entre 0 y 100.");
                valido = false;
            }

            if (!TryLeerNota(txtnota3, out nota3))
            {
                errorProvider1.SetError(txtnota3, "Ingrese un número entre 0 y 100.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return valido;
        }
    }
}
