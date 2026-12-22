using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticaTimer
{
    public partial class Form1 : Form
    {
        private int restante = 10;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            restante = 10; // Reinicia la cuenta
            lblTiempo.Text = restante.ToString();
            timer1.Start(); // Enciende el reloj
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop(); // Pausa el reloj
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            restante--;
            lblTiempo.Text = restante.ToString();

            if (restante == 0)
            {
                timer1.Stop(); // Evita que baje a negativos
                MessageBox.Show("¡Tiempo!");
            }
        }
    }
}
