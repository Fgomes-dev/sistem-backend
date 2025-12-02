using ProgramacaoDoZero.Common;
using ProgramacaoDoZero.Entities;
using ProgramacaoDoZero.models;
using ProgramacaoDoZero.Repositories;

namespace ProgramacaoDoZero.Services
{
    public class UsuarioService
    {
        //faz comunicação com o banco de dados.
        private string _connectionString;
       

        public UsuarioService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public loginResult login(string email, string senha)
        {
            var result = new loginResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if(usuario == null)
            {
                result.sucesso = false;
                result.mensagem = "Usuário ou senha inválida!";
            }
            else 
            {
                if (usuario.Senha == senha)
                {
                    //isso faz login
                    result.sucesso = true;
                    result.usuarioGuid = usuario.UsuarioGuid;

                }
                else
                {
                    //Usuario Existe...
                    result.sucesso = false;
                    result.mensagem = "Usuário ou senha inválida";
                }
            }           
                return result;
        }
        public cadastroResult cadastro(string nome,string sobrenome,string telefone, string email,string genero, string senha)
        {
            var result = new cadastroResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if(usuario != null)
            {
                //Usuário já existe
                result.sucesso= false;
                result.mensagem = "Usuário já existe no sistema";
            }
            else
            {   
                //usuário não existe isso sendo buscado no Entities.
                usuario = new Usuario();

                //tudo isso está sendo puxado do usuario entitites
                usuario.Nome = nome;
                usuario.Sobrenome = sobrenome;
                usuario.Telefone = telefone;
                usuario.Email = email;  
                usuario.Genero = genero;
                usuario.Senha = senha;
                //Gera o código de segurança com 32 caracteres.
                usuario.UsuarioGuid = Guid.NewGuid();
                
                var affectedRows = usuarioRepository.Inserir(usuario);

                if(affectedRows > 0)
                {
                    result.sucesso = true;
                    result.usuarioGuid = usuario.UsuarioGuid;
                }
                else
                {
                    //erro ao inserir.
                    result.sucesso = false;
                    result.mensagem = "Erro ao inserir usuário, tente novamente!";
                }
            }
            return result;

        }
        public esqueceuSenhaResult esqueceuSenha(string email)
        {
            var result = new esqueceuSenhaResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario == null) 
            {
                //Usuario não existe
                result.sucesso = false;
                result.mensagem = "Usuário não existe para esse email.";
            }
            else
            {            
                var assunto = "Recuperação de senha!";
                var corpo = "Sua senha é " + usuario.Senha;

                //Usuário existe
                var emailSender = new EmailSender();

                emailSender.Enviar(assunto, corpo, usuario.Email);
            }
            return result;

        }

        public Usuario ObterUsuario(Guid usuarioGuid)
        {
            var usuario = new UsuarioRepository(_connectionString).ObterPorGuid(usuarioGuid);

            return usuario;
        }
    }
}