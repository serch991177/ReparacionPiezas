namespace ReparacionPiezasApp.Forms
{
    partial class SolicitarQrForm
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
            dgvAprobados = new DataGridView();
            btnSolicitarQr = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAprobados).BeginInit();
            SuspendLayout();
            // 
            // dgvAprobados
            // 
            dgvAprobados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAprobados.Location = new Point(141, 24);
            dgvAprobados.Name = "dgvAprobados";
            dgvAprobados.RowHeadersWidth = 51;
            dgvAprobados.Size = new Size(523, 239);
            dgvAprobados.TabIndex = 0;
            // 
            // btnSolicitarQr
            // 
            btnSolicitarQr.Location = new Point(141, 299);
            btnSolicitarQr.Name = "btnSolicitarQr";
            btnSolicitarQr.Size = new Size(138, 29);
            btnSolicitarQr.TabIndex = 1;
            btnSolicitarQr.Text = "Solicitar QR";
            btnSolicitarQr.UseVisualStyleBackColor = true;
            btnSolicitarQr.Click += btnSolicitarQr_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(397, 299);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(570, 299);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 3;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // SolicitarQrForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCerrar);
            Controls.Add(btnActualizar);
            Controls.Add(btnSolicitarQr);
            Controls.Add(dgvAprobados);
            Name = "SolicitarQrForm";
            Text = "SolicitarQrForm";
            ((System.ComponentModel.ISupportInitialize)dgvAprobados).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAprobados;
        private Button btnSolicitarQr;
        private Button btnActualizar;
        private Button btnCerrar;
    }
}