using MySql.Data.MySqlClient;

namespace Gerenciador_Veiculos
{
    internal static class ConexaoBD
    {
        private const string ConnectionString =
            "Server=localhost;Database=locadora_db;Uid=root;Pwd=;";

        public static MySqlConnection ObterConexao()
        {
            var conexao = new MySqlConnection(ConnectionString);
            conexao.Open();
            return conexao;
        }
    }
}
