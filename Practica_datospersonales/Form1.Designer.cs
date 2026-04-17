namespace Practica_datospersonales
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Nombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.ApellidoP = new System.Windows.Forms.Label();
            this.ApellidoM = new System.Windows.Forms.Label();
            this.txtApellidoP = new System.Windows.Forms.TextBox();
            this.txtApellidoM = new System.Windows.Forms.TextBox();
            this.DatosPersonales = new System.Windows.Forms.GroupBox();
            this.Intereses = new System.Windows.Forms.GroupBox();
            this.Cantar = new System.Windows.Forms.CheckBox();
            this.Dormir = new System.Windows.Forms.CheckBox();
            this.Dibujar = new System.Windows.Forms.CheckBox();
            this.Leer = new System.Windows.Forms.CheckBox();
            this.Baile = new System.Windows.Forms.CheckBox();
            this.Cocinar = new System.Windows.Forms.CheckBox();
            this.Deporte = new System.Windows.Forms.GroupBox();
            this.TiroalArco = new System.Windows.Forms.RadioButton();
            this.Futbol = new System.Windows.Forms.RadioButton();
            this.PatinajeArtistico = new System.Windows.Forms.RadioButton();
            this.Basico = new System.Windows.Forms.RadioButton();
            this.Medio = new System.Windows.Forms.RadioButton();
            this.Alto = new System.Windows.Forms.RadioButton();
            this.Nivel = new System.Windows.Forms.GroupBox();
            this.Resumen = new System.Windows.Forms.Button();
            this.DatosPersonales.SuspendLayout();
            this.Intereses.SuspendLayout();
            this.Deporte.SuspendLayout();
            this.Nivel.SuspendLayout();
            this.SuspendLayout();
            // 
            // Nombre
            // 
            this.Nombre.AutoSize = true;
            this.Nombre.Location = new System.Drawing.Point(9, 18);
            this.Nombre.Name = "Nombre";
            this.Nombre.Size = new System.Drawing.Size(44, 13);
            this.Nombre.TabIndex = 0;
            this.Nombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(11, 41);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(61, 20);
            this.txtNombre.TabIndex = 1;
            // 
            // ApellidoP
            // 
            this.ApellidoP.AutoSize = true;
            this.ApellidoP.Location = new System.Drawing.Point(9, 64);
            this.ApellidoP.Name = "ApellidoP";
            this.ApellidoP.Size = new System.Drawing.Size(84, 13);
            this.ApellidoP.TabIndex = 2;
            this.ApellidoP.Text = "Apellido Paterno";
            // 
            // ApellidoM
            // 
            this.ApellidoM.AutoSize = true;
            this.ApellidoM.Location = new System.Drawing.Point(9, 103);
            this.ApellidoM.Name = "ApellidoM";
            this.ApellidoM.Size = new System.Drawing.Size(86, 13);
            this.ApellidoM.TabIndex = 3;
            this.ApellidoM.Text = "Apellido Materno";
            // 
            // txtApellidoP
            // 
            this.txtApellidoP.Location = new System.Drawing.Point(12, 80);
            this.txtApellidoP.Name = "txtApellidoP";
            this.txtApellidoP.Size = new System.Drawing.Size(85, 20);
            this.txtApellidoP.TabIndex = 4;
            // 
            // txtApellidoM
            // 
            this.txtApellidoM.Location = new System.Drawing.Point(12, 119);
            this.txtApellidoM.Name = "txtApellidoM";
            this.txtApellidoM.Size = new System.Drawing.Size(79, 20);
            this.txtApellidoM.TabIndex = 5;
            // 
            // DatosPersonales
            // 
            this.DatosPersonales.Controls.Add(this.txtApellidoM);
            this.DatosPersonales.Controls.Add(this.txtApellidoP);
            this.DatosPersonales.Controls.Add(this.ApellidoM);
            this.DatosPersonales.Controls.Add(this.ApellidoP);
            this.DatosPersonales.Controls.Add(this.txtNombre);
            this.DatosPersonales.Controls.Add(this.Nombre);
            this.DatosPersonales.Location = new System.Drawing.Point(17, 8);
            this.DatosPersonales.Name = "DatosPersonales";
            this.DatosPersonales.Size = new System.Drawing.Size(125, 162);
            this.DatosPersonales.TabIndex = 6;
            this.DatosPersonales.TabStop = false;
            this.DatosPersonales.Text = "Datos Personales";
            // 
            // Intereses
            // 
            this.Intereses.Controls.Add(this.Cantar);
            this.Intereses.Controls.Add(this.Dormir);
            this.Intereses.Controls.Add(this.Dibujar);
            this.Intereses.Controls.Add(this.Leer);
            this.Intereses.Controls.Add(this.Baile);
            this.Intereses.Controls.Add(this.Cocinar);
            this.Intereses.Location = new System.Drawing.Point(160, 8);
            this.Intereses.Name = "Intereses";
            this.Intereses.Size = new System.Drawing.Size(216, 116);
            this.Intereses.TabIndex = 7;
            this.Intereses.TabStop = false;
            this.Intereses.Text = "Intereses";
            // 
            // Cantar
            // 
            this.Cantar.AutoSize = true;
            this.Cantar.Location = new System.Drawing.Point(97, 74);
            this.Cantar.Name = "Cantar";
            this.Cantar.Size = new System.Drawing.Size(57, 17);
            this.Cantar.TabIndex = 5;
            this.Cantar.Text = "Cantar";
            this.Cantar.UseVisualStyleBackColor = true;
            // 
            // Dormir
            // 
            this.Dormir.AutoSize = true;
            this.Dormir.Location = new System.Drawing.Point(97, 48);
            this.Dormir.Name = "Dormir";
            this.Dormir.Size = new System.Drawing.Size(56, 17);
            this.Dormir.TabIndex = 4;
            this.Dormir.Text = "Dormir";
            this.Dormir.UseVisualStyleBackColor = true;
            // 
            // Dibujar
            // 
            this.Dibujar.AutoSize = true;
            this.Dibujar.Location = new System.Drawing.Point(97, 25);
            this.Dibujar.Name = "Dibujar";
            this.Dibujar.Size = new System.Drawing.Size(59, 17);
            this.Dibujar.TabIndex = 3;
            this.Dibujar.Text = "Dibujar";
            this.Dibujar.UseVisualStyleBackColor = true;
            // 
            // Leer
            // 
            this.Leer.AutoSize = true;
            this.Leer.Location = new System.Drawing.Point(11, 74);
            this.Leer.Name = "Leer";
            this.Leer.Size = new System.Drawing.Size(47, 17);
            this.Leer.TabIndex = 2;
            this.Leer.Text = "Leer";
            this.Leer.UseVisualStyleBackColor = true;
            // 
            // Baile
            // 
            this.Baile.AutoSize = true;
            this.Baile.Location = new System.Drawing.Point(11, 48);
            this.Baile.Name = "Baile";
            this.Baile.Size = new System.Drawing.Size(49, 17);
            this.Baile.TabIndex = 1;
            this.Baile.Text = "Baile";
            this.Baile.UseVisualStyleBackColor = true;
            // 
            // Cocinar
            // 
            this.Cocinar.AutoSize = true;
            this.Cocinar.Location = new System.Drawing.Point(11, 25);
            this.Cocinar.Name = "Cocinar";
            this.Cocinar.Size = new System.Drawing.Size(62, 17);
            this.Cocinar.TabIndex = 0;
            this.Cocinar.Text = "Cocinar";
            this.Cocinar.UseVisualStyleBackColor = true;
            // 
            // Deporte
            // 
            this.Deporte.Controls.Add(this.PatinajeArtistico);
            this.Deporte.Controls.Add(this.Futbol);
            this.Deporte.Controls.Add(this.TiroalArco);
            this.Deporte.Location = new System.Drawing.Point(23, 176);
            this.Deporte.Name = "Deporte";
            this.Deporte.Size = new System.Drawing.Size(118, 128);
            this.Deporte.TabIndex = 8;
            this.Deporte.TabStop = false;
            this.Deporte.Text = "Deporte";
            // 
            // TiroalArco
            // 
            this.TiroalArco.AutoSize = true;
            this.TiroalArco.Location = new System.Drawing.Point(15, 22);
            this.TiroalArco.Name = "TiroalArco";
            this.TiroalArco.Size = new System.Drawing.Size(79, 17);
            this.TiroalArco.TabIndex = 0;
            this.TiroalArco.TabStop = true;
            this.TiroalArco.Text = "Tiro al Arco";
            this.TiroalArco.UseVisualStyleBackColor = true;
            // 
            // Futbol
            // 
            this.Futbol.AutoSize = true;
            this.Futbol.Location = new System.Drawing.Point(16, 52);
            this.Futbol.Name = "Futbol";
            this.Futbol.Size = new System.Drawing.Size(54, 17);
            this.Futbol.TabIndex = 1;
            this.Futbol.TabStop = true;
            this.Futbol.Text = "Futbol";
            this.Futbol.UseVisualStyleBackColor = true;
            // 
            // PatinajeArtistico
            // 
            this.PatinajeArtistico.AutoSize = true;
            this.PatinajeArtistico.Location = new System.Drawing.Point(15, 86);
            this.PatinajeArtistico.Name = "PatinajeArtistico";
            this.PatinajeArtistico.Size = new System.Drawing.Size(103, 17);
            this.PatinajeArtistico.TabIndex = 2;
            this.PatinajeArtistico.TabStop = true;
            this.PatinajeArtistico.Text = "Patinaje Artistico";
            this.PatinajeArtistico.UseVisualStyleBackColor = true;
            // 
            // Basico
            // 
            this.Basico.AutoSize = true;
            this.Basico.Location = new System.Drawing.Point(23, 19);
            this.Basico.Name = "Basico";
            this.Basico.Size = new System.Drawing.Size(57, 17);
            this.Basico.TabIndex = 9;
            this.Basico.TabStop = true;
            this.Basico.Text = "Basico";
            this.Basico.UseVisualStyleBackColor = true;
            // 
            // Medio
            // 
            this.Medio.AutoSize = true;
            this.Medio.Location = new System.Drawing.Point(24, 49);
            this.Medio.Name = "Medio";
            this.Medio.Size = new System.Drawing.Size(54, 17);
            this.Medio.TabIndex = 10;
            this.Medio.TabStop = true;
            this.Medio.Text = "Medio";
            this.Medio.UseVisualStyleBackColor = true;
            // 
            // Alto
            // 
            this.Alto.AutoSize = true;
            this.Alto.Location = new System.Drawing.Point(25, 80);
            this.Alto.Name = "Alto";
            this.Alto.Size = new System.Drawing.Size(43, 17);
            this.Alto.TabIndex = 11;
            this.Alto.TabStop = true;
            this.Alto.Text = "Alto";
            this.Alto.UseVisualStyleBackColor = true;
            // 
            // Nivel
            // 
            this.Nivel.Controls.Add(this.Alto);
            this.Nivel.Controls.Add(this.Medio);
            this.Nivel.Controls.Add(this.Basico);
            this.Nivel.Location = new System.Drawing.Point(183, 180);
            this.Nivel.Name = "Nivel";
            this.Nivel.Size = new System.Drawing.Size(132, 123);
            this.Nivel.TabIndex = 12;
            this.Nivel.TabStop = false;
            this.Nivel.Text = "Nivel";
            // 
            // Resumen
            // 
            this.Resumen.Location = new System.Drawing.Point(359, 209);
            this.Resumen.Name = "Resumen";
            this.Resumen.Size = new System.Drawing.Size(82, 35);
            this.Resumen.TabIndex = 13;
            this.Resumen.Text = "Resumen";
            this.Resumen.UseVisualStyleBackColor = true;
            this.Resumen.Click += new System.EventHandler(this.Resumen_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Resumen);
            this.Controls.Add(this.Nivel);
            this.Controls.Add(this.Deporte);
            this.Controls.Add(this.Intereses);
            this.Controls.Add(this.DatosPersonales);
            this.Name = "Form1";
            this.Text = "Form1";
            this.DatosPersonales.ResumeLayout(false);
            this.DatosPersonales.PerformLayout();
            this.Intereses.ResumeLayout(false);
            this.Intereses.PerformLayout();
            this.Deporte.ResumeLayout(false);
            this.Deporte.PerformLayout();
            this.Nivel.ResumeLayout(false);
            this.Nivel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label Nombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label ApellidoP;
        private System.Windows.Forms.Label ApellidoM;
        private System.Windows.Forms.TextBox txtApellidoP;
        private System.Windows.Forms.TextBox txtApellidoM;
        private System.Windows.Forms.GroupBox DatosPersonales;
        private System.Windows.Forms.GroupBox Intereses;
        private System.Windows.Forms.CheckBox Cantar;
        private System.Windows.Forms.CheckBox Dormir;
        private System.Windows.Forms.CheckBox Dibujar;
        private System.Windows.Forms.CheckBox Leer;
        private System.Windows.Forms.CheckBox Baile;
        private System.Windows.Forms.CheckBox Cocinar;
        private System.Windows.Forms.GroupBox Deporte;
        private System.Windows.Forms.RadioButton PatinajeArtistico;
        private System.Windows.Forms.RadioButton Futbol;
        private System.Windows.Forms.RadioButton TiroalArco;
        private System.Windows.Forms.RadioButton Basico;
        private System.Windows.Forms.RadioButton Medio;
        private System.Windows.Forms.RadioButton Alto;
        private System.Windows.Forms.GroupBox Nivel;
        private System.Windows.Forms.Button Resumen;
    }
}

