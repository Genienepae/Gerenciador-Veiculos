namespace Gerenciador_Veiculos
{
    public abstract class Veiculo
    {
        public int Id { get; set; }
        public string Modelo { get; set; }
        public decimal ValorDiaria { get; set; }
        public decimal ValorSeguro { get; set; }
        public int DadoEspecifico { get; set; }

        protected Veiculo(string modelo, decimal valorDiaria, decimal valorSeguro, int dadoEspecifico)
        {
            Modelo = modelo;
            ValorDiaria = valorDiaria;
            ValorSeguro = valorSeguro;
            DadoEspecifico = dadoEspecifico;
        }

        public abstract string Tipo { get; }
    }
}
