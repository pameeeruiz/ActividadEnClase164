using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ActividadEnClase164
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela
    /// 16/01/2026
    /// Esta clase permite al usuario ingresar sus datos personales, seleccionar sus intereses, un deporte y un nivel, y luego mostrar toda esa información en un mensaje.
    /// valida que se hayan ingresado los datos personales, que se haya seleccionado al menos un interés, un deporte y un nivel antes de mostrar la información.
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_Resmn_Click(object sender, EventArgs e)
        {
            if (txbNombre.Text == "" || txbApellpat.Text == "" || txbApellmat.Text == "")
            {
                MessageBox.Show("Faltan Datos Personales");
                return;
            }

            if (!(ckb1.Checked || ckb2.Checked || ckb3.Checked || ckb4.Checked || ckb5.Checked || ckb6.Checked))
            {
                MessageBox.Show("Falta Seleccionar Intereses");
                return;
            }

            if (!(rbtFT.Checked || rbtBad.Checked || rbtTenis.Checked || rbtBox.Checked))
            {
                MessageBox.Show("Selecciona un deporte");
                return;
            }

            if (!(rbtBasic.Checked || rbtInter.Checked || rbtAvan.Checked))
            {
                MessageBox.Show("Selecciona un nivel");
                return;
            }

            string intereses = "";
            if (ckb1.Checked) intereses += "Nadar ";
            if (ckb2.Checked) intereses += "Correr ";
            if (ckb3.Checked) intereses += "Leer ";
            if (ckb4.Checked) intereses += "Bailar ";
            if (ckb5.Checked) intereses += "Cantar ";
            if (ckb6.Checked) intereses += "Pintar ";

            string deporte = "";
            if (rbtFT.Checked) deporte = "Fútbol";
            if (rbtBad.Checked) deporte = "Basquetbol";
            if (rbtTenis.Checked) deporte = "Tenis";
            if (rbtBox.Checked) deporte = "Box";

            string nivel = "";
            if (rbtBasic.Checked) nivel = "Básico";
            if (rbtInter.Checked) nivel = "Intermedio";
            if (rbtAvan.Checked) nivel = "Avanzado";

            MessageBox.Show("Nombre: " + txbNombre.Text + " " + txbApellpat.Text + " " + txbApellmat.Text +
        "\nIntereses: " + intereses +
        "\nDeporte: " + deporte +
        "\nNivel: " + nivel);

        }

       
        
    }
}
