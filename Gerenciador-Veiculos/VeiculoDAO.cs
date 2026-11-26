using System.Data;
using MySql.Data.MySqlClient;

namespace Gerenciador_Veiculos
{
    public class VeiculoDAO
    {
        public DataTable ListarTodos()
        {
            const string sql = "SELECT id, modelo, tipo, valor_diaria, valor_seguro, dado_especifico FROM veiculos ORDER BY id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            using (var leitor = comando.ExecuteReader())
            {
                var tabela = new DataTable();
                tabela.Load(leitor);
                return tabela;
            }
        }

        public void Inserir(Veiculo veiculo)
        {
            const string sql = @"INSERT INTO veiculos (modelo, tipo, valor_diaria, valor_seguro, dado_especifico)
                                 VALUES (@modelo, @tipo, @diaria, @seguro, @especifico)";
            ExecutarComVeiculo(sql, veiculo, false);
        }

        public void Atualizar(Veiculo veiculo)
        {
            const string sql = @"UPDATE veiculos SET modelo=@modelo, tipo=@tipo, valor_diaria=@diaria,
                                 valor_seguro=@seguro, dado_especifico=@especifico WHERE id=@id";
            ExecutarComVeiculo(sql, veiculo, true);
        }

        public void Excluir(int id)
        {
            const string sql = "DELETE FROM veiculos WHERE id=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", id);
                comando.ExecuteNonQuery();
            }
        }

        private static void ExecutarComVeiculo(string sql, Veiculo veiculo, bool incluirId)
        {
            using (var conexao = ConexaoBD.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@modelo", veiculo.Modelo);
                comando.Parameters.AddWithValue("@tipo", veiculo.Tipo);
                comando.Parameters.AddWithValue("@diaria", veiculo.ValorDiaria);
                comando.Parameters.AddWithValue("@seguro", veiculo.ValorSeguro);
                comando.Parameters.AddWithValue("@especifico", veiculo.DadoEspecifico);
                if (incluirId) comando.Parameters.AddWithValue("@id", veiculo.Id);
                comando.ExecuteNonQuery();
            }
        }
    }
}
