using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejemplo122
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            int num1, num2;
            int Resultado;
            num1 = Convert.ToInt16(TxTnum1.Text);
            num2 = Convert.ToInt16(TxtNum2.Text);
            Resultado = num1 * num2;

            LBresultado.Text = "La respuesta es:" + Resultado + " :) ";
            
           

        }
    }
}
