namespace ReparacionPiezasApp.Forms
{
    partial class MisPresupuestosForm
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
            dgvPresupuestos = new DataGridView();
            btnAprobar = new Button();
            btnDenegar = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPresupuestos).BeginInit();
            SuspendLayout();
            // 
            // dgvPresupuestos
            // 
            dgvPresupuestos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPresupuestos.Location = new Point(33, 12);
            dgvPresupuestos.Name = "dgvPresupuestos";
            dgvPresupuestos.RowHeadersWidth = 51;
            dgvPresupuestos.Size = new Size(545, 257);
            dgvPresupuestos.TabIndex = 0;
            // 
            // btnAprobar
            // 
            btnAprobar.Location = new Point(33, 294);
            btnAprobar.Name = "btnAprobar";
            btnAprobar.Size = new Size(94, 29);
            btnAprobar.TabIndex = 1;
            btnAprobar.Text = "Aprobar";
            btnAprobar.UseVisualStyleBackColor = true;
            btnAprobar.Click += btnAprobar_Click;
            // 
            // btnDenegar
            // 
            btnDenegar.Location = new Point(181, 294);
            btnDenegar.Name = "btnDenegar";
            btnDenegar.Size = new Size(94, 29);
            btnDenegar.TabIndex = 2;
            btnDenegar.Text = "Denegar";
            btnDenegar.UseVisualStyleBackColor = true;
            btnDenegar.Click += btnDenegar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(318, 294);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(484, 294);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // MisPresupuestosForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCerrar);
            Controls.Add(btnActualizar);
            Controls.Add(btnDenegar);
            Controls.Add(btnAprobar);
            Controls.Add(dgvPresupuestos);
            Name = "MisPresupuestosForm";
            Text = "MisPresupuestosForm";
            ((System.ComponentModel.ISupportInitialize)dgvPresupuestos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvPresupuestos;
        private Button btnAprobar;
        private Button btnDenegar;
        private Button btnActualizar;
        private Button btnCerrar;
    }
}