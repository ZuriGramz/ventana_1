using System.Diagnostics.Eventing.Reader;

namespace Ventana1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void inicio1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("¡Hola! ¿Como estas?");
        }

        private void inicio1_MouseMove(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Me despertaste");
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            //e es capturador de eventos 
            //Key char sirve para identificar una tabla presionada
            //MessageBox.Show(" " + Convert.ToInt32(e.KeyChar));
            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                //MessageBox.Show("Acabas de presionar ENTER");
                txtValor.Text = "Acabas de presionar ENTER";
            }
            else if (Convert.ToInt32(e.KeyChar) == 100)
            {
                txtValor.Text = "Acabas de presionar d minuscula";
            }
            else if (Convert.ToInt32(e.KeyChar) == 57)
            {
                txtValor.Text = "Acabas de presionar el numero 9 ";
            }

            /*if (e.KeyChar == + 'a')
            {
                MessageBox.Show("Presionaste la a minúscula");
            }
            else if (e.KeyChar == 'A')
            {
                MessageBox.Show("Presionaste la A Máyuscula");
            }*/


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
