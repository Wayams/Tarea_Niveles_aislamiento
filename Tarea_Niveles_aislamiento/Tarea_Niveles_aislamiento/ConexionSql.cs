using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tarea_Niveles_aislamiento
{
    internal class ConexionSql
    {

        static string servidor = "PcWayams";
        static string usuario = "sa";
        static string contraseña = "jimenez";
        static string Database = "Transacciones_Tarea5";

        // static string puerto;

        string cadena = "Data Source=" + servidor + ";" + "user id=" +
            usuario + ";" + "password=" + contraseña + ";" + "Initial Catalog=" +
            Database + ";" + "Persist Security Info=true";

        public SqlConnection conectar = new SqlConnection();

        public ConexionSql()
        {
            conectar.ConnectionString = cadena;
        }

        //Abrir Conexion
        public void abrir()
        {
            try
            {

                conectar.Open();
                MessageBox.Show("Conexion Abierta");
                Console.WriteLine("Conexion Abierta xd");

            }

            catch (Exception ex)
            {
                MessageBox.Show("Error al Abrir la BD " + ex.Message);
                Console.WriteLine("Error al Abrir la BD " + ex.Message);
            }

        }

        //Cerrar Conexion

        public void cerrar()
        {
            conectar.Close();
        }

    }
}
