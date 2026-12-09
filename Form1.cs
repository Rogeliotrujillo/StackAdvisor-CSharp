using StackAdvisor.Modelos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace StackAdvisor
{
    public partial class Form1 : Form
    {
        // Variable global para el botón "Ver Detalles"
        private Dictionary<string, string> resultadosActuales = new Dictionary<string, string>();

        public Form1()
        {
            InitializeComponent();
            ConfigurarEstiloGeneral();
        }

        private void ConfigurarEstiloGeneral()
        {
            this.BackColor = Color.FromArgb(245, 247, 250); // Fondo gris muy claro

            // Estilo para la tabla de traza
            dgvTraza.BackgroundColor = Color.White;
            dgvTraza.BorderStyle = BorderStyle.None;
            dgvTraza.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTraza.GridColor = Color.FromArgb(230, 230, 230);
            dgvTraza.EnableHeadersVisualStyles = false;
            dgvTraza.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64);
            dgvTraza.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTraza.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvTraza.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 255);
            dgvTraza.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvTraza.RowTemplate.Height = 25;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbTipoProyecto.Text))
            {
                MessageBox.Show("El tipo de proyecto es obligatorio.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Dictionary<string, string> hechos = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(cmbTipoProyecto.Text)) hechos["tipo_proyecto"] = cmbTipoProyecto.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbComplejidad.Text)) hechos["complejidad"] = cmbComplejidad.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbTamanoEquipo.Text)) hechos["tamano_equipo"] = cmbTamanoEquipo.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbExperiencia.Text)) hechos["experiencia_equipo"] = cmbExperiencia.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbLenguajes.Text)) hechos["lenguajes_conocidos"] = cmbLenguajes.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbPresupuesto.Text)) hechos["presupuesto"] = cmbPresupuesto.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbTiempoEntrega.Text)) hechos["tiempo_entrega"] = cmbTiempoEntrega.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbEscalabilidad.Text)) hechos["escalabilidad_esperada"] = cmbEscalabilidad.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbTipoDatos.Text)) hechos["tipo_datos"] = cmbTipoDatos.Text.ToLower();
            if (!string.IsNullOrEmpty(cmbPublicoObjetivo.Text)) hechos["publico_objetivo"] = cmbPublicoObjetivo.Text.ToLower();

            hechos["necesita_seo"] = rbSeoSi.Checked ? "sí" : rbSeoNo.Checked ? "no" : "desconocido";
            hechos["necesita_tiempo_real"] = rbTiempoSi.Checked ? "sí" : rbTiempoNo.Checked ? "no" : "desconocido";
            hechos["necesita_pagos"] = rbPagosSi.Checked ? "sí" : rbPagosNo.Checked ? "no" : "desconocido";
            hechos["necesita_ia"] = rbIaSi.Checked ? "sí" : rbIaNo.Checked ? "no" : "desconocido";

            List<Regla> reglas = BaseConocimiento.ObtenerReglas();
            MotorInferencia motor = new MotorInferencia(reglas);
            List<Regla> traza = new List<Regla>();

            Dictionary<string, string> resultados = motor.Inferir(hechos, traza);

            bool tieneFrontend = resultados.ContainsKey("tipo_frontend") && resultados.ContainsKey("framework_frontend");
            bool tieneBackend = resultados.ContainsKey("tipo_backend") && resultados.ContainsKey("framework_backend");
            bool tieneBD = resultados.ContainsKey("motor_bd");
            bool tieneHosting = resultados.ContainsKey("tipo_hosting");

            if (tieneFrontend && tieneBackend && tieneBD && tieneHosting)
            {
                resultados["stack_recomendado"] = "completo";
                Regla r19 = reglas.FirstOrDefault(r => r.Id == "R19");
                if (r19 != null && !traza.Contains(r19)) traza.Add(r19);

                resultados["nivel_confianza"] = "alto";
                Regla r20 = reglas.FirstOrDefault(r => r.Id == "R20");
                if (r20 != null && !traza.Contains(r20)) traza.Add(r20);
            }
            else
            {
                if (!resultados.ContainsKey("nivel_confianza")) resultados["nivel_confianza"] = "bajo";
            }

            // Guardamos los resultados globalmente para el botón de "Ver Detalles"
            resultadosActuales = resultados;

            MostrarResultados(resultados, traza, hechos.Count);
        }

        private void MostrarResultados(Dictionary<string, string> resultados, List<Regla> traza, int totalHechos)
        {
            flpTarjetas.Controls.Clear();
            dgvTraza.Rows.Clear();
            dgvTraza.Columns.Clear();

            if (resultados.ContainsKey("stack_recomendado"))
            {
                lblEstado.Text = "● Completo — Inferencia exitosa";
                lblEstado.ForeColor = Color.FromArgb(40, 167, 69);
            }
            else
            {
                lblEstado.Text = "● Parcial — Faltan datos para armar todo el stack";
                lblEstado.ForeColor = Color.FromArgb(255, 153, 0);
            }

            string[] categorias = { "Frontend", "Backend", "Base de datos", "Hosting", "Confianza" };

            foreach (var categoria in categorias)
            {
                string variableA = ""; string variableB = "";
                string icono = ""; string justificacionA = ""; string justificacionB = "";
                Color colorPrincipal = Color.Gray; Color colorFondo = Color.WhiteSmoke;

                if (categoria == "Frontend") { variableA = "tipo_frontend"; variableB = "framework_frontend"; icono = "🎨"; justificacionA = "Renderizado"; justificacionB = "Framework UI"; colorPrincipal = Color.FromArgb(111, 66, 193); colorFondo = Color.FromArgb(248, 245, 255); }
                if (categoria == "Backend") { variableA = "tipo_backend"; variableB = "framework_backend"; icono = "⚙️"; justificacionA = "Arquitectura"; justificacionB = "Framework"; colorPrincipal = Color.FromArgb(0, 123, 255); colorFondo = Color.FromArgb(240, 248, 255); }
                if (categoria == "Base de datos") { variableA = "tipo_bd"; variableB = "motor_bd"; icono = "🗄️"; justificacionA = "Modelo"; justificacionB = "Motor"; colorPrincipal = Color.FromArgb(40, 167, 69); colorFondo = Color.FromArgb(240, 255, 245); }
                if (categoria == "Hosting") { variableA = "tipo_hosting"; variableB = "proveedor_hosting"; icono = "☁️"; justificacionA = "Despliegue"; justificacionB = "Proveedor"; colorPrincipal = Color.FromArgb(23, 162, 184); colorFondo = Color.FromArgb(240, 250, 255); }
                if (categoria == "Confianza") { variableA = "nivel_confianza"; variableB = ""; icono = "✅"; justificacionA = "Certeza"; justificacionB = ""; colorPrincipal = Color.FromArgb(220, 53, 69); colorFondo = Color.FromArgb(255, 245, 245); }

                Panel tarjeta = new Panel();
                tarjeta.Width = 230; tarjeta.Height = 135;
                tarjeta.BackColor = colorFondo;
                tarjeta.Margin = new Padding(10);
                tarjeta.Padding = new Padding(10);

                // Pintar borde redondeado
                tarjeta.Paint += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = GetRoundedRectPath(new Rectangle(0, 0, tarjeta.Width - 1, tarjeta.Height - 1), 15))
                    using (Pen pen = new Pen(colorPrincipal, 2))
                        g.DrawPath(pen, path);
                };

                Label lblCat = new Label { Text = $"{icono} {categoria.ToUpper()}", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = colorPrincipal, Dock = DockStyle.Top, Height = 25 };
                string valA = resultados.ContainsKey(variableA) ? resultados[variableA] : "No definido";
                Label lblValA = new Label { Text = valA, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(33, 37, 41), Dock = DockStyle.Top, Height = 30 };
                Label lblJustA = new Label { Text = justificacionA, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Dock = DockStyle.Top, Height = 18 };

                string valB = resultados.ContainsKey(variableB) ? resultados[variableB] : "";
                Label lblValB = new Label { Text = valB, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DimGray, Dock = DockStyle.Top, Height = 20 };
                Label lblJustB = new Label { Text = justificacionB, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Dock = DockStyle.Top, Height = 18 };

                tarjeta.Controls.Add(lblJustB); tarjeta.Controls.Add(lblValB);
                tarjeta.Controls.Add(lblJustA); tarjeta.Controls.Add(lblValA);
                tarjeta.Controls.Add(lblCat);

                flpTarjetas.Controls.Add(tarjeta);
            }

            dgvTraza.Columns.Add("colId", "Regla");
            dgvTraza.Columns.Add("colVariable", "Variable");
            dgvTraza.Columns.Add("colPrioridad", "Prio");
            dgvTraza.Columns.Add("colValor", "Valor");
            dgvTraza.Columns.Add("colJustificacion", "Justificación");

            foreach (var regla in traza)
                dgvTraza.Rows.Add(regla.Id, regla.VariableConclusion, regla.Prioridad, regla.ValorConclusion, regla.Explicacion);

            if (dgvTraza.Columns.Count >= 5)
            {
                dgvTraza.Columns[0].Width = 50; dgvTraza.Columns[1].Width = 120;
                dgvTraza.Columns[2].Width = 50; dgvTraza.Columns[3].Width = 100; dgvTraza.Columns[4].Width = 300;
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Width - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblEstado.Text) || lblEstado.Text.Contains("Esperando"))
            {
                MessageBox.Show("Primero debes ejecutar una consulta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string tipoProyecto = cmbTipoProyecto.Text;
                string estado = lblEstado.Text;

                string lineaAGuardar = $"{DateTime.Now.Ticks} | {fecha} | {tipoProyecto} | {estado}\n";
                string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "historial.txt");

                if (!File.Exists(rutaArchivo))
                {
                    string cabecera = "ID | FECHA | TIPO DE PROYECTO | ESTADO\n";
                    cabecera += "---------------------------------------------------------\n";
                    File.WriteAllText(rutaArchivo, cabecera);
                }

                File.AppendAllText(rutaArchivo, lineaAGuardar);
                MessageBox.Show("Consulta guardada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error");
            }
        }

        private void historialToolStripMenuItem_Click(object sender, EventArgs e) { new FormHistorial().ShowDialog(); }
        private void reglasToolStripMenuItem_Click(object sender, EventArgs e) { new FormReglas().ShowDialog(); }
        private void inicioToolStripMenuItem_Click(object sender, EventArgs e) { btnLimpiar_Click(sender, e); }
        private void nuevaConsultaToolStripMenuItem_Click(object sender, EventArgs e) { btnLimpiar_Click(sender, e); }

        private void resultadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lblEstado.Text.Contains("Esperando")) MessageBox.Show("Aún no has ejecutado ninguna consulta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbTipoProyecto.SelectedIndex = -1; cmbComplejidad.SelectedIndex = -1; cmbTamanoEquipo.SelectedIndex = -1;
            cmbExperiencia.SelectedIndex = -1; cmbLenguajes.SelectedIndex = -1; cmbPresupuesto.SelectedIndex = -1;
            cmbTiempoEntrega.SelectedIndex = -1; cmbEscalabilidad.SelectedIndex = -1; cmbTipoDatos.SelectedIndex = -1; cmbPublicoObjetivo.SelectedIndex = -1;

            rbSeoSi.Checked = false; rbSeoNo.Checked = false; rbSeoDesc.Checked = false;
            rbTiempoSi.Checked = false; rbTiempoNo.Checked = false; rbTiempoDesc.Checked = false;
            rbPagosSi.Checked = false; rbPagosNo.Checked = false; rbPagosDesc.Checked = false;
            rbIaSi.Checked = false; rbIaNo.Checked = false; rbIaDesc.Checked = false;

            flpTarjetas.Controls.Clear(); dgvTraza.Rows.Clear();
            lblEstado.Text = "● Esperando consulta..."; lblEstado.ForeColor = Color.Black;

            resultadosActuales.Clear();
        }

        private void btnVerDetalles_Click(object sender, EventArgs e)
        {
            if (lblEstado.Text.Contains("Esperando") || resultadosActuales.Count == 0)
            {
                MessageBox.Show("Primero ejecuta una consulta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FormDetallesStack ventana = new FormDetallesStack(resultadosActuales);
            ventana.ShowDialog();
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e) { }
        private void gbProyecto_Enter(object sender, EventArgs e) { }
        private void tablaPrincipal_Paint(object sender, PaintEventArgs e) { }

        private void btnVerDetalles_Click_1(object sender, EventArgs e)
        {
            if (lblEstado.Text.Contains("Esperando") || resultadosActuales.Count == 0)
            {
                MessageBox.Show("Primero ejecuta una consulta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FormDetallesStack ventana = new FormDetallesStack(resultadosActuales);
            ventana.ShowDialog();
        }
    }
}