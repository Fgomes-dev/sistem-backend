using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Eventing.Reader;
using System.Security.Cryptography.X509Certificates;


namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula8")]
    [ApiController]
    public class aula8Controller : ControllerBase
    {
        [Route("olaMundo")]
        [HttpGet]
        public string OlaMundo()
        {
            var mensagem = "Eu sou uma API!!!";

            return mensagem;
        }
        [Route("OlaMundoPersonalizado")]
        [HttpGet]
        public string Personalizado(string nome)
        {
            var mensagem = "Olá " + nome + ", sou uma API. ";

            return mensagem;
        }
        [Route("soma")]
        [HttpGet]
        public string adicao(int valor1, int valor2)
        {
            var somar = valor1 + valor2;

            var mensagem = "Resultado da soma é " + somar;

            return mensagem;
        }
        [Route("media")]
        [HttpGet]
        public string mediaNotas(float valor1, float valor2)
        {
            var mediaNotas = (valor1 + valor2) / 2;

            if (mediaNotas < 6)
            {
                return $", A média atingida foi:{mediaNotas}. Você não atingiu a media 6, Você foi reprovado(a)!";
            }
            else
            {
                return $", A média atingida foi:{mediaNotas}. PARABÉNS, você foi APROVADO(A)!";
            }
        }
        [Route("terreno")]
        [HttpGet]
        public string terrenoMetro(int largura, int comprimento, int valorM2)
        {
            var m2total = largura * comprimento;

            var valortotal = m2total * valorM2;

            return $"O valor total saiu por R$: {valortotal}" + ". O m2 é de " + m2total + "m2" + ", e o valor do metro está por " + "R$" + valorM2;
        }
        [Route("troco")]
        [HttpGet]
        public string trocoCliente(float valorProduto, float qtdproduto, float valorPago)
        {
            var ValorDoProdutoTotal = Math.Round (valorProduto * qtdproduto);

            var troco = Math.Round (valorPago - ValorDoProdutoTotal);

            return $"* Nota fiscal do cliente. \r*Valor pago: R$" + valorPago + "\r* Valor total do produto: " + ValorDoProdutoTotal + "\r* Troco: R$" + troco;
        }
        [Route("pagamento")]
        [HttpGet]
        public string pgmento(float valorDaHora, float horasTrabalhadas)
        {
            var pagamento = valorDaHora * horasTrabalhadas;

            return $"O você receberá R$" + pagamento + " pelas horas trabalhadas.";
        }
        [Route("consumo")]
        [HttpGet]
        public string consumoVeiculo(int distanciaKM, int litrosGastos)
        {
            var consumo = distanciaKM / litrosGastos;

            if (consumo >= 40)
            {
                return $" A média do consumo de combustível é de {consumo}km por litro. O veículo percorreu uma distância de " + distanciaKM + "km, e gastou " + litrosGastos + " litros de gasolina. Parabéns, seu veículo é super econômico.";

            }
            else
            {
                return $" A média do consumo de combustível é de {consumo}km por litro. O veículo percorreu uma distância de " + distanciaKM + "KM, e gastou " + litrosGastos + " litros de gasolina. Seu veículo está com o consumo alto de combustível.";
            }           
        }
    }
}

