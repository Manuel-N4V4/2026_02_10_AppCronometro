namespace _2026_02_10_AppCronometro
{
    public partial class Form1 : Form
    {
        int horas;
        int minutos;
        int segundos;
        public Form1()
        {
            MessageBox.Show("Nombre: Juan Manuel Vielma Navarro","Trabajo realizado por el alumno:");
            horas = 0;
            minutos = 0;
            segundos = 0;
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            timer1.Interval = 1000;
            segundos++;

            if(segundos == 60)
            {
                minutos++;
                segundos = 0;
            }
            if(minutos == 60)
            {
                horas++;
                minutos = 0;
                segundos = 0;
            }

            textBox1.Text = horas.ToString();
            textBox2.Text = minutos.ToString();
            textBox3.Text = segundos.ToString();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void btnIniciar_Click_1(object sender, EventArgs e)
        {
            // Codigo del boton del GUI -> Iniciar
            timer1.Start();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            // RAZON POR LA QUE NO COLOCO EL NOMBRE DE LOS TextBox es porque arroja ERROR cuando lo intento GUARDAR, a lo que mejor colocare con el nombre que viene por defecto
            
            // HORAS
            textBox1.Text = "00";
            // MINUTOS
            textBox2.Text = "00";
            // SEGUNDOS
            textBox3.Text = "00";
            timer1.Stop();
            horas = 0;
            minutos = 0;
            segundos = 0;
        }
    }
}
