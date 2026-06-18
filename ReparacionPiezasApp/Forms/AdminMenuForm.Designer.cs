namespace ReparacionPiezasApp.Forms
{
    partial class AdminMenuForm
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
            btnVerOrdenes = new Button();
            btnPresupuesto = new Button();
            btnActualizarEstado = new Button();
            btnHistorial = new Button();
            btnCerrarSesion = new Button();
            SuspendLayout();
            // 
            // btnVerOrdenes
            // 
            btnVerOrdenes.Location = new Point(310, 57);
            btnVerOrdenes.Name = "btnVerOrdenes";
            btnVerOrdenes.Size = new Size(127, 29);
            btnVerOrdenes.TabIndex = 0;
            btnVerOrdenes.Text = "Ver Ordenes";
            btnVerOrdenes.UseVisualStyleBackColor = true;
            btnVerOrdenes.Click += btnVerOrdenes_Click;
            // 
            // btnPresupuesto
            // 
            btnPresupuesto.Location = new Point(200, 134);
            btnPresupuesto.Name = "btnPresupuesto";
            btnPresupuesto.Size = new Size(109, 29);
            btnPresupuesto.TabIndex = 1;
            btnPresupuesto.Text = "Presupuesto";
            btnPresupuesto.UseVisualStyleBackColor = true;
            btnPresupuesto.Click += btnPresupuesto_Click;
            // 
            // btnActualizarEstado
            // 
            btnActualizarEstado.Location = new Point(415, 134);
            btnActualizarEstado.Name = "btnActualizarEstado";
            btnActualizarEstado.Size = new Size(142, 29);
            btnActualizarEstado.TabIndex = 2;
            btnActualizarEstado.Text = "Actualizar Estado";
            btnActualizarEstado.UseVisualStyleBackColor = true;
            btnActualizarEstado.Click += btnActualizarEstado_Click;
            // 
            // btnHistorial
            // 
            btnHistorial.Location = new Point(200, 228);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Size = new Size(94, 29);
            btnHistorial.TabIndex = 3;
            btnHistorial.Text = "Historial";
            btnHistorial.UseVisualStyleBackColor = true;
            btnHistorial.Click += btnHistorial_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(415, 228);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(94, 29);
            btnCerrarSesion.TabIndex = 4;
            btnCerrarSesion.Text = "Cerrar Sesion";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // AdminMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCerrarSesion);
            Controls.Add(btnHistorial);
            Controls.Add(btnActualizarEstado);
            Controls.Add(btnPresupuesto);
            Controls.Add(btnVerOrdenes);
            Name = "AdminMenuForm";
            Text = "AdminMenuForm";
            ResumeLayout(false);
        }

        #endregion

        private Button btnVerOrdenes;
        private Button btnPresupuesto;
        private Button btnActualizarEstado;
        private Button btnHistorial;
        private Button btnCerrarSesion;
    }
}