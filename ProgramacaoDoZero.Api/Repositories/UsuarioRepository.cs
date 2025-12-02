using MySql.Data.MySqlClient;
using ProgramacaoDoZero.Entities;


namespace ProgramacaoDoZero.Repositories
{
    public class UsuarioRepository
    {
        
        private string _connectionString;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int Inserir(Usuario usuario)
        {            
            var cnn = new MySqlConnection(_connectionString);

            var cmd = new MySqlCommand();
            cmd.Connection = cnn;
            cmd.CommandText = "INSERT INTO usuario(nome, sobrenome, telefone, email, genero, senha, usuarioGuid) VALUES(@nome, @sobrenome, @telefone, @email, @genero, @senha, @usuarioGuid)";

            cmd.Parameters.AddWithValue("nome", usuario.Nome);
            cmd.Parameters.AddWithValue("sobrenome", usuario.Sobrenome);
            cmd.Parameters.AddWithValue("telefone", usuario.Telefone);
            cmd.Parameters.AddWithValue("email", usuario.Email);
            cmd.Parameters.AddWithValue("genero", usuario.Genero);
            cmd.Parameters.AddWithValue("senha", usuario.Senha);         
            cmd.Parameters.AddWithValue("usuarioGuid", usuario.UsuarioGuid.ToString());

           
            cnn.Open();

            var affectedRows = cmd.ExecuteNonQuery();

            cnn.Close();

            return affectedRows;

        }
        public Usuario ObterUsuarioPorEmail(string email)
        {
            //Verificar se o email é repetido e não cadastrar novamente esse é o código
            Usuario usuario = null;

            var cnn = new MySqlConnection(_connectionString);

            var cmd = new MySqlCommand();
            cmd.Connection = cnn;       
            
            cmd.CommandText = "SELECT * FROM usuario WHERE email = @email";

            cmd.Parameters.AddWithValue ("email", email);

            cnn.Open();

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                usuario = new Usuario();
                usuario.Nome = reader.GetString("nome");
                usuario.Sobrenome = reader.GetString("sobrenome");
                usuario.Telefone = reader.GetString("telefone");
                usuario.Email = reader.GetString("email");
                usuario.Genero = reader.GetString("genero");
                usuario.Senha = reader.GetString("senha");
                var guid = reader["usuarioGuid"].ToString();
                usuario.UsuarioGuid = new Guid(guid);

            }
            cnn.Close ();

            return usuario;
        }

       public Usuario ObterPorGuid(Guid usuarioGuid)
        {
            Usuario usuario = null;

            var cnn = new MySqlConnection(_connectionString);

            var cmd = new MySqlCommand();
            cmd.Connection = cnn;

            cmd.CommandText = "SELECT * FROM usuario WHERE usuarioGuid = @usuarioGuid";

            cmd.Parameters.AddWithValue("usuarioGuid", usuarioGuid);

            cnn.Open();

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                usuario = new Usuario();
                usuario.Nome = reader.GetString("nome");
                usuario.Sobrenome = reader.GetString("sobrenome");
                usuario.Telefone = reader.GetString("telefone");
                usuario.Email = reader.GetString("email");
                usuario.Genero = reader.GetString("genero");
                usuario.Senha = reader.GetString("senha");
                var guid = reader["usuarioGuid"].ToString();
                usuario.UsuarioGuid = new Guid(guid);

            }
            cnn.Close();

            return usuario;
        }
    }
}
