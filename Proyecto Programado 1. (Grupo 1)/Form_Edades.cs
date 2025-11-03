using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Proyecto_Programado_1._Grupo_1_
{
    public partial class Form_Edades : Form
    {
        public Form_Edades()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        //Botón cargar archivo
        private void button1_Click(object sender, EventArgs e)
        {
            //Se debe crear procedimiento para leer el archivo (Lectura de archivo Plano)
            //Leer_Archivo()


            //Se deben arrancar a este punto los procedimientos individuales
            //Obj_T1 = new Thread(new ThreadStart(Calcula_Hombres));
            //Obj_T2 = new Thread(new ThreadStart(Calcula_Mujeres));
            //Obj_T3 = new Thread(new ThreadStart(Calcula_Escolaridad));

        }

        //Botón Salir
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
