using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projetobiblioteca
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            {
                biblioteca bd = new biblioteca();

                DataTable dt = bd.consultarLivros(
                    "SELECT IdCategoria, Nome FROM Categorias");

                cbCategoria.DataSource = dt;
                cbCategoria.DisplayMember = "Nome";
                cbCategoria.ValueMember = "IdCategoria";
            }
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                livro p = new livro();

                p.Titulo = txbNome.Text;
                p.Autor = txbCidade.Text;
                p.AnoPublicacao = int.Parse(txbAno.Text);

                p.IdCategoria = (int)cbCategoria.SelectedValue;

                bool retorno = p.cadastroLivro();

                MessageBox.Show(retorno ? "Gravado com sucesso!" : "Erro ao gravar");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            biblioteca bd = new biblioteca();

            string sql = "SELECT * FROM Livros";

            DataTable dt = bd.consultarLivros(sql);

            dataGridView1.DataSource = dt;
        }

     

        private void button2_Click(object sender, EventArgs e)
        {
            livro l = new livro();
            int id = int.Parse(txbIdEdicao.Text);
            l.consultar(id);

            txbNomeEdicao.Text = l.Titulo;
            txbAutorEdicao.Text = l.Autor;
            txbIdEdicao.Enabled = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            {
                livro l = new livro();
                l.IdLivro = int.Parse(txbIdEdicao.Text);
                l.Titulo = txbNomeEdicao.Text;
                l.Autor = txbAutorEdicao.Text;

                bool retorno = l.atualizar();
                if (retorno)
                {
                    MessageBox.Show("Livro atualizado com sucesso!");
                }
                else
                {
                    MessageBox.Show("Erro ao atualizar Livro");
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                livro p = new livro();
                p.IdLivro = int.Parse(txbIdEdicao.Text);

                bool retorno = p.excluir();

                if (retorno)
                {
                    MessageBox.Show("Foi excluido");
                }
                else
                {
                    MessageBox.Show("Erro ao excluir ou Livro não encontrado!");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                categoria p = new categoria();

                p.Nome = txbCategoria.Text;

                bool retorno = p.cadastroCategoria();

                MessageBox.Show(retorno ? "Gravado com sucesso!" : "Erro ao gravar");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
