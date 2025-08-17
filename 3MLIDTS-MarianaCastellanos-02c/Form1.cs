using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_MarianaCastellanos_02c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tony Tony Chopper presionaste aceptar");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Le diste a cancelar meh");
        }
    }
}
