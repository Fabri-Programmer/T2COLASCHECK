using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T2COLAS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Clase r = new Clase();  
        private void Bencolar_Click(object sender, EventArgs e)
        {

            if(double.TryParse(textBox1.Text, out double valor)&& valor > 0)
            {
                if(textBox1.Text.Trim() == "")
                {
                    MessageBox.Show("Ingresa un valor");
                
                }
                else
                {
                    double estatura = valor / 100.0;
                    r.encolar(estatura);
                    textBox1.Clear();
                }
                
            }
            else
            {
                MessageBox.Show("Ingresa un valor mayor a 0 ");
            }
               
        }

        private void Bdesencolar_Click(object sender, EventArgs e)
        {
            r.desencolar();
        }

        private void Bmostrar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            r.Lista(listBox1);
            
        }

        private void Bmodificar_Click(object sender, EventArgs e)


        {

            if (textBox1.Text.Trim() == "" && textBox2.Text.Trim() == "")
            {
                MessageBox.Show("Ingresa un valor");

            }
            else
            {
                r.modificar(double.Parse(textBox1.Text), double.Parse(textBox2.Text));
                textBox1.Clear();
                textBox2.Clear();
            }
               
        }
    }
}
