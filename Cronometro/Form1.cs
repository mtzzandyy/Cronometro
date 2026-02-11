using System.Windows.Forms.VisualStyles;

namespace Cronometro
{
    public partial class Form1 : Form
    {
        int segundos = 0;
        int minutos = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void tmrCronometro_Tick(object sender, EventArgs e)
        {
            segundos += 1;

            if (segundos == 60)
            {
                minutos += 1;
                segundos = 0;
            }

            lblCronometro.Text = $"{minutos:00}:{segundos:00}";
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            tmrCronometro.Start();
            tmrCronometro.Enabled = true;
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            tmrCronometro.Stop();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            minutos = 0;
            segundos = 0;
            lblCronometro.Text = "00:00";
        }
    }
}
