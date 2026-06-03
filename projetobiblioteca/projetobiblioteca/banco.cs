using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projetobiblioteca
{
    public class biblioteca
    {
        private string stringConexao =
            "Data Source=localhost; Initial Catalog=biblioteca; User ID=usuario2; password=senha@123; language=Portuguese";

        private SqlConnection cn;

        public void conexao()
        {
            cn = new SqlConnection(stringConexao);
        }
        public SqlConnection abrirConexao()
        {
            try
            {
                conexao();
                cn.Open();
                return cn;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public void fecharConexao()
        {
            try
            {
                cn.Close();
            }
            catch (Exception ex)
            {
                return;
            }
        }

        public DataTable consultarLivros(string sql)
        {
            try
            {
                abrirConexao();

                SqlCommand cmd = new SqlCommand(sql, cn);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
            finally
            {
                fecharConexao();
            }
        }
    }
}
