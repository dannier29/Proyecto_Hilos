using System;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Proyecto1_Hilos
{
    public partial class Form1 : Form
    {
        private int hilosActivos;
        private volatile bool cierreSolicitado;

        public Form1()
        {
            InitializeComponent();

            // Eventos de carga y redimensionamiento del formulario
            this.Load += new EventHandler(Form1_Load);
            this.Resize += new EventHandler(Form1_Resize);
        }

        // Método ejecutado al cargar el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            // Configuración inicial de los DataGridView
            ConfigureDataGridView(dataGridViewNumeros);
            ConfigureDataGridView(dataGridViewTablas);
            ConfigureDataGridView(dataGridViewFactoriales);
            ConfigureDataGridView(dataGridViewPotencias);
        }

        // Método ejecutado al redimensionar el formulario
        private void Form1_Resize(object sender, EventArgs e)
        {
            // Ajuste de la ubicación de los DataGridView al redimensionar
            AdjustDataGridViewLocation(dataGridViewNumeros);
            AdjustDataGridViewLocation(dataGridViewTablas);
            AdjustDataGridViewLocation(dataGridViewFactoriales);
            AdjustDataGridViewLocation(dataGridViewPotencias);
        }

        // Ajusta la ubicación horizontal de un DataGridView en relación al formulario
        private void AdjustDataGridViewLocation(DataGridView dgv)
        {
            dgv.Location = new Point(this.ClientSize.Width - dgv.Width - 10, dgv.Location.Y);
        }

        // Método principal para ejecutar la generación de tablas de multiplicar
        private void Ejecutar()
        {
            for (int i = 1; i <= 20; i++)
            {
                Thread.Sleep(1000); // Espera de 1 segundo
                if (cierreSolicitado)
                    return;

                Invoke((MethodInvoker)delegate
                {
                    // Actualización de datos en la interfaz gráfica mediante Invoke
                    if (i == 1)
                    {
                        dataGridViewNumeros.DataSource = CrearTablaNumeros();
                        ConfigureDataGridView(dataGridViewNumeros);
                    }
                    dataGridViewTablas.DataSource = CrearTablaMultiplicar(i);
                    ConfigureDataGridView(dataGridViewTablas);

                    TXT_Numeros.Text = i.ToString();
                    TXT_Tipo.Text = DeterminarParidad(i);
                });
            }
        }

        // Método para calcular y almacenar factoriales en un hilo separado
        private void VectorFactorial()
        {
            var factoriales = new long[10];
            for (int i = 1; i <= 20; i++)
            {
                Thread.Sleep(1000); // Espera de 1 segundo
                if (cierreSolicitado)
                    return;

                if (i % 2 != 0)
                {
                    string idHilo = Thread.CurrentThread.ManagedThreadId.ToString();
                    Invoke(new Action(() =>
                    {
                        TXT_Hilos.Text = idHilo;
                    }));

                    long factorial = 1;
                    for (int j = 1; j <= i; j++)
                    {
                        factorial *= j;
                    }
                    factoriales[(i - 1) / 2] = factorial;
                }
            }

            Invoke((MethodInvoker)delegate
            {
                // Actualización de DataGridView con los factoriales calculados
                dataGridViewFactoriales.DataSource = CrearTablaFactorial(factoriales);
                ConfigureDataGridView(dataGridViewFactoriales);
            });
        }

        // Método para calcular y almacenar potencias en un hilo separado
        private void VectorPotencias()
        {
            var potencias = new int[10];
            for (int i = 1; i <= 20; i++)
            {
                Thread.Sleep(1000); // Espera de 1 segundo
                if (cierreSolicitado)
                    return;

                if (i % 2 == 0)
                {
                    string idHilo = Thread.CurrentThread.ManagedThreadId.ToString();
                    Invoke(new Action(() =>
                    {
                        TXT_Hilos.Text = idHilo;
                    }));

                    int potencia = i * i;
                    potencias[i / 2 - 1] = potencia;
                }
            }

            Invoke((MethodInvoker)delegate
            {
                // Actualización de DataGridView con las potencias calculadas
                dataGridViewPotencias.DataSource = CrearTablaPotencias(potencias);
                ConfigureDataGridView(dataGridViewPotencias);
            });
        }

        // Método para crear una tabla de multiplicar específica
        private static DataTable CrearTablaMultiplicar(int n)
        {
            var tablaMultiplicar = new DataTable();
            tablaMultiplicar.Columns.Add("Tabla del " + n);
            for (int i = 1; i <= 10; i++)
            {
                int resultado = n * i;
                tablaMultiplicar.Rows.Add($"{n} * {i} = {resultado}");
            }
            return tablaMultiplicar;
        }

        // Método para crear una tabla con números del 1 al 20
        private static DataTable CrearTablaNumeros()
        {
            var tablaNumeros = new DataTable();
            tablaNumeros.Columns.Add("Numero");
            for (int i = 1; i <= 20; i++)
            {
                tablaNumeros.Rows.Add(i);
            }
            return tablaNumeros;
        }

        // Método para crear una tabla con factoriales calculados
        private static DataTable CrearTablaFactorial(long[] factoriales)
        {
            var tablaFactorial = new DataTable();
            tablaFactorial.Columns.Add("Factorial");
            int n = 1;
            foreach (var item in factoriales)
            {
                tablaFactorial.Rows.Add($"{n}! = {item}");
                n += 2;
            }
            return tablaFactorial;
        }

        // Método para crear una tabla con potencias calculadas
        private static DataTable CrearTablaPotencias(int[] potencias)
        {
            var tablaPotencias = new DataTable();
            tablaPotencias.Columns.Add("Potencia");
            int n = 2;
            foreach (var item in potencias)
            {
                tablaPotencias.Rows.Add($"{n} ^ 2 = {item}");
                n += 2;
            }
            return tablaPotencias;
        }

        // Determina si un número es par o impar
        private static string DeterminarParidad(int i)
        {
            return i % 2 == 0 ? "par" : "impar";
        }

        // Configura el modo de ajuste y alineación de columnas en un DataGridView
        private static void ConfigureDataGridView(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // Evento de clic en el botón "Salir" para cerrar la aplicación
        private void Btn_Salir_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.Cancel || hilosActivos == 0)
                return;

            // Mantiene el formulario disponible para Invoke mientras terminan los hilos.
            cierreSolicitado = true;
            e.Cancel = true;
        }

        private void Btn_Iniciar_Click(object sender, EventArgs e)
        {
            if (hilosActivos != 0 || cierreSolicitado)
                return;

            Btn_Iniciar.Enabled = false;
            hilosActivos = 3;

            IniciarHilo(VectorFactorial);
            IniciarHilo(VectorPotencias);
            IniciarHilo(Ejecutar);
        }

        private void IniciarHilo(ThreadStart calcular)
        {
            var hilo = new Thread(() =>
            {
                calcular();
                Invoke((MethodInvoker)AlTerminarHilo);
            });

            hilo.Start();
        }

        private void AlTerminarHilo()
        {
            hilosActivos--;
            if (hilosActivos != 0)
                return;

            if (cierreSolicitado)
                BeginInvoke((MethodInvoker)Close);
            else
                Btn_Iniciar.Enabled = true;
        }
    }
}
