namespace ReparacionPiezasApp.Forms
{
    partial class HistorialForm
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
            dgvHistorialOrdenes = new DataGridView();
            dgvHistorialUsuarios = new DataGridView();
            btnActualizar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialOrdenes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialUsuarios).BeginInit();
            SuspendLayout();
            // 
            // dgvHistorialOrdenes
            // 
            dgvHistorialOrdenes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorialOrdenes.Location = new Point(41, 24);
            dgvHistorialOrdenes.Name = "dgvHistorialOrdenes";
            dgvHistorialOrdenes.RowHeadersWidth = 51;
            dgvHistorialOrdenes.Size = new Size(522, 252);
            dgvHistorialOrdenes.TabIndex = 0;
            // 
            // dgvHistorialUsuarios
            // 
            dgvHistorialUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorialUsuarios.Location = new Point(737, 24);
            dgvHistorialUsuarios.Name = "dgvHistorialUsuarios";
            dgvHistorialUsuarios.RowHeadersWidth = 51;
            dgvHistorialUsuarios.Size = new Size(483, 252);
            dgvHistorialUsuarios.TabIndex = 1;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(438, 371);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(686, 371);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 3;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // HistorialForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1274, 523);
            Controls.Add(btnCerrar);
            Controls.Add(btnActualizar);
            Controls.Add(dgvHistorialUsuarios);
            Controls.Add(dgvHistorialOrdenes);
            Name = "HistorialForm";
            Text = "HistorialForm";
            ((System.ComponentModel.ISupportInitialize)dgvHistorialOrdenes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvHistorialOrdenes;
        private DataGridView dgvHistorialUsuarios;
        private Button btnActualizar;
        private Button btnCerrar;
    }
}