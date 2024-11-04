using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_SePrice_CE.Datos
{
    public class Conexion
    {
        // Declaramos las variables
        private string baseDatos;
        private string servidor;
        private string puerto;
        private string usuario;
        private string clave;
        private static Conexion? con = null;

        // Constructor privado para Singleton
        private Conexion()
        {
            // Variables para la repetición de líneas de código
            bool correcto = false;
            int mensaje;

            // Variables para recibir los datos desde el teclado
            string T_servidor = "Servidor";
            string T_puerto = "Puerto";
            string T_usuario = "Usuario";
            string T_clave = "Clave";

            // Ciclo while para repetir el ingreso de datos
            while (!correcto)
            {
                // Cuadros de diálogo para el ingreso de datos
                T_servidor = Microsoft.VisualBasic.Interaction.InputBox("Ingrese servidor", "DATOS DE INSTALACIÓN MySQL");
                T_puerto = Microsoft.VisualBasic.Interaction.InputBox("Ingrese puerto", "DATOS DE INSTALACIÓN MySQL");
                T_usuario = Microsoft.VisualBasic.Interaction.InputBox("Ingrese usuario", "DATOS DE INSTALACIÓN MySQL");
                T_clave = Microsoft.VisualBasic.Interaction.InputBox("Ingrese clave", "DATOS DE INSTALACIÓN MySQL");

                // Controlamos que los datos ingresados para acceder a MySQL sean correctos
                mensaje = (int)MessageBox.Show(
                    $"Su ingreso: SERVIDOR = {T_servidor} PUERTO= {T_puerto} USUARIO: {T_usuario} CLAVE: {T_clave}",
                    "AVISO DEL SISTEMA",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                correcto = mensaje == (int)DialogResult.Yes;
                if (!correcto)
                {
                    MessageBox.Show("INGRESE NUEVAMENTE LOS DATOS");
                }
            }

            // Asignamos valores a las variables de la conexión
            this.baseDatos = "COMD_E2_sistema_consultorios";
            this.servidor = T_servidor;
            this.puerto = T_puerto;
            this.usuario = T_usuario;
            this.clave = T_clave;
        }

        // Proceso de creación de la conexión
        public MySqlConnection CrearConexion()
        {
            // Instanciamos una conexión
            MySqlConnection? cadena = new MySqlConnection();
            try
            {
                cadena.ConnectionString = $"datasource={this.servidor};port={this.puerto};username={this.usuario};password={this.clave};Database={this.baseDatos}";
            }
            catch (Exception ex)
            {
                cadena = null;
                throw new Exception("Error al crear la conexión", ex);
            }
            return cadena;
        }

        // Evaluamos la instancia de la conectividad (Singleton)
        public static Conexion GetInstancia()
        {
            if (con == null) // Quiere decir que la conexión está cerrada
            {
                con = new Conexion(); // Se crea una nueva
            }
            return con;
        }
    }


}
