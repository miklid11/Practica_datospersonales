using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/// <summary>
/// NAHR 16042026
/// Formulario de datos peronales, intereses y deportes
/// </summary>

namespace Practica_datospersonales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Resumen_Click(object sender, EventArgs e)
        {
           
        {
            
            if (txtNombre.Text == "" || txtApellidoP.Text == "" || txtApellidoM.Text == "" ||
                (!TiroalArco.Checked && !Futbol.Checked && !PatinajeArtistico.Checked) ||
                (!Basico.Checked && !Medio.Checked && !Alto.Checked))
            {
                MessageBox.Show("Favor de llenar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            string nombreCompleto = txtNombre.Text + " " + txtApellidoP.Text + " " + txtApellidoM.Text;

            
            string intereses = "";

            if (Cocinar.Checked) intereses += "Cocinar, ";
            if (Dibujar.Checked) intereses += "Dibujar, ";
            if (Baile.Checked) intereses += "Baile, ";
            if (Dormir.Checked) intereses += "Dormir, ";
            if (Leer.Checked) intereses += "Leer, ";
            if (Cantar.Checked) intereses += "Cantar, ";

            if (intereses == "")
            {
                MessageBox.Show("Favor de seleccionar al menos un interés", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            intereses = intereses.TrimEnd(',', ' ');

            
            string deporte = "";
            if (TiroalArco.Checked) deporte = "Tiro al Arco";
            if (Futbol.Checked) deporte = "Fútbol";
            if (PatinajeArtistico.Checked) deporte = "Patinaje Artístico";

            
            string nivel = "";
            if (Basico.Checked) nivel = "Básico";
            if (Medio.Checked) nivel = "Medio";
            if (Alto.Checked) nivel = "Alto";

            
            MessageBox.Show(
                "DATOS INGRESADOS\n\n" +
                "Nombre: " + nombreCompleto + "\n\n" +
                "Intereses: " + intereses + "\n\n" +
                "Deporte: " + deporte + "\n" +
                "Nivel: " + nivel,
                "Resumen"
            );
        }
    }
    }
}
