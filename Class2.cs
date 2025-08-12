using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaReparaciones.Models
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }

        public static DataTable ObtenerTodos()
        {
            return DatabaseHelper.ExecuteStoredProcedure("sp_ObtenerUsuarios", null);
        }

        public static Usuario ObtenerPorID(int id)
        {
            DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_ObtenerUsuario",
                new SqlParameter[] { new SqlParameter("@p_UsuarioID", id) });

            if (dt.Rows.Count > 0)
            {
                return new Usuario
                {
                    UsuarioID = Convert.ToInt32(dt.Rows[0]["UsuarioID"]),
                    Nombre = dt.Rows[0]["Nombre"].ToString(),
                    CorreoElectronico = dt.Rows[0]["CorreoElectronico"].ToString(),
                    Telefono = dt.Rows[0]["Telefono"].ToString()
                };
            }
            return null;
        }

        public int Insertar()
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@p_Nombre", this.Nombre),
                new SqlParameter("@p_Correo", this.CorreoElectronico),
                new SqlParameter("@p_Telefono", this.Telefono),
                new SqlParameter("@p_UsuarioID", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            DatabaseHelper.ExecuteNonQuery("sp_InsertarUsuario", parameters);
            this.UsuarioID = Convert.ToInt32(parameters[3].Value);
            return this.UsuarioID;
        }

        public int Actualizar()
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@p_UsuarioID", this.UsuarioID),
                new SqlParameter("@p_Nombre", this.Nombre),
                new SqlParameter("@p_Correo", this.CorreoElectronico),
                new SqlParameter("@p_Telefono", this.Telefono)
            };

            return DatabaseHelper.ExecuteNonQuery("sp_ActualizarUsuario", parameters);
        }

        public static int Eliminar(int id)
        {
            return DatabaseHelper.ExecuteNonQuery("sp_EliminarUsuario",
                new SqlParameter[] { new SqlParameter("@p_UsuarioID", id) });
        }
    }
}