using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tarea_Niveles_aislamiento
{
    public partial class Form1 : Form
    {

        ConexionSql conexion = new ConexionSql();
        Trasacciones trasacciones = new Trasacciones();

        private int id;
        private string nombre;
        private int sueldo;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conexion.abrir();
            string[] elementos = { "1-Read Uncommitted", "2-Read Committed", "3-Repeatable Read", "4-Serializable" };
            Cobox_nivel.Items.AddRange(elementos);
        }

        private void Cobox_nivel_SelectedIndexChanged(object sender, EventArgs e)
        {
           // MessageBox.Show("id"+ Cobox_nivel.SelectedIndex.ToString() );
        }

        private void Btn_ad_Click(object sender, EventArgs e)
        {

            //id = int.Parse(Text_Id.Text);
            nombre = Text_Name.Text;
            sueldo = int.Parse(Text_Sueldo.Text);
            trasacciones.add_prod(nombre,sueldo, preguntar());

            //trasacciones.confirm(preguntar());
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }



        //Pregunta si esta seguro de la transaccion
        private int preguntar ()
        {
            int respuesta;
            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas confirmar?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // Código a ejecutar si se confirma
                MessageBox.Show("Confirmado");
                respuesta = 1;
            }
            else
            {
                // Código a ejecutar si se cancela
                MessageBox.Show("Cancelado");
                respuesta = 0;
            }
            return respuesta;
        }

        private void Btn_Read_Click(object sender, EventArgs e)
        {
            string[] datos;
            int opc;
            opc = Id_Cobox_nivel();
            
            if ( opc != -1 || Text_Id.Text != null)
            {
                id = int.Parse(Text_Id.Text.ToString());
                datos = trasacciones.ver_dato(id, opc);

                Text_Name.Text = datos[1];
                Text_Sueldo.Text = datos[2];

            }

            else
            {
                MessageBox.Show("Nivel de Aislamiento o indice Vacio");
            }


        }



        private int Id_Cobox_nivel()
        {


            int indice = Cobox_nivel.SelectedIndex;
            return indice;

        }


        private void mostrar_dat()
        {
            int opc;
            opc = Id_Cobox_nivel();
            DataTable tabla = new DataTable();
            //conexion.conectar.Open();
            List_1.Items.Clear();
            tabla = trasacciones.Visualizar_Cat(opc);

            foreach (DataRow row in tabla.Rows)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                for (int i = 1; i < tabla.Columns.Count; i++)
                {
                    item.SubItems.Add(row[i].ToString());
                    // item.Text = row[i].ToString();
                }
                List_1.Items.Add(item);
            }
        }

        private void Btn_Conect_Click(object sender, EventArgs e)
        {
            conexion.abrir();
        }

        private void BTNMostar_Click(object sender, EventArgs e)
        {
            mostrar_dat();         }
    }
}
