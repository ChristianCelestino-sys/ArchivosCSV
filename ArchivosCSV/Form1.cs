namespace ArchivosCSV
{
    public partial class Form1 : Form
    {
        string rutaArchivo = "datos.csv";
        public Form1()
        {
            InitializeComponent();
            InicializarArchivo();
            CargarCSV();
        }

        private void InicializarArchivo()
        {
            if (!File.Exists(rutaArchivo))
            {
                File.WriteAllText(rutaArchivo, "ID,Nombre,Edad\n");
            }
        }

        private void CargarCSV()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            string[] lineas = File.ReadAllLines(rutaArchivo);

            if (lineas.Length > 0)
            {
                string[] columnas = lineas[0].Split(',');

                foreach (string col in columnas)
                {
                    dataGridView1.Columns.Add(col, col);
                }

                for (int i = 1; i < lineas.Length; i++)
                {
                    string[] fila = lineas[i].Split(',');
                    dataGridView1.Rows.Add(fila);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter(rutaArchivo))
            {
                string encabezados = "";
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    encabezados += col.HeaderText + ",";
                }
                sw.WriteLine(encabezados.TrimEnd(','));

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string linea = "";
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            linea += cell.Value?.ToString() + ",";
                        }
                        sw.WriteLine(linea.TrimEnd(','));
                    }
                }
            }
            MessageBox.Show("Datos guardados correctamente.");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos CSV (*.csv)|*.csv";
            ofd.Title = "Seleccionar archivo CSV";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = ofd.FileName;
                CargarCSV();
                MessageBox.Show("Archivo cargado correctamente.");
            }
        }
    }
}
