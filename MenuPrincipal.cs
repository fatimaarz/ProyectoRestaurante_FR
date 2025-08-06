using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace ProyectoRestaurante_FR
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad"));
            dataGridView1.Rows.Add(cantidad, "Tiramisú", 15, cantidad * 15);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad"));
            dataGridView1.Rows.Add(cantidad, "Pastel", 10, cantidad * 10);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad"));
            dataGridView1.Rows.Add(cantidad, "Avena", 25, cantidad * 25);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad"));
            dataGridView1.Rows.Add(cantidad, "Dona", 7, cantidad * 7);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad"));
            dataGridView1.Rows.Add(cantidad, "Macaroon", 10, cantidad * 10);
        }
    }
}
