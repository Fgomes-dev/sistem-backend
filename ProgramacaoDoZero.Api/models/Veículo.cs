namespace ProgramacaoDoZero.models
{
    public class Veículo
    {
        //construtor
        public Veículo()
        {
            tanqueCombustivel = 40;
        }
        //Atributos ou métodos
        public string cor { get; set; }

        public string marca { get; set; }

        public string modelo { get; set; }

        public string placa { get; set; }

        public int tanqueCombustivel { get; set; }

        //métodos
        public virtual void Acelerar()
        {
            injetarCombustível(17);
        }
        public void Frear()
        {

        }  
        private void injetarCombustível(int quantidadeCombustível)
        {
            tanqueCombustivel = tanqueCombustivel - quantidadeCombustível;
        }
           
    }
}
