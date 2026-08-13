using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryBD2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
            
        clsSaludo objSa= new clsSaludo();

        


        private void btnMostrar_Click(object sender, EventArgs e)
        {
            string nom = txtNom.Text;
            string ape = txtApellido.Text;
            Int32 ed = Convert.ToInt32(txtEdad.Text);

            objSa.Nombre = nom;
            objSa.Apellido = ape;
            objSa.Edad = ed;

            lblSaludo.Text = objSa.Saludar(nom,ape,ed);
           
        }
        
    }
}
