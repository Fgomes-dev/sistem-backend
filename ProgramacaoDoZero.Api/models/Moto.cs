namespace ProgramacaoDoZero.models
{
    public class Moto : Veículo
    {
        //construtor
        public Moto()
        {
            quantidadeRodas = 2;

            tanqueCombustivel = 16;

        }
        //prorpiedades
        public int quantidadeRodas { get; set; }

        public override void Acelerar()
        {
            injetarCombustível(6);
        }
        private void injetarCombustível(int quantidadeCombustível)
        {
            base.tanqueCombustivel = base.tanqueCombustivel - quantidadeCombustível;
        }
    }
}
