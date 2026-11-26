namespace Gerenciador_Veiculos
{
    public class Moto : Veiculo
    {
        public Moto(string modelo, decimal valorDiaria, decimal valorSeguro, int cilindradas)
            : base(modelo, valorDiaria, valorSeguro, cilindradas) { }

        public override string Tipo => "Moto";
    }
}
