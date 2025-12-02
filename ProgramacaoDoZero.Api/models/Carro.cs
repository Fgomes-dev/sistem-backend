namespace ProgramacaoDoZero.models
{
    public class Carro : Veículo
    {
        //construtor
        public Carro()
        {
            quatidadeRodas = 4;
        }
        //propriedades
        public int quatidadeRodas { get; set; }

        public override void Acelerar()
        {
            injetarCombustível(14);
        }
        private void injetarCombustível(int quantidadeCombustível)
        {
            base.tanqueCombustivel = base.tanqueCombustivel - quantidadeCombustível;
        }

    }
}
