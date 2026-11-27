
namespace Nómina_quincenal
{
    public partial class Form1 : Form
    {
        
        const int HORAS_REGULARES = 88;
        const double RECARGO_EXTRA = 1.35;
        const double INCENTIVO = 1500;
        const double AFP = 0.0287;
        const double SFS = 0.0304;

        const double AUXILIAR = 180;
        const double TECNICO = 250;
        const double SUPERVISOR = 350;
        const double GERENTE = 500;

        
        int cantidadEmpleados = 0;
        double totalBruto = 0;
        double totalDeducciones = 0;
        double totalNeto = 0;

        public Form1()
        {
            InitializeComponent();

            btnResumen.Click += btnResumen_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            rdbFijo.Checked = true;

            lblEmpleado.Text = "0";
            lblBruto.Text = "RD$ 0.00";
            lblDeducciones.Text = "RD$ 0.00";
            lblNeto.Text = "RD$ 0.00";
        }

        
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validar nombre
            if (textEmpleado.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del empleado");
                return;
            }

            // Validar contrato
            if (rdbFijo.Checked == false && rdbTemporal.Checked == false)
            {
                MessageBox.Show("Seleccione un contrato");
                return;
            }

            // Validar cargo
            if (cmbCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cargo");
                return;
            }

            // Validar horas
            int horas;

            if (int.TryParse(textHoras.Text, out horas) == false)
            {
                MessageBox.Show("Ingrese las horas correctamente");
                return;
            }

            if (horas < 1 || horas > 120)
            {
                MessageBox.Show("Las horas deben estar entre 1 y 120");
                return;
            }

            
            string nombre = textEmpleado.Text;
            string cargo = cmbCargo.Text;

            
            double tarifa = 0;

            if (cargo == "Auxiliar")
            {
                tarifa = AUXILIAR;
            }
            else if (cargo == "Técnico")
            {
                tarifa = TECNICO;
            }
            else if (cargo == "Supervisor")
            {
                tarifa = SUPERVISOR;
            }
            else if (cargo == "Gerente")
            {
                tarifa = GERENTE;
            }

            // Calcular horas regulares y extras
            int horasRegulares = horas;
            int horasExtra = 0;

            if (horas > HORAS_REGULARES)
            {
                horasRegulares = HORAS_REGULARES;
                horasExtra = horas - HORAS_REGULARES;
            }

            
            double salarioRegular = horasRegulares * tarifa;
            double salarioExtra = horasExtra * tarifa * RECARGO_EXTRA;

            
            double incentivo = 0;

            if (chkTransporte.Checked == true)
            {
                incentivo = INCENTIVO;
            }

            
            double bruto = salarioRegular + salarioExtra + incentivo;

            
            double deducciones = 0;

            if (rdbFijo.Checked == true)
            {
                deducciones = (salarioRegular + salarioExtra) * (AFP + SFS);
            }

            
            double neto = bruto - deducciones;

            // Agregar empleado a la lista
            listBox1.Items.Add(nombre + " - " + cargo + " - RD$ " + neto.ToString("N2"));

            
            cantidadEmpleados = cantidadEmpleados + 1;
            totalBruto = totalBruto + bruto;
            totalDeducciones = totalDeducciones + deducciones;
            totalNeto = totalNeto + neto;

            MessageBox.Show("Empleado registrado correctamente");

            
            textEmpleado.Clear();
            textHoras.Clear();
            cmbCargo.SelectedIndex = -1;
            chkTransporte.Checked = false;
            rdbFijo.Checked = true;
        }

        // Evento para mostrar el resumen
        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (cantidadEmpleados == 0)
            {
                MessageBox.Show("No hay empleados registrados");
            }
            else
            {
                lblEmpleado.Text = cantidadEmpleados.ToString();
                lblBruto.Text = "RD$ " + totalBruto.ToString("N2");
                lblDeducciones.Text = "RD$ " + totalDeducciones.ToString("N2");
                lblNeto.Text = "RD$ " + totalNeto.ToString("N2");
            }
        }

        // Evento para limpiar el formulario
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textEmpleado.Clear();
            textHoras.Clear();

            cmbCargo.SelectedIndex = -1;
            rdbFijo.Checked = true;
            chkTransporte.Checked = false;

            listBox1.Items.Clear();

            cantidadEmpleados = 0;
            totalBruto = 0;
            totalDeducciones = 0;
            totalNeto = 0;

            lblEmpleado.Text = "0";
            lblBruto.Text = "RD$ 0.00";
            lblDeducciones.Text = "RD$ 0.00";
            lblNeto.Text = "RD$ 0.00";

            MessageBox.Show("Formulario limpiado");
        }

        // Evento para salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
