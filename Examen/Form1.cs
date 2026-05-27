using System.Diagnostics.Eventing.Reader;

namespace Examen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Textusuario.Text == "admin" && Textcontra.Text == "123")
            {
                this.Hide();
                Form2 app = new Form2();
            }
            else
            {
                MessageBox.Show("Datos Incorrectos");
            }
        }
    }
}
