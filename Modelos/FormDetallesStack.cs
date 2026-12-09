using StackAdvisor.Modelos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StackAdvisor
{
    public partial class FormDetallesStack : Form
    {
        private Dictionary<string, string> _resultados;

        public FormDetallesStack(Dictionary<string, string> resultados)
        {
           
            _resultados = resultados;
            ConfigurarVentana();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Justificación Técnica del Stack";
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Creamos el RichTextBox por código
            RichTextBox rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;
            rtb.ReadOnly = true;
            rtb.BorderStyle = BorderStyle.None;
            rtb.BackColor = Color.White;
            rtb.Font = new Font("Segoe UI", 11);
            rtb.Padding = new Padding(20);
            this.Controls.Add(rtb);

            MostrarDefiniciones(rtb);
        }

        private void MostrarDefiniciones(RichTextBox rtb)
        {
            rtb.Clear();
            var diccionario = DiccionarioTecnologias.ObtenerDefiniciones();

            // Título
            rtb.SelectionFont = new Font("Segoe UI", 18, FontStyle.Bold);
            rtb.SelectionColor = Color.FromArgb(33, 37, 41);
            rtb.AppendText("Stack Recomendado\n\n");

            rtb.SelectionFont = new Font("Segoe UI", 10);
            rtb.SelectionColor = Color.Gray;
            rtb.AppendText("Basado en tus respuestas, el motor de inferencia ha determinado la siguiente arquitectura:\n\n");

            void EscribirSeccion(string titulo, string variableA, string variableB, Color colorSeccion)
            {
                if (!_resultados.ContainsKey(variableA)) return;

                rtb.SelectionFont = new Font("Segoe UI", 8);
                rtb.SelectionColor = Color.LightGray;
                rtb.AppendText("----------------------------------------------------------------------------------------\n");

                rtb.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
                rtb.SelectionColor = colorSeccion;
                rtb.AppendText($"▶ {titulo.ToUpper()}\n\n");

                string valA = _resultados[variableA];
                rtb.SelectionFont = new Font("Segoe UI", 11, FontStyle.Bold);
                rtb.SelectionColor = Color.Black;
                rtb.AppendText($"{valA}: ");

                rtb.SelectionFont = new Font("Segoe UI", 10);
                rtb.SelectionColor = Color.FromArgb(73, 80, 87);
                string defA = diccionario.ContainsKey(valA) ? diccionario[valA] : "Tecnología recomendada por el motor.";
                rtb.AppendText($"{defA}\n\n");

                if (!string.IsNullOrEmpty(variableB) && _resultados.ContainsKey(variableB) && !string.IsNullOrEmpty(_resultados[variableB]))
                {
                    string valB = _resultados[variableB];
                    rtb.SelectionFont = new Font("Segoe UI", 11, FontStyle.Bold);
                    rtb.SelectionColor = Color.Black;
                    rtb.AppendText($"{valB}: ");

                    rtb.SelectionFont = new Font("Segoe UI", 10);
                    rtb.SelectionColor = Color.FromArgb(73, 80, 87);
                    string defB = diccionario.ContainsKey(valB) ? diccionario[valB] : "Tecnología recomendada por el motor.";
                    rtb.AppendText($"{defB}\n\n");
                }
            }

            EscribirSeccion("Frontend", "tipo_frontend", "framework_frontend", Color.FromArgb(111, 66, 193));
            EscribirSeccion("Backend", "tipo_backend", "framework_backend", Color.FromArgb(0, 123, 255));
            EscribirSeccion("Base de Datos", "tipo_bd", "motor_bd", Color.FromArgb(40, 167, 69));
            EscribirSeccion("Hosting", "tipo_hosting", "proveedor_hosting", Color.FromArgb(23, 162, 184));
        }
    }
}