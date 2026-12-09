namespace StackAdvisor
{
    partial class FormReglas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvReglas = new DataGridView();
            btnCerrarReglas = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReglas).BeginInit();
            SuspendLayout();
            // 
            // dgvReglas
            // 
            dgvReglas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReglas.Dock = DockStyle.Fill;
            dgvReglas.Location = new Point(0, 0);
            dgvReglas.Name = "dgvReglas";
            dgvReglas.Size = new Size(784, 461);
            dgvReglas.TabIndex = 0;
            // 
            // btnCerrarReglas
            // 
            btnCerrarReglas.Dock = DockStyle.Bottom;
            btnCerrarReglas.Location = new Point(0, 429);
            btnCerrarReglas.Name = "btnCerrarReglas";
            btnCerrarReglas.Size = new Size(784, 32);
            btnCerrarReglas.TabIndex = 1;
            btnCerrarReglas.Text = "Cerrar";
            btnCerrarReglas.UseVisualStyleBackColor = true;
            btnCerrarReglas.Click += btnCerrarReglas_Click_1;
            // 
            // FormReglas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(btnCerrarReglas);
            Controls.Add(dgvReglas);
            Name = "FormReglas";
            Text = "Base de Conocimientos";
            Load += FormReglas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReglas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvReglas;
        private Button btnCerrarReglas;
    }
}