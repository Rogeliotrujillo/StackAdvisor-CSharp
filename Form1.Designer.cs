namespace StackAdvisor
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            inicioToolStripMenuItem = new ToolStripMenuItem();
            nuevaConsultaToolStripMenuItem = new ToolStripMenuItem();
            resultadoToolStripMenuItem = new ToolStripMenuItem();
            historialToolStripMenuItem = new ToolStripMenuItem();
            reglasToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            statusBar = new ToolStripStatusLabel();
            tablaPrincipal = new TableLayoutPanel();
            panelDerecho = new Panel();
            gbAcciones = new GroupBox();
            btnGuardar = new Button();
            btnEjecutar = new Button();
            btnLimpiar = new Button();
            gbProyecto = new GroupBox();
            panel3 = new Panel();
            rbPagosDesc = new RadioButton();
            rbPagosNo = new RadioButton();
            rbPagosSi = new RadioButton();
            label5 = new Label();
            panel2 = new Panel();
            rbTiempoDesc = new RadioButton();
            rbTiempoNo = new RadioButton();
            rbTiempoSi = new RadioButton();
            label4 = new Label();
            panel1 = new Panel();
            rbSeoDesc = new RadioButton();
            rbSeoNo = new RadioButton();
            rbSeoSi = new RadioButton();
            label3 = new Label();
            cmbComplejidad = new ComboBox();
            label2 = new Label();
            cmbTipoProyecto = new ComboBox();
            label1 = new Label();
            panelIzquierdo = new Panel();
            groupBox1 = new GroupBox();
            label15 = new Label();
            gbRequisitos = new GroupBox();
            cmbPublicoObjetivo = new ComboBox();
            rbIaDesc = new RadioButton();
            rbIaNo = new RadioButton();
            rbIaSi = new RadioButton();
            label12 = new Label();
            label14 = new Label();
            cmbTipoDatos = new ComboBox();
            label13 = new Label();
            gbRestricciones = new GroupBox();
            cmbEscalabilidad = new ComboBox();
            label9 = new Label();
            cmbTiempoEntrega = new ComboBox();
            label11 = new Label();
            cmbPresupuesto = new ComboBox();
            label10 = new Label();
            gbEquipo = new GroupBox();
            cmbLenguajes = new ComboBox();
            cmbExperiencia = new ComboBox();
            cmbTamanoEquipo = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            gbresultado = new GroupBox();
            btnVerDetalles = new Button();
            flpTarjetas = new FlowLayoutPanel();
            lblEstado = new Label();
            gbTraza = new GroupBox();
            dgvTraza = new DataGridView();
            colRegla = new DataGridViewTextBoxColumn();
            colValor = new DataGridViewTextBoxColumn();
            colPrioridad = new DataGridViewTextBoxColumn();
            colVariable = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            tablaPrincipal.SuspendLayout();
            panelDerecho.SuspendLayout();
            gbAcciones.SuspendLayout();
            gbProyecto.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panelIzquierdo.SuspendLayout();
            groupBox1.SuspendLayout();
            gbRequisitos.SuspendLayout();
            gbRestricciones.SuspendLayout();
            gbEquipo.SuspendLayout();
            gbresultado.SuspendLayout();
            gbTraza.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTraza).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { inicioToolStripMenuItem, nuevaConsultaToolStripMenuItem, resultadoToolStripMenuItem, historialToolStripMenuItem, reglasToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1264, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuPrincipal";
            // 
            // inicioToolStripMenuItem
            // 
            inicioToolStripMenuItem.Name = "inicioToolStripMenuItem";
            inicioToolStripMenuItem.Size = new Size(48, 20);
            inicioToolStripMenuItem.Text = "Inicio";
            inicioToolStripMenuItem.Click += inicioToolStripMenuItem_Click;
            // 
            // nuevaConsultaToolStripMenuItem
            // 
            nuevaConsultaToolStripMenuItem.Name = "nuevaConsultaToolStripMenuItem";
            nuevaConsultaToolStripMenuItem.Size = new Size(103, 20);
            nuevaConsultaToolStripMenuItem.Text = "Nueva Consulta";
            nuevaConsultaToolStripMenuItem.Click += nuevaConsultaToolStripMenuItem_Click;
            // 
            // resultadoToolStripMenuItem
            // 
            resultadoToolStripMenuItem.Name = "resultadoToolStripMenuItem";
            resultadoToolStripMenuItem.Size = new Size(71, 20);
            resultadoToolStripMenuItem.Text = "Resultado";
            resultadoToolStripMenuItem.Click += resultadoToolStripMenuItem_Click;
            // 
            // historialToolStripMenuItem
            // 
            historialToolStripMenuItem.Name = "historialToolStripMenuItem";
            historialToolStripMenuItem.Size = new Size(63, 20);
            historialToolStripMenuItem.Text = "Historial";
            historialToolStripMenuItem.Click += historialToolStripMenuItem_Click;
            // 
            // reglasToolStripMenuItem
            // 
            reglasToolStripMenuItem.Name = "reglasToolStripMenuItem";
            reglasToolStripMenuItem.Size = new Size(53, 20);
            reglasToolStripMenuItem.Text = "Reglas";
            reglasToolStripMenuItem.Click += reglasToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusBar });
            statusStrip1.Location = new Point(0, 727);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1264, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // statusBar
            // 
            statusBar.Name = "statusBar";
            statusBar.Size = new Size(32, 17);
            statusBar.Text = "Listo";
            statusBar.Click += toolStripStatusLabel1_Click;
            // 
            // tablaPrincipal
            // 
            tablaPrincipal.ColumnCount = 2;
            tablaPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tablaPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tablaPrincipal.Controls.Add(panelDerecho, 1, 0);
            tablaPrincipal.Controls.Add(panelIzquierdo, 0, 0);
            tablaPrincipal.Controls.Add(gbresultado, 0, 1);
            tablaPrincipal.Controls.Add(gbTraza, 1, 1);
            tablaPrincipal.Dock = DockStyle.Fill;
            tablaPrincipal.Location = new Point(0, 24);
            tablaPrincipal.Name = "tablaPrincipal";
            tablaPrincipal.RowCount = 2;
            tablaPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 41.6035767F));
            tablaPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3964233F));
            tablaPrincipal.Size = new Size(1264, 703);
            tablaPrincipal.TabIndex = 2;
            tablaPrincipal.Paint += tablaPrincipal_Paint;
            // 
            // panelDerecho
            // 
            panelDerecho.AutoScroll = true;
            panelDerecho.Controls.Add(gbAcciones);
            panelDerecho.Controls.Add(gbProyecto);
            panelDerecho.Dock = DockStyle.Fill;
            panelDerecho.Location = new Point(761, 3);
            panelDerecho.Name = "panelDerecho";
            panelDerecho.Padding = new Padding(10);
            panelDerecho.Size = new Size(500, 286);
            panelDerecho.TabIndex = 0;
            // 
            // gbAcciones
            // 
            gbAcciones.Controls.Add(btnGuardar);
            gbAcciones.Controls.Add(btnEjecutar);
            gbAcciones.Controls.Add(btnLimpiar);
            gbAcciones.Dock = DockStyle.Top;
            gbAcciones.Location = new Point(10, 187);
            gbAcciones.Name = "gbAcciones";
            gbAcciones.Size = new Size(463, 101);
            gbAcciones.TabIndex = 1;
            gbAcciones.TabStop = false;
            gbAcciones.Text = "Acciones";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(315, 34);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(139, 23);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar en Historial";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEjecutar
            // 
            btnEjecutar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEjecutar.Location = new Point(165, 27);
            btnEjecutar.Name = "btnEjecutar";
            btnEjecutar.Size = new Size(139, 33);
            btnEjecutar.TabIndex = 1;
            btnEjecutar.Text = "EJECUTAR";
            btnEjecutar.UseVisualStyleBackColor = true;
            btnEjecutar.Click += button1_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(14, 34);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(139, 23);
            btnLimpiar.TabIndex = 0;
            btnLimpiar.Text = "Limpiar formulario";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // gbProyecto
            // 
            gbProyecto.Controls.Add(panel3);
            gbProyecto.Controls.Add(panel2);
            gbProyecto.Controls.Add(panel1);
            gbProyecto.Controls.Add(cmbComplejidad);
            gbProyecto.Controls.Add(label2);
            gbProyecto.Controls.Add(cmbTipoProyecto);
            gbProyecto.Controls.Add(label1);
            gbProyecto.Dock = DockStyle.Top;
            gbProyecto.Location = new Point(10, 10);
            gbProyecto.Name = "gbProyecto";
            gbProyecto.Size = new Size(463, 177);
            gbProyecto.TabIndex = 0;
            gbProyecto.TabStop = false;
            gbProyecto.Text = "Sobre el Proyecto";
            gbProyecto.Enter += gbProyecto_Enter;
            // 
            // panel3
            // 
            panel3.Controls.Add(rbPagosDesc);
            panel3.Controls.Add(rbPagosNo);
            panel3.Controls.Add(rbPagosSi);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(325, 65);
            panel3.Name = "panel3";
            panel3.Size = new Size(134, 96);
            panel3.TabIndex = 18;
            // 
            // rbPagosDesc
            // 
            rbPagosDesc.AutoSize = true;
            rbPagosDesc.Location = new Point(19, 61);
            rbPagosDesc.Name = "rbPagosDesc";
            rbPagosDesc.Size = new Size(94, 19);
            rbPagosDesc.TabIndex = 19;
            rbPagosDesc.TabStop = true;
            rbPagosDesc.Text = "Desconocido";
            rbPagosDesc.UseVisualStyleBackColor = true;
            // 
            // rbPagosNo
            // 
            rbPagosNo.AutoSize = true;
            rbPagosNo.Location = new Point(75, 36);
            rbPagosNo.Name = "rbPagosNo";
            rbPagosNo.Size = new Size(41, 19);
            rbPagosNo.TabIndex = 18;
            rbPagosNo.TabStop = true;
            rbPagosNo.Text = "No";
            rbPagosNo.UseVisualStyleBackColor = true;
            // 
            // rbPagosSi
            // 
            rbPagosSi.AutoSize = true;
            rbPagosSi.Location = new Point(22, 36);
            rbPagosSi.Name = "rbPagosSi";
            rbPagosSi.Size = new Size(34, 19);
            rbPagosSi.TabIndex = 17;
            rbPagosSi.TabStop = true;
            rbPagosSi.Text = "Sí";
            rbPagosSi.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 13);
            label5.Name = "label5";
            label5.Size = new Size(97, 15);
            label5.TabIndex = 16;
            label5.Text = "¿Necesita Pagos?";
            // 
            // panel2
            // 
            panel2.Controls.Add(rbTiempoDesc);
            panel2.Controls.Add(rbTiempoNo);
            panel2.Controls.Add(rbTiempoSi);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(154, 65);
            panel2.Name = "panel2";
            panel2.Size = new Size(164, 96);
            panel2.TabIndex = 17;
            // 
            // rbTiempoDesc
            // 
            rbTiempoDesc.AutoSize = true;
            rbTiempoDesc.Location = new Point(34, 61);
            rbTiempoDesc.Name = "rbTiempoDesc";
            rbTiempoDesc.Size = new Size(94, 19);
            rbTiempoDesc.TabIndex = 15;
            rbTiempoDesc.TabStop = true;
            rbTiempoDesc.Text = "Desconocido";
            rbTiempoDesc.UseVisualStyleBackColor = true;
            // 
            // rbTiempoNo
            // 
            rbTiempoNo.AutoSize = true;
            rbTiempoNo.Location = new Point(87, 36);
            rbTiempoNo.Name = "rbTiempoNo";
            rbTiempoNo.Size = new Size(41, 19);
            rbTiempoNo.TabIndex = 14;
            rbTiempoNo.TabStop = true;
            rbTiempoNo.Text = "No";
            rbTiempoNo.UseVisualStyleBackColor = true;
            // 
            // rbTiempoSi
            // 
            rbTiempoSi.AutoSize = true;
            rbTiempoSi.Location = new Point(25, 36);
            rbTiempoSi.Name = "rbTiempoSi";
            rbTiempoSi.Size = new Size(34, 19);
            rbTiempoSi.TabIndex = 13;
            rbTiempoSi.TabStop = true;
            rbTiempoSi.Text = "Sí";
            rbTiempoSi.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 13);
            label4.Name = "label4";
            label4.Size = new Size(131, 15);
            label4.TabIndex = 12;
            label4.Text = "¿Necesita Tiempo Real?";
            // 
            // panel1
            // 
            panel1.Controls.Add(rbSeoDesc);
            panel1.Controls.Add(rbSeoNo);
            panel1.Controls.Add(rbSeoSi);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(9, 64);
            panel1.Name = "panel1";
            panel1.Size = new Size(138, 97);
            panel1.TabIndex = 16;
            // 
            // rbSeoDesc
            // 
            rbSeoDesc.AutoSize = true;
            rbSeoDesc.Location = new Point(21, 62);
            rbSeoDesc.Name = "rbSeoDesc";
            rbSeoDesc.Size = new Size(94, 19);
            rbSeoDesc.TabIndex = 11;
            rbSeoDesc.TabStop = true;
            rbSeoDesc.Text = "Desconocido";
            rbSeoDesc.UseVisualStyleBackColor = true;
            // 
            // rbSeoNo
            // 
            rbSeoNo.AutoSize = true;
            rbSeoNo.Location = new Point(66, 37);
            rbSeoNo.Name = "rbSeoNo";
            rbSeoNo.Size = new Size(41, 19);
            rbSeoNo.TabIndex = 10;
            rbSeoNo.TabStop = true;
            rbSeoNo.Text = "No";
            rbSeoNo.UseVisualStyleBackColor = true;
            // 
            // rbSeoSi
            // 
            rbSeoSi.AutoSize = true;
            rbSeoSi.Location = new Point(21, 37);
            rbSeoSi.Name = "rbSeoSi";
            rbSeoSi.Size = new Size(34, 19);
            rbSeoSi.TabIndex = 9;
            rbSeoSi.TabStop = true;
            rbSeoSi.Text = "Sí";
            rbSeoSi.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 12);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 8;
            label3.Text = "¿Necesita SEO?";
            // 
            // cmbComplejidad
            // 
            cmbComplejidad.CausesValidation = false;
            cmbComplejidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComplejidad.FormattingEnabled = true;
            cmbComplejidad.Items.AddRange(new object[] { "baja", "media", "alta" });
            cmbComplejidad.Location = new Point(252, 36);
            cmbComplejidad.Name = "cmbComplejidad";
            cmbComplejidad.Size = new Size(200, 23);
            cmbComplejidad.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(289, 18);
            label2.Name = "label2";
            label2.Size = new Size(126, 15);
            label2.TabIndex = 2;
            label2.Text = "Complejidad Estimada";
            // 
            // cmbTipoProyecto
            // 
            cmbTipoProyecto.CausesValidation = false;
            cmbTipoProyecto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoProyecto.FormattingEnabled = true;
            cmbTipoProyecto.Items.AddRange(new object[] { "e-commerce", "blog", "dashboard", "red social", "landing", "API", "SaaS" });
            cmbTipoProyecto.Location = new Point(15, 38);
            cmbTipoProyecto.Name = "cmbTipoProyecto";
            cmbTipoProyecto.Size = new Size(200, 23);
            cmbTipoProyecto.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 0;
            label1.Text = "Tipo de proyecto";
            // 
            // panelIzquierdo
            // 
            panelIzquierdo.AutoScroll = true;
            panelIzquierdo.Controls.Add(groupBox1);
            panelIzquierdo.Controls.Add(gbRequisitos);
            panelIzquierdo.Controls.Add(gbRestricciones);
            panelIzquierdo.Controls.Add(gbEquipo);
            panelIzquierdo.Dock = DockStyle.Fill;
            panelIzquierdo.Location = new Point(3, 3);
            panelIzquierdo.Name = "panelIzquierdo";
            panelIzquierdo.Size = new Size(752, 286);
            panelIzquierdo.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label15);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(735, 66);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Stack Advisor: Tu Arquitecto de Software inteligente ";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(9, 29);
            label15.Name = "label15";
            label15.Size = new Size(689, 17);
            label15.TabIndex = 0;
            label15.Text = "Responde el formulario y deja que nuestro motor de inferencia seleccione las mejores tecnologías para tu proyecto.";
            // 
            // gbRequisitos
            // 
            gbRequisitos.Controls.Add(cmbPublicoObjetivo);
            gbRequisitos.Controls.Add(rbIaDesc);
            gbRequisitos.Controls.Add(rbIaNo);
            gbRequisitos.Controls.Add(rbIaSi);
            gbRequisitos.Controls.Add(label12);
            gbRequisitos.Controls.Add(label14);
            gbRequisitos.Controls.Add(cmbTipoDatos);
            gbRequisitos.Controls.Add(label13);
            gbRequisitos.Dock = DockStyle.Bottom;
            gbRequisitos.Location = new Point(0, 66);
            gbRequisitos.Name = "gbRequisitos";
            gbRequisitos.Size = new Size(735, 61);
            gbRequisitos.TabIndex = 5;
            gbRequisitos.TabStop = false;
            gbRequisitos.Text = "Requisitos";
            // 
            // cmbPublicoObjetivo
            // 
            cmbPublicoObjetivo.FormattingEnabled = true;
            cmbPublicoObjetivo.Items.AddRange(new object[] { "local", "nacional", "global" });
            cmbPublicoObjetivo.Location = new Point(372, 22);
            cmbPublicoObjetivo.Name = "cmbPublicoObjetivo";
            cmbPublicoObjetivo.Size = new Size(121, 23);
            cmbPublicoObjetivo.TabIndex = 20;
            // 
            // rbIaDesc
            // 
            rbIaDesc.AutoSize = true;
            rbIaDesc.Location = new Point(616, 33);
            rbIaDesc.Name = "rbIaDesc";
            rbIaDesc.Size = new Size(94, 19);
            rbIaDesc.TabIndex = 19;
            rbIaDesc.TabStop = true;
            rbIaDesc.Text = "Desconocido";
            rbIaDesc.UseVisualStyleBackColor = true;
            // 
            // rbIaNo
            // 
            rbIaNo.AutoSize = true;
            rbIaNo.Location = new Point(569, 33);
            rbIaNo.Name = "rbIaNo";
            rbIaNo.Size = new Size(41, 19);
            rbIaNo.TabIndex = 18;
            rbIaNo.TabStop = true;
            rbIaNo.Text = "No";
            rbIaNo.UseVisualStyleBackColor = true;
            // 
            // rbIaSi
            // 
            rbIaSi.AutoSize = true;
            rbIaSi.Location = new Point(529, 33);
            rbIaSi.Name = "rbIaSi";
            rbIaSi.Size = new Size(34, 19);
            rbIaSi.TabIndex = 17;
            rbIaSi.TabStop = true;
            rbIaSi.Text = "Si";
            rbIaSi.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(562, 17);
            label12.Name = "label12";
            label12.Size = new Size(76, 15);
            label12.TabIndex = 14;
            label12.Text = "¿Necesita IA?";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(271, 25);
            label14.Name = "label14";
            label14.Size = new Size(95, 15);
            label14.TabIndex = 13;
            label14.Text = "Público Objetivo";
            // 
            // cmbTipoDatos
            // 
            cmbTipoDatos.FormattingEnabled = true;
            cmbTipoDatos.Items.AddRange(new object[] { "estructurado", "semiestructurado", "no estructurado" });
            cmbTipoDatos.Location = new Point(100, 22);
            cmbTipoDatos.Name = "cmbTipoDatos";
            cmbTipoDatos.Size = new Size(121, 23);
            cmbTipoDatos.TabIndex = 15;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(9, 25);
            label13.Name = "label13";
            label13.Size = new Size(85, 15);
            label13.TabIndex = 12;
            label13.Text = "Tipos de Datos";
            // 
            // gbRestricciones
            // 
            gbRestricciones.Controls.Add(cmbEscalabilidad);
            gbRestricciones.Controls.Add(label9);
            gbRestricciones.Controls.Add(cmbTiempoEntrega);
            gbRestricciones.Controls.Add(label11);
            gbRestricciones.Controls.Add(cmbPresupuesto);
            gbRestricciones.Controls.Add(label10);
            gbRestricciones.Dock = DockStyle.Bottom;
            gbRestricciones.Location = new Point(0, 127);
            gbRestricciones.Name = "gbRestricciones";
            gbRestricciones.Size = new Size(735, 78);
            gbRestricciones.TabIndex = 4;
            gbRestricciones.TabStop = false;
            gbRestricciones.Text = "Restricciones";
            // 
            // cmbEscalabilidad
            // 
            cmbEscalabilidad.FormattingEnabled = true;
            cmbEscalabilidad.Items.AddRange(new object[] { "baja", "media", "alta" });
            cmbEscalabilidad.Location = new Point(644, 29);
            cmbEscalabilidad.Name = "cmbEscalabilidad";
            cmbEscalabilidad.Size = new Size(78, 23);
            cmbEscalabilidad.TabIndex = 11;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(513, 32);
            label9.Name = "label9";
            label9.Size = new Size(125, 15);
            label9.TabIndex = 8;
            label9.Text = "Escalabilidad Esperada";
            // 
            // cmbTiempoEntrega
            // 
            cmbTiempoEntrega.FormattingEnabled = true;
            cmbTiempoEntrega.Items.AddRange(new object[] { "1 mes", "3 meses", "6 meses", "más de 6 meses" });
            cmbTiempoEntrega.Location = new Point(372, 29);
            cmbTiempoEntrega.Name = "cmbTiempoEntrega";
            cmbTiempoEntrega.Size = new Size(121, 23);
            cmbTiempoEntrega.TabIndex = 10;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(22, 29);
            label11.Name = "label11";
            label11.Size = new Size(72, 15);
            label11.TabIndex = 6;
            label11.Text = "Presupuesto";
            // 
            // cmbPresupuesto
            // 
            cmbPresupuesto.FormattingEnabled = true;
            cmbPresupuesto.Items.AddRange(new object[] { "bajo", "medio", "alto" });
            cmbPresupuesto.Location = new Point(100, 29);
            cmbPresupuesto.Name = "cmbPresupuesto";
            cmbPresupuesto.Size = new Size(121, 23);
            cmbPresupuesto.TabIndex = 9;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(263, 32);
            label10.Name = "label10";
            label10.Size = new Size(107, 15);
            label10.TabIndex = 7;
            label10.Text = "Tiempo de Entrega";
            // 
            // gbEquipo
            // 
            gbEquipo.Controls.Add(cmbLenguajes);
            gbEquipo.Controls.Add(cmbExperiencia);
            gbEquipo.Controls.Add(cmbTamanoEquipo);
            gbEquipo.Controls.Add(label8);
            gbEquipo.Controls.Add(label7);
            gbEquipo.Controls.Add(label6);
            gbEquipo.Dock = DockStyle.Bottom;
            gbEquipo.Location = new Point(0, 205);
            gbEquipo.Name = "gbEquipo";
            gbEquipo.Size = new Size(735, 124);
            gbEquipo.TabIndex = 3;
            gbEquipo.TabStop = false;
            gbEquipo.Text = "Sobre el Equipo";
            // 
            // cmbLenguajes
            // 
            cmbLenguajes.FormattingEnabled = true;
            cmbLenguajes.Items.AddRange(new object[] { "JavaScript", "Python", "PHP", "Java", "C#", "ninguno" });
            cmbLenguajes.Location = new Point(644, 35);
            cmbLenguajes.Name = "cmbLenguajes";
            cmbLenguajes.Size = new Size(78, 23);
            cmbLenguajes.TabIndex = 5;
            // 
            // cmbExperiencia
            // 
            cmbExperiencia.FormattingEnabled = true;
            cmbExperiencia.Items.AddRange(new object[] { "junio", "mixto", "senior" });
            cmbExperiencia.Location = new Point(372, 35);
            cmbExperiencia.Name = "cmbExperiencia";
            cmbExperiencia.Size = new Size(121, 23);
            cmbExperiencia.TabIndex = 4;
            // 
            // cmbTamanoEquipo
            // 
            cmbTamanoEquipo.FormattingEnabled = true;
            cmbTamanoEquipo.Items.AddRange(new object[] { "1 persona ", "2-3", "4-6", "mása de 6" });
            cmbTamanoEquipo.Location = new Point(117, 35);
            cmbTamanoEquipo.Name = "cmbTamanoEquipo";
            cmbTamanoEquipo.Size = new Size(104, 23);
            cmbTamanoEquipo.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(504, 38);
            label8.Name = "label8";
            label8.Size = new Size(134, 15);
            label8.TabIndex = 2;
            label8.Text = "Lenguajes que dominan";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(241, 38);
            label7.Name = "label7";
            label7.Size = new Size(125, 15);
            label7.TabIndex = 1;
            label7.Text = "Experiencia del Equipo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 38);
            label6.Name = "label6";
            label6.Size = new Size(112, 15);
            label6.TabIndex = 0;
            label6.Text = "Tamaño del Equipo ";
            // 
            // gbresultado
            // 
            gbresultado.Controls.Add(btnVerDetalles);
            gbresultado.Controls.Add(flpTarjetas);
            gbresultado.Controls.Add(lblEstado);
            gbresultado.Dock = DockStyle.Fill;
            gbresultado.Location = new Point(3, 295);
            gbresultado.Name = "gbresultado";
            gbresultado.Size = new Size(752, 405);
            gbresultado.TabIndex = 2;
            gbresultado.TabStop = false;
            gbresultado.Text = "Resultado de la consulta";
            // 
            // btnVerDetalles
            // 
            btnVerDetalles.Dock = DockStyle.Bottom;
            btnVerDetalles.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerDetalles.Location = new Point(3, 371);
            btnVerDetalles.Name = "btnVerDetalles";
            btnVerDetalles.Size = new Size(746, 31);
            btnVerDetalles.TabIndex = 4;
            btnVerDetalles.Text = "Ver Detalles del Stack";
            btnVerDetalles.UseVisualStyleBackColor = true;
            btnVerDetalles.Click += btnVerDetalles_Click_1;
            // 
            // flpTarjetas
            // 
            flpTarjetas.AutoScroll = true;
            flpTarjetas.Dock = DockStyle.Top;
            flpTarjetas.Location = new Point(3, 34);
            flpTarjetas.Name = "flpTarjetas";
            flpTarjetas.Size = new Size(746, 344);
            flpTarjetas.TabIndex = 1;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Dock = DockStyle.Top;
            lblEstado.Location = new Point(3, 19);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(110, 15);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "Esperando consulta";
            // 
            // gbTraza
            // 
            gbTraza.Controls.Add(dgvTraza);
            gbTraza.Dock = DockStyle.Fill;
            gbTraza.Location = new Point(761, 295);
            gbTraza.Name = "gbTraza";
            gbTraza.Size = new Size(500, 405);
            gbTraza.TabIndex = 3;
            gbTraza.TabStop = false;
            gbTraza.Text = "Traza de reglas activadas";
            // 
            // dgvTraza
            // 
            dgvTraza.AllowUserToResizeRows = false;
            dgvTraza.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTraza.Columns.AddRange(new DataGridViewColumn[] { colRegla, colValor, colPrioridad, colVariable });
            dgvTraza.Dock = DockStyle.Fill;
            dgvTraza.Location = new Point(3, 19);
            dgvTraza.Name = "dgvTraza";
            dgvTraza.ReadOnly = true;
            dgvTraza.Size = new Size(494, 383);
            dgvTraza.TabIndex = 0;
            // 
            // colRegla
            // 
            colRegla.HeaderText = "Regla";
            colRegla.Name = "colRegla";
            colRegla.ReadOnly = true;
            // 
            // colValor
            // 
            colValor.HeaderText = "Variable";
            colValor.Name = "colValor";
            colValor.ReadOnly = true;
            // 
            // colPrioridad
            // 
            colPrioridad.HeaderText = "Prioridad";
            colPrioridad.Name = "colPrioridad";
            colPrioridad.ReadOnly = true;
            // 
            // colVariable
            // 
            colVariable.HeaderText = "Valor";
            colVariable.Name = "colVariable";
            colVariable.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 749);
            Controls.Add(tablaPrincipal);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(1024, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StackAdvisor";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tablaPrincipal.ResumeLayout(false);
            panelDerecho.ResumeLayout(false);
            gbAcciones.ResumeLayout(false);
            gbProyecto.ResumeLayout(false);
            gbProyecto.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelIzquierdo.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbRequisitos.ResumeLayout(false);
            gbRequisitos.PerformLayout();
            gbRestricciones.ResumeLayout(false);
            gbRestricciones.PerformLayout();
            gbEquipo.ResumeLayout(false);
            gbEquipo.PerformLayout();
            gbresultado.ResumeLayout(false);
            gbresultado.PerformLayout();
            gbTraza.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTraza).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem inicioToolStripMenuItem;
        private ToolStripMenuItem nuevaConsultaToolStripMenuItem;
        private ToolStripMenuItem resultadoToolStripMenuItem;
        private ToolStripMenuItem historialToolStripMenuItem;
        private ToolStripMenuItem reglasToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel statusBar;
        private TableLayoutPanel tablaPrincipal;
        private Panel panelDerecho;
        private GroupBox gbProyecto;
        private ComboBox cmbComplejidad;
        private Label label2;
        private ComboBox cmbTipoProyecto;
        private Label label1;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private Panel panelIzquierdo;
        private GroupBox gbRestricciones;
        private ComboBox cmbEscalabilidad;
        private Label label9;
        private ComboBox cmbTiempoEntrega;
        private Label label11;
        private ComboBox cmbPresupuesto;
        private Label label10;
        private GroupBox gbEquipo;
        private ComboBox cmbLenguajes;
        private ComboBox cmbExperiencia;
        private ComboBox cmbTamanoEquipo;
        private Label label8;
        private Label label7;
        private Label label6;
        private GroupBox gbRequisitos;
        private ComboBox comboBox1;
        private Label label12;
        private Label label14;
        private ComboBox comboBox2;
        private ComboBox cmbTipoDatos;
        private Label label13;
        private RadioButton rbIaNo;
        private RadioButton rbIaSi;
        private ComboBox cmbPublicoObjetivo;
        private RadioButton rbIaDesc;
        private GroupBox gbAcciones;
        private Button btnEjecutar;
        private Button btnLimpiar;
        private Button btnGuardar;
        private GroupBox gbresultado;
        private FlowLayoutPanel flpTarjetas;
        private Label lblEstado;
        private GroupBox gbTraza;
        private DataGridView dgvTraza;
        private DataGridViewTextBoxColumn colRegla;
        private DataGridViewTextBoxColumn colValor;
        private DataGridViewTextBoxColumn colPrioridad;
        private DataGridViewTextBoxColumn colVariable;
        private Panel panel3;
        private RadioButton rbPagosDesc;
        private RadioButton rbPagosNo;
        private RadioButton rbPagosSi;
        private Label label5;
        private Panel panel2;
        private RadioButton rbTiempoDesc;
        private RadioButton rbTiempoNo;
        private RadioButton rbTiempoSi;
        private Label label4;
        private Panel panel1;
        private RadioButton rbSeoDesc;
        private RadioButton rbSeoNo;
        private RadioButton rbSeoSi;
        private Label label3;
        private GroupBox groupBox1;
        private Label label15;
        private Button btnVerDetalles;
    }
}
