using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StackAdvisor
{
    public partial class FormReglas : Form
    {
        public FormReglas()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(245, 247, 250);
            dgvReglas.BackgroundColor = Color.White;
            dgvReglas.BorderStyle = BorderStyle.None;
            dgvReglas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReglas.GridColor = Color.FromArgb(230, 230, 230);
            dgvReglas.EnableHeadersVisualStyles = false;
            dgvReglas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64); // Cabecera oscura
            dgvReglas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReglas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvReglas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 255);
            dgvReglas.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvReglas.RowTemplate.Height = 30;
        }

        private void FormReglas_Load(object sender, EventArgs e)
        {
            dgvReglas.Columns.Clear();
            dgvReglas.Columns.Add("Id", "ID");
            dgvReglas.Columns.Add("Desc", "Explicación de la Regla");
            dgvReglas.Columns.Add("Prio", "Prioridad");
            dgvReglas.Columns.Add("Fuente", "Fuente Técnica");

            var reglas = StackAdvisor.Modelos.BaseConocimiento.ObtenerReglas();
            var reglasOrdenadas = reglas.OrderByDescending(r => r.Prioridad).ToList();

            foreach (var r in reglasOrdenadas)
            {
                dgvReglas.Rows.Add(r.Id, r.Explicacion, r.Prioridad, r.Fuente);
            }

            dgvReglas.Columns[0].Width = 60;
            dgvReglas.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvReglas.Columns[2].Width = 80;
            dgvReglas.Columns[3].Width = 150;
        }

        private void btnCerrarReglas_Click(object sender, EventArgs e) { this.Close(); }
        private void btnCerrarReglas_Click_1(object sender, EventArgs e) { this.Close(); }
    }
}