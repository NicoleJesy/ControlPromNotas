using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlPromNotas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void btnProcesar_Click(object sender, EventArgs e)
        {
             //OBJETO DE LA CLASE PROMEDIO 
             Promedio objP = new Promedio();

            //ENVIANDO LOS VALORES A LA CLASE 
            objP.Alumno = txtAlumno.Text;
            objP.Nota1 = int.Parse(txtNota1.Text);
            objP.Nota2 = int.Parse(txtNota2.Text);
            objP.Nota3 = int.Parse(txtNota3.Text);

            //IMPRIMIENDO LOS VALORES
            lblPromedio.Text=objP.calculaPromedio().ToString("0.00");
            lblMasBaja.Text = objP.MasBaja().ToString("0.00");
            lblCondicion.Text = objP.asignacionCondicion();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtAlumno.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            txtNota4.Clear();

        }
    }
}
