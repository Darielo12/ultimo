using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clases1_3_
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int dato1 = int.Parse(textBox1.Text);
            int dato2 = int.Parse(textBox2.Text);
            int r = dato1 + dato2;
            label3.Text ="la suma de " + dato1 +" y " +dato2 + " es " + r;

        }//leer lo del texbox
    }
}
