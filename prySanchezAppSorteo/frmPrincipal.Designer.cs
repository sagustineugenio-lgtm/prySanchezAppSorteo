namespace prySanchezAppSorteo
{
    partial class frmPrincipal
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
            btnRegistrar = new Button();
            lblNombre = new Label();
            lblFecha = new Label();
            lblParticipantes = new Label();
            txtNombre = new TextBox();
            txtCantidad = new TextBox();
            dtpFecha = new DateTimePicker();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(126, 195);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(164, 46);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += this.btnRegistrar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(36, 35);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(106, 15);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre del sorteo";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(36, 94);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(94, 15);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha del Sorteo";
            // 
            // lblParticipantes
            // 
            lblParticipantes.AutoSize = true;
            lblParticipantes.Location = new Point(36, 156);
            lblParticipantes.Name = "lblParticipantes";
            lblParticipantes.Size = new Size(142, 15);
            lblParticipantes.TabIndex = 3;
            lblParticipantes.Text = "Cantidad de participantes";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(185, 29);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 23);
            txtNombre.TabIndex = 4;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(185, 148);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(67, 23);
            txtCantidad.TabIndex = 6;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(185, 88);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 7;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(415, 266);
            Controls.Add(dtpFecha);
            Controls.Add(txtCantidad);
            Controls.Add(txtNombre);
            Controls.Add(lblParticipantes);
            Controls.Add(lblFecha);
            Controls.Add(lblNombre);
            Controls.Add(btnRegistrar);
            Name = "frmPrincipal";
            Text = "Sorteo Pagina Principal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Label lblNombre;
        private Label lblFecha;
        private Label lblParticipantes;
        private TextBox txtNombre;
        private TextBox txtCantidad;
        private DateTimePicker dtpFecha;
    }
}
