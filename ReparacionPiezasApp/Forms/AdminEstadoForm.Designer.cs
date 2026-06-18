namespace ReparacionPiezasApp.Forms
{
    partial class AdminEstadoForm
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
            dgvOrdenes = new DataGridView();
            cmbEstadoPieza = new ComboBox();
            btnActualizarEstado = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).BeginInit();
            SuspendLayout();
            // 
            // dgvOrdenes
            // 
            dgvOrdenes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrdenes.Location = new Point(141, 8);
            dgvOrdenes.Name = "dgvOrdenes";
            dgvOrdenes.RowHeadersWidth = 51;
            dgvOrdenes.Size = new Size(526, 234);
            dgvOrdenes.TabIndex = 0;
            // 
            // cmbEstadoPieza
            // 
            cmbEstadoPieza.FormattingEnabled = true;
            cmbEstadoPieza.Location = new Point(320, 270);
            cmbEstadoPieza.Name = "cmbEstadoPieza";
            cmbEstadoPieza.Size = new Size(151, 28);
            cmbEstadoPieza.TabIndex = 1;
            // 
            // btnActualizarEstado
            // 
            btnActualizarEstado.Location = new Point(141, 321);
            btnActualizarEstado.Name = "btnActualizarEstado";
            btnActualizarEstado.Size = new Size(146, 29);
            btnActualizarEstado.TabIndex = 2;
            btnActualizarEstado.Text = "Actualizar Estado";
            btnActualizarEstado.UseVisualStyleBackColor = true;
            btnActualizarEstado.Click += btnActualizarEstado_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(377, 321);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(573, 321);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(141, 270);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 5;
            label1.Text = "Estado";
            // 
            // AdminEstadoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnCerrar);
            Controls.Add(btnActualizar);
            Controls.Add(btnActualizarEstado);
            Controls.Add(cmbEstadoPieza);
            Controls.Add(dgvOrdenes);
            Name = "AdminEstadoForm";
            Text = "AdminEstadoForm";
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrdenes;
        private ComboBox cmbEstadoPieza;
        private Button btnActualizarEstado;
        private Button btnActualizar;
        private Button btnCerrar;
        private Label label1;
    }
}