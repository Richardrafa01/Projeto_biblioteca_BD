using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projetobiblioteca
{
    internal class categoria
    {
        public int IdCategoria;
        public string Nome;
      
        public bool cadastroCategoria()
        {
            biblioteca bd = new biblioteca();

            SqlConnection cn = bd.abrirConexao();
            SqlTransaction tran = cn.BeginTransaction();
            SqlCommand cmd = new SqlCommand();

            cmd.Connection = cn;
            cmd.Transaction = tran;

            try
            {
                cmd.CommandText =
                    "INSERT INTO Categorias (Nome) " +
                    "VALUES (@Nome)";

                cmd.Parameters.Add("@Nome", SqlDbType.VarChar).Value = Nome;

                cmd.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                return false;
            }
            finally
            {
                bd.fecharConexao();
            }
        }
    }
}
