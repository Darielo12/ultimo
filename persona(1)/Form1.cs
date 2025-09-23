using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace persona_1_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //instancia de la clase persona 
            personacs persona1 = new personacs();
            persona1.nombre = textBox1.Text;
            persona1.edad =int.Parse(textBox2.Text);
            label3.Text = persona1.saludar();

        }
    }
}
