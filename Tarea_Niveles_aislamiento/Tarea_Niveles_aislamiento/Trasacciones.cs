using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tarea_Niveles_aislamiento
{
    internal class Trasacciones
    {

        ConexionSql conex = new ConexionSql();
        SqlCommand cmd;
        

        int id;
        char nombre;
        int sueldo;

        // Agregar Dato

        public void add_prod (string nombre, int sueldo, int res)
        {
            SqlConnection con = conex.conectar;
            try
            {

                SqlConnection var = conex.conectar;

                cmd = new SqlCommand("exec agregar_dato '" + nombre +" ' , ' " + sueldo + " ' , ' " + res + " ' " ,var);
                var.Open();
                cmd.ExecuteNonQuery();
                var.Close();

                MessageBox.Show("Correctamente");
            }

            catch (Exception ex)
            {
                MessageBox.Show("No se Agrego " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        public void confirm (int res)
        {

            if (res == 0) 
            {


                SqlConnection con = conex.conectar;
                try
                {

                    SqlConnection var = conex.conectar;

                    cmd = new SqlCommand("ROLLBACK transaction;", var);
                    var.Open();
                    cmd.ExecuteNonQuery();
                    var.Close();

                    MessageBox.Show("Se Cancelo Correctamente");
                }

                catch (Exception ex)
                {
                    MessageBox.Show("No se Agrego" + ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }


            }
            else
            {


                SqlConnection con = conex.conectar;
                try
                {

                    SqlConnection var = conex.conectar;

                    cmd = new SqlCommand("COMMIT transaction;", var);
                    var.Open();
                    cmd.ExecuteNonQuery();
                    var.Close();

                    MessageBox.Show("Se agrego correctamente");
                }

                catch (Exception ex)
                {
                    MessageBox.Show("ocurrio un error" + ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }


            }
        }


        // Consultar Dato
        public string[] ver_dato (int id, int opc)
        {



            string[] ret = new string[3];
            try
            {


                SqlConnection var = conex.conectar;

                // Suponiendo que 'cmd' es una variable de tipo SqlCommand ya declarada
                cmd = new SqlCommand("exec consultar '" + id + " ' , ' " + opc + " ' ", var);
                var.Open();
                cmd.ExecuteNonQuery();

                SqlDataReader reader;
                reader = cmd.ExecuteReader();


                if (reader.Read()) // Si hay resultados
                {

                    ret[0] = reader[0].ToString(); // Obtener el valor de la primera columna (suponiendo que devuelves solo una columna)
                    ret[1] = reader[1].ToString();
                    ret[2] = reader[2].ToString();
                    var.Close();
                    return ret;


                }
                else
                {
                    MessageBox.Show("No se encontraron resultados.");
                    var.Close();
                    return ret;
                }






            }

            catch (Exception ex)
            {
                MessageBox.Show("No se pudo visualizar " + ex.Message);

                return ret;
            }



        }
        public DataTable Visualizar_Cat(int opc)
        {
            SqlConnection var = conex.conectar;

            string consulta = " exec consultar2 "+opc;
            SqlDataAdapter adaptadorSql = new SqlDataAdapter(consulta, var);

            DataTable CategoriaTabla = new DataTable();

            using (adaptadorSql)
            {

                adaptadorSql.Fill(CategoriaTabla);


            }

            return CategoriaTabla;

        }
    }
}
