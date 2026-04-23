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

namespace PILAS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Pila p = new Pila();


        private void btnPush_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                p.Push(txtNombre.Text.Trim());
                listBox1.Items.Clear();
                p.mostrar(listBox1);
                txtNombre.Clear();
            }
            else MessageBox.Show("No se permiten vacios");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPop_Click(object sender, EventArgs e)
        {
            string nom = p.Pop();

            if (nom != null)
            {
                MessageBox.Show("Desapilado: " + nom);
                listBox1.Items.Clear();
                p.mostrar(listBox1);

            }
            else MessageBox.Show("Pila Vacia!");
        }

        private void btnPeek_Click(object sender, EventArgs e)
        {
            string nom = p.Peek();

            if (nom != null)
            {
                MessageBox.Show("Cima: " + nom);
                listBox1.Items.Clear();
                p.mostrar(listBox1);

            }
            else MessageBox.Show("Pila Vacia!");
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cantidad: " + p.Count());
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            p.Clear();
            listBox1.Items.Clear();
            MessageBox.Show("Se elimino los nombres de la pila");
        }
    }
}
