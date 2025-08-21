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

namespace _3OLIDTS_FELIX_03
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

        private void btCalcular_Click(object sender, EventArgs e)
        {
            if (tbCelsius.Text != "" || tbFarenheit.Text != "" || tbKelvin.Text != "")
                if (!string.IsNullOrEmpty(tbCelsius.Text))
                {
                    MessageBox.Show("Se calculó los celsius");
                    float Ce = float.Parse(tbCelsius.Text);
                    float Fa2 = (Ce * 9f / 5f) + 32;
                    tbFarenheit.Text = Fa2.ToString();
                    float Ke = Ce + 237;
                    tbKelvin.Text = Ke.ToString();

                }
            else if (!String.IsNullOrEmpty(tbFarenheit.Text))
                {
                    MessageBox.Show("Se calculó los farenheit");
                    float Fa = float.Parse(tbFarenheit.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    tbCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
            else if(!String.IsNullOrEmpty(tbKelvin.Text))
                {
                    float Ke = float.Parse(tbKelvin.Text);
                    float Ce = Ke - 273;
                    tbCelsius.Text = Ce.ToString();
                    float Fa2 = (Ce * 9f / 5f) + 32;
                    tbFarenheit.Text = Fa2.ToString();
                    MessageBox.Show("Se calcularon los valores de kelvin");
                }
            else
                {
                    MessageBox.Show("Ingrese los valores para calcular la temperatura");
                }
        }
        

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Se borraron los valores de los TextBox");
            tbCelsius.Clear();
            tbFarenheit.Clear();
            tbKelvin.Clear();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lbFarenheit_Click(object sender, EventArgs e)
        {

        }

        private void tbCelsius_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
