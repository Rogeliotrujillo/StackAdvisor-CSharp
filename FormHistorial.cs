using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StackAdvisor
{
    public partial class FormHistorial : Form
    {
        public FormHistorial()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(245, 247, 250);
            dgvHistorial.BackgroundColor = Color.White;
            dgvHistorial.BorderStyle = BorderStyle.None;
            dgvHistorial.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistorial.GridColor = Color.FromArgb(230, 230, 230);
            dgvHistorial.EnableHeadersVisualStyles = false;
            dgvHistorial.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64); // Cabecera oscura
            dgvHistorial.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHistorial.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHistorial.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 255);
            dgvHistorial.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvHistorial.RowTemplate.Height = 30;
        }

        private void FormHistorial_Load(object sender, EventArgs e)
        {
            dgvHistorial.Columns.Clear();
            dgvHistorial.Columns.Add("Fecha", "Fecha y Hora");
            dgvHistorial.Columns.Add("Proyecto", "Tipo de Proyecto");
            dgvHistorial.Columns.Add("Estado", "Estado");

            dgvHistorial.Columns[0].Width = 150;
            dgvHistorial.Columns[1].Width = 200;
            dgvHistorial.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "historial.txt");

            if (File.Exists(ruta))
            {
                string[] lineas = File.ReadAllLines(ruta);
                for (int i = 2; i < lineas.Length; i++)
                {
                    string[] partes = lineas[i].Split('|');
                    if (partes.Length >= 4)
                    {
                        dgvHistorial.Rows.Add(partes[1].Trim(), partes[2].Trim(), partes[3].Trim());
                    }
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) { this.Close(); }
        private void btnCerrar_Click_1(object sender, EventArgs e) { this.Close(); }
        private void dgvHistorial_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}