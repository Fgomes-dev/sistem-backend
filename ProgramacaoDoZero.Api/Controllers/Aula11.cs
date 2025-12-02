using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProgramacaoDoZero.models;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/Aula11")]
    [ApiController]
    public class Aula11 : ControllerBase
    {
        [Route("obterVeículo")]
        [HttpGet]
        public Veículo obterVeículo()
        {
            var meuVeículo = new Veículo();

            meuVeículo.cor = "Preto";
            meuVeículo.marca = "Ford";
            meuVeículo.modelo = "Fusion";
            meuVeículo.placa = "Dex-0098";

            meuVeículo.Acelerar();

            return meuVeículo;
        }
        [Route("obterCarro")]
        [HttpGet]

        public Carro obterCarro()
        {
            var meuCarro = new Carro();

            meuCarro.marca ="Honda";
            meuCarro.modelo = "Fiat";
            meuCarro.placa = "DYX-3526";
            meuCarro.cor = "Prata";

            return meuCarro;

        }
        [Route("obterMoto")]
        [HttpGet]
        public Moto obterMoto()
        {
            var minhaMoto = new Moto();

            minhaMoto.marca = "Honda";
            minhaMoto.modelo = "FAN 160";
            minhaMoto.placa = "QRP-0215";
            minhaMoto.cor = "Preta";

            return minhaMoto;
        }
    }
}
