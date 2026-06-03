using System;
using System.Data;
using System.Data.SqlClient;

namespace projetobiblioteca
{
    internal class livro
    {
        public int IdLivro;
        public string Titulo;
        public string Autor;
        public int AnoPublicacao;
        public int IdCategoria;
    public bool cadastroLivro()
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
                    "INSERT INTO Livros (Titulo, Autor, AnoPublicacao, IdCategoria) " +
                    "VALUES (@Titulo, @Autor, @AnoPublicacao, @IdCategoria)";

                cmd.Parameters.Add("@Titulo", SqlDbType.VarChar).Value = Titulo;
                cmd.Parameters.Add("@Autor", SqlDbType.VarChar).Value = Autor;
                cmd.Parameters.Add("@AnoPublicacao", SqlDbType.Int).Value = AnoPublicacao;
                cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = IdCategoria;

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

        public bool excluir()
        {
            biblioteca bd = new biblioteca();

            SqlConnection cn = bd.abrirConexao();
            SqlTransaction tran = cn.BeginTransaction();
            SqlCommand cmd = new SqlCommand();

            cmd.Connection = cn;
            cmd.Transaction = tran;

            cmd.CommandText =
                "DELETE FROM Livros WHERE IdLivro = @IdLivro";

            cmd.Parameters.Add("@IdLivro", SqlDbType.Int).Value = IdLivro;

            try
            {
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

        public bool atualizar()
        {
            biblioteca bd = new biblioteca();

            SqlConnection cn = bd.abrirConexao();
            SqlTransaction tran = cn.BeginTransaction();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.Transaction = tran;

            cmd.CommandText =
                "UPDATE Livros " +
                "SET Titulo = @Titulo, " +
                "Autor = @Autor " +
                "WHERE IdLivro = @IdLivro";

            cmd.Parameters.Add("@Titulo", SqlDbType.VarChar).Value = Titulo;
            cmd.Parameters.Add("@Autor", SqlDbType.VarChar).Value = Autor;
            cmd.Parameters.Add("@IdLivro", SqlDbType.Int).Value = IdLivro;

            try
            {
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

        public livro consultar(int id)
        {
            biblioteca bd = new biblioteca();

            try
            {
                SqlConnection cn = bd.abrirConexao();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Livros WHERE IdLivro = @IdLivro",
                    cn);

                cmd.Parameters.Add("@IdLivro", SqlDbType.Int).Value = id;

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IdLivro = Convert.ToInt32(reader["IdLivro"]);
                    Titulo = reader["Titulo"].ToString();
                    Autor = reader["Autor"].ToString();
                    AnoPublicacao = Convert.ToInt32(reader["AnoPublicacao"]);
                    IdCategoria = Convert.ToInt32(reader["IdCategoria"]);
                    
                    return this;
                }

                return null;
            }
            catch
            {
                return null;
            }
            finally
            {
                bd.fecharConexao();
            }
        }
    }
}
