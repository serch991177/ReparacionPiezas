namespace ReparacionPiezasApp.Forms
{
    partial class AdminPresupuestoForm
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
            txtMonto = new TextBox();
            txtDetalle = new TextBox();
            btnEnviarPresupuesto = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).BeginInit();
            SuspendLayout();
            // 
            // dgvOrdenes
            // 
            dgvOrdenes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrdenes.Location = new Point(85, 16);
            dgvOrdenes.Name = "dgvOrdenes";
            dgvOrdenes.RowHeadersWidth = 51;
            dgvOrdenes.Size = new Size(520, 201);
            dgvOrdenes.TabIndex = 0;
            dgvOrdenes.CellContentClick += dgvOrdenes_CellContentClick;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(65, 270);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(125, 27);
            txtMonto.TabIndex = 1;
            // 
            // txtDetalle
            // 
            txtDetalle.Location = new Point(235, 270);
            txtDetalle.Multiline = true;
            txtDetalle.Name = "txtDetalle";
            txtDetalle.Size = new Size(201, 43);
            txtDetalle.TabIndex = 2;
            // 
            // btnEnviarPresupuesto
            // 
            btnEnviarPresupuesto.Location = new Point(65, 340);
            btnEnviarPresupuesto.Name = "btnEnviarPresupuesto";
            btnEnviarPresupuesto.Size = new Size(142, 29);
            btnEnviarPresupuesto.TabIndex = 3;
            btnEnviarPresupuesto.Text = "Enviar Presupuesto";
            btnEnviarPresupuesto.UseVisualStyleBackColor = true;
            btnEnviarPresupuesto.Click += btnEnviarPresupuesto_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(235, 340);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(125, 29);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(441, 340);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 233);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 6;
            label1.Text = "Monto";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(235, 233);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 7;
            label2.Text = "Detalle";
            // 
            // AdminPresupuestoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCerrar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEnviarPresupuesto);
            Controls.Add(txtDetalle);
            Controls.Add(txtMonto);
            Controls.Add(dgvOrdenes);
            Name = "AdminPresupuestoForm";
            Text = "AdminPresupuestoForm";
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrdenes;
        private TextBox txtMonto;
        private TextBox txtDetalle;
        private Button btnEnviarPresupuesto;
        private Button btnActualizar;
        private Button btnCerrar;
        private Label label1;
        private Label label2;
    }
}