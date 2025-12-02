
using Microsoft.AspNetCore.Mvc;
using ProgramacaoDoZero.models;
using ProgramacaoDoZero.Services;

namespace ProgramacaoAPI.Controllers
{
    [Route("api/usuario")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        //fazer comunicação com o SQL, e fazemos o Construtor
        private IConfiguration _configuration;

        public UsuarioController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [Route("login")]
        [HttpPost]
        public loginResult loginUsuario(loginRequest request)
        {
            var result = new loginResult();

            if (request == null)
            {
                result.sucesso = false;
                result.mensagem = "Parâmentro request veio vazio";

                return result;
            }
            else if (request.email == "")
            {
                result.sucesso = false;
                result.mensagem = "email obrigatório!";

                return result;
            }
            else if (request.senha == "")
            {
                result.sucesso = false;
                result.mensagem = "senha obrigatória!";

                return result;
            }
            else
            {
                var ConnectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuarioService = new UsuarioService(ConnectionString);

                result = usuarioService.login(request.email, request.senha);
            }
            return result;

        }
        [Route("cadastro")]
        [HttpPost]
        public cadastroResult Cadastro(cadastroRequest request)
        {
            var result = new cadastroResult();

            if (request == null ||
                string.IsNullOrWhiteSpace(request.nome) ||
                string.IsNullOrWhiteSpace(request.sobreNome) ||
                string.IsNullOrWhiteSpace(request.telefone) ||
                string.IsNullOrWhiteSpace(request.genero) ||
                string.IsNullOrWhiteSpace(request.email) ||
                string.IsNullOrWhiteSpace(request.senha))
            {
                result.sucesso = false;
                result.mensagem = "Todos os campos são obrigatórios!";
            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");                

                var usuarioService = new UsuarioService(connectionString);

                result = usuarioService.cadastro(request.nome, request.sobreNome, request.telefone, request.email, request.genero, request.senha);                
            }
            return result;

        }
        [Route("esqueceuSenha")]
        [HttpPost]
        public esqueceuSenhaResult esqueceuSenha(esqueceuSenhaRequest request)
        {
            var result = new esqueceuSenhaResult();

            if (request == null ||
                string.IsNullOrEmpty(request.email))
            {
                result.sucesso = false;
                result.mensagem = "E-mail obrigatório!";
            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuarioService = new UsuarioService(connectionString);

                var resultadoDoServico = usuarioService.esqueceuSenha(request.email);

                if (!resultadoDoServico.sucesso == false)
                {
                    result.sucesso = false; 
                    result.mensagem = resultadoDoServico.mensagem;
                }
                else
                {
                    result.sucesso=true;
                    result.mensagem = "E-mail recuperação enviado com sucesso!";
                }
            }
            return result;

        }
        [Route("ObterUsuario")]
        [HttpGet]
        public ObterUsuarioResult obterUsuario(Guid UsuarioGuid)
        {
            var result = new ObterUsuarioResult();

            if(UsuarioGuid == null)
            {
                result.mensagem = "Usuário Guid vazio!";
            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuario =  new UsuarioService(connectionString).ObterUsuario(UsuarioGuid);

                if(usuario == null)
                {
                    result.mensagem = "Usuário Não Existe!";
                }
                else
                {
                    result.sucesso = true;
                    result.nome = usuario.Nome;
                }
                
            }
            return result;  
        }

    }
   
}
