using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(Textnota1.Text); // aqui estamos guardando una variable utilizando nuestr 
            byte nota2 = byte.Parse(Textnota2.Text); // aqui estamos guardando una variable utilizando nuestr
            byte nota3 = byte.Parse(Textnota3.Text); // aqui estamos guardando una variable utilizando nuestr
            float promedio = ((nota1 + nota2 + nota3) / 3); // esta es la formula de nuestro promedio 
            Message.Show("El resultado es " + promedio); // Muestra el mensaje en pantallla
        }
    }
}
