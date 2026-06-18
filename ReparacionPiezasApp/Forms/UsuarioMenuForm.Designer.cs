namespace ReparacionPiezasApp.Forms
{
    partial class UsuarioMenuForm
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
            btnCrearOrden = new Button();
            btnPresupuesto = new Button();
            btnSolicitarQr = new Button();
            btnEstadoPieza = new Button();
            btnCerrarSesion = new Button();
            SuspendLayout();
            // 
            // btnCrearOrden
            // 
            btnCrearOrden.Location = new Point(313, 81);
            btnCrearOrden.Name = "btnCrearOrden";
            btnCrearOrden.Size = new Size(136, 29);
            btnCrearOrden.TabIndex = 0;
            btnCrearOrden.Text = "Crear Orden";
            btnCrearOrden.UseVisualStyleBackColor = true;
            btnCrearOrden.Click += btnCrearOrden_Click;
            // 
            // btnPresupuesto
            // 
            btnPresupuesto.Location = new Point(159, 152);
            btnPresupuesto.Name = "btnPresupuesto";
            btnPresupuesto.Size = new Size(122, 29);
            btnPresupuesto.TabIndex = 1;
            btnPresupuesto.Text = "Presupuesto";
            btnPresupuesto.UseVisualStyleBackColor = true;
            btnPresupuesto.Click += btnPresupuesto_Click;
            // 
            // btnSolicitarQr
            // 
            btnSolicitarQr.Location = new Point(454, 165);
            btnSolicitarQr.Name = "btnSolicitarQr";
            btnSolicitarQr.Size = new Size(110, 29);
            btnSolicitarQr.TabIndex = 2;
            btnSolicitarQr.Text = "Solicitar Qr";
            btnSolicitarQr.UseVisualStyleBackColor = true;
            btnSolicitarQr.Click += btnSolicitarQr_Click;
            // 
            // btnEstadoPieza
            // 
            btnEstadoPieza.Location = new Point(159, 230);
            btnEstadoPieza.Name = "btnEstadoPieza";
            btnEstadoPieza.Size = new Size(122, 29);
            btnEstadoPieza.TabIndex = 3;
            btnEstadoPieza.Text = "Estado Pieza";
            btnEstadoPieza.UseVisualStyleBackColor = true;
            btnEstadoPieza.Click += btnEstadoPieza_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(454, 230);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(110, 29);
            btnCerrarSesion.TabIndex = 4;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // UsuarioMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCerrarSesion);
            Controls.Add(btnEstadoPieza);
            Controls.Add(btnSolicitarQr);
            Controls.Add(btnPresupuesto);
            Controls.Add(btnCrearOrden);
            Name = "UsuarioMenuForm";
            Text = "UsuarioMenuForm";
            ResumeLayout(false);
        }

        #endregion

        private Button btnCrearOrden;
        private Button btnPresupuesto;
        private Button btnSolicitarQr;
        private Button btnEstadoPieza;
        private Button btnCerrarSesion;
    }
}