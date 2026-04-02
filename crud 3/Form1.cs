using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace crud_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Incert_Click(object sender, EventArgs e)
        {
            // Use the DAL helper here; do not declare a class inside a method.
            var dal = new DALConexion();
            var conn = dal.OpenConnection();
            // TODO: perform insert operations using 'conn'
            dal.CloseConnection();
        }

        // Move the DAL class out of the method, still inside the Form1 class (or put it at namespace level)
        public class DALConexion
        {
            /// <summary>
            /// Cadena de conexión para el acceso a la base de datos SQL Server
            /// </summary>
            private SqlConnection Conexion = new SqlConnection(
                "Server= DESKTOP-91SSA77\\SQL_EXPRESS;DataBase=BD_TEST;User Id=sa; Password=desa1;");

            /// <summary>
            /// Abrir la conexión hacia la base de datos
            /// </summary>
            public SqlConnection OpenConnection()
            {
                if (Conexion.State == ConnectionState.Closed)
                    Conexion.Open();
                return Conexion;
            }

            /// <summary>
            /// Cerrar la conexión hacia la base de datos
            /// </summary>
            public SqlConnection CloseConnection()
            {
                if (Conexion.State == ConnectionState.Open)
                    Conexion.Close();
                return Conexion;
            }
        
     
        }
    }
}
