namespace ReparacionPiezasApp.Forms
{
    partial class CrearOrdenForm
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
            cmbMaterial = new ComboBox();
            txtNombrePieza = new TextBox();
            txtDescripcion = new TextBox();
            picPieza = new PictureBox();
            btnSubirImagen = new Button();
            btnEnviar = new Button();
            btnCerrar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)picPieza).BeginInit();
            SuspendLayout();
            // 
            // cmbMaterial
            // 
            cmbMaterial.FormattingEnabled = true;
            cmbMaterial.Location = new Point(366, 62);
            cmbMaterial.Name = "cmbMaterial";
            cmbMaterial.Size = new Size(151, 28);
            cmbMaterial.TabIndex = 0;
            cmbMaterial.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // txtNombrePieza
            // 
            txtNombrePieza.Location = new Point(366, 117);
            txtNombrePieza.Name = "txtNombrePieza";
            txtNombrePieza.Size = new Size(125, 27);
            txtNombrePieza.TabIndex = 1;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(366, 169);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(125, 34);
            txtDescripcion.TabIndex = 2;
            // 
            // picPieza
            // 
            picPieza.Location = new Point(366, 241);
            picPieza.Name = "picPieza";
            picPieza.Size = new Size(125, 62);
            picPieza.SizeMode = PictureBoxSizeMode.Zoom;
            picPieza.TabIndex = 3;
            picPieza.TabStop = false;
            // 
            // btnSubirImagen
            // 
            btnSubirImagen.Location = new Point(205, 335);
            btnSubirImagen.Name = "btnSubirImagen";
            btnSubirImagen.Size = new Size(122, 29);
            btnSubirImagen.TabIndex = 4;
            btnSubirImagen.Text = "Subir Imagen";
            btnSubirImagen.UseVisualStyleBackColor = true;
            btnSubirImagen.Click += btnSubirImagen_Click;
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(366, 335);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(94, 29);
            btnEnviar.TabIndex = 5;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(499, 335);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(149, 29);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(249, 62);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 7;
            label1.Text = "Material";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(249, 117);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 8;
            label2.Text = "Nombre Pieza";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(249, 169);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 9;
            label3.Text = "Descripcion";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(249, 241);
            label4.Name = "label4";
            label4.Size = new Size(59, 20);
            label4.TabIndex = 10;
            label4.Text = "Imagen";
            // 
            // CrearOrdenForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCerrar);
            Controls.Add(btnEnviar);
            Controls.Add(btnSubirImagen);
            Controls.Add(picPieza);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombrePieza);
            Controls.Add(cmbMaterial);
            Name = "CrearOrdenForm";
            Text = "CrearOrdenForm";
            ((System.ComponentModel.ISupportInitialize)picPieza).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMaterial;
        private TextBox txtNombrePieza;
        private TextBox txtDescripcion;
        private PictureBox picPieza;
        private Button btnSubirImagen;
        private Button btnEnviar;
        private Button btnCerrar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}