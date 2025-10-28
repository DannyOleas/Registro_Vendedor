using System.Text.RegularExpressions;
namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btngrabarcliente_Click(object sender, EventArgs e)
        {
            if (validarDatosCliente())
            {
                MessageBox.Show($"Estudiante {txtnombres.Text} grabado exitosamente.", "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool validarDatosCliente()
        {
            if (!Validadores.ValidarCedula(txtcedula.Text))
            {
                MessageBox.Show("La cédula ingresada no es válida.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtcedula.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtnombres.Text))
            {
                MessageBox.Show("Ingrese por favor los nombres.", "Campo Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtnombres.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtdireccion.Text))
            {
                MessageBox.Show("Ingrese por favor la dirección.", "Campo Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtdireccion.Focus();
                return false;
            }
            if (txttelefono.Text.Length != 10 || !txttelefono.Text.All(char.IsDigit))
            {
                MessageBox.Show("Ingrese un número de teléfono válido (10 dígitos, solo números).", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txttelefono.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtmail.Text) || !txtmail.Text.Contains("@") || !txtmail.Text.Contains("."))
            {
                MessageBox.Show("Ingrese un formato de email válido.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtmail.Focus();
                return false;
            }
            return true;
        }

        private void txtCedula_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string cedula = txtcedula.Text;

            if (!Validadores.ValidarCedula(cedula))
            {
                errorProvider1.SetError(txtcedula, "La cédula ingresada no es válida.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtcedula, "");
                e.Cancel = false;
            }
        }

        private void txtnombres_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool esValido = txtnombres.Text.Length > 0 && txtnombres.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));

            if (!esValido)
            {
                errorProvider1.SetError(txtnombres, "El nombre solo debe contener letras y espacios.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtnombres, "");
                e.Cancel = false;
            }
        }

        private void txtdireccion_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string direccion = txtdireccion.Text;

            bool noVacio = !string.IsNullOrWhiteSpace(direccion);

            bool tieneLetra = direccion.Any(char.IsLetter);

            bool tieneNumero = direccion.Any(char.IsDigit);

            if (!noVacio || !tieneLetra || !tieneNumero)
            {
                errorProvider1.SetError(txtdireccion, "Ingrese una dirección válida (ej: Calle Falsa 123).");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtdireccion, "");
                e.Cancel = false;
            }
        }

        private void txttelefono_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string telefono = txttelefono.Text;

            string[] prefijosValidos = { "09", "02", "04", "07", "03", "05", "06" };

            bool formatoCorrecto = telefono.Length == 10 && telefono.All(char.IsDigit);

            bool prefijoValido = formatoCorrecto && prefijosValidos.Any(p => telefono.StartsWith(p));

            if (!prefijoValido)
            {
                errorProvider1.SetError(txttelefono, "Ingrese un número de teléfono válido (10 dígitos, ej: 09... o 04...).");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txttelefono, "");
                e.Cancel = false;
            }
        }

        private void txtmail_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string patronEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrWhiteSpace(txtmail.Text) || !Regex.IsMatch(txtmail.Text, patronEmail))
            {
                errorProvider1.SetError(txtmail, "Ingrese un formato de email válido (ej: usuario@dominio.com).");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtmail, "");
                e.Cancel = false;
            }
        }
    }
}