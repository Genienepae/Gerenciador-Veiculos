namespace Gerenciador_Veiculos
{
    public class Carro : Veiculo
    {
        public Carro(string modelo, decimal valorDiaria, decimal valorSeguro, int quantidadePortas)
            : base(modelo, valorDiaria, valorSeguro, quantidadePortas) { }

        public override string Tipo => "Carro";
    }
}
