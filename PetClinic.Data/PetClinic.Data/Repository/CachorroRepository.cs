using PetClinic.Models;
using PetClinic.Data;
using System.Data;
using System.Collections.Generic;

namespace PetClinic.Repository
{
    public class CachorroRepository
    {
        public void Criar(Cachorro cachorro)
        {
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "INSERT INTO Cachorros (Nome, Raca) VALUES (@nome, @raca)";
            
            var pNome = comando.CreateParameter();
            pNome.ParameterName = "@nome";
            pNome.Value = cachorro.Nome;
            comando.Parameters.Add(pNome);

            var pRaca = comando.CreateParameter();
            pRaca.ParameterName = "@raca";
            pRaca.Value = cachorro.Raca;
            comando.Parameters.Add(pRaca);

            comando.ExecuteNonQuery();
        }

        public Cachorro? ObterPorId(int id)
        {
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "SELECT * FROM Cachorros WHERE Id = @id";

            var pId = comando.CreateParameter();
            pId.ParameterName = "@id";
            pId.Value = id;
            comando.Parameters.Add(pId);

            using var reader = comando.ExecuteReader();
            if (reader.Read())
            {
                return new Cachorro
                {
                    Id = (int)reader["Id"],
                    Nome = reader["Nome"].ToString()!,
                    Raca = reader["Raca"].ToString()!
                };
            }
            return null;
        }

        public List<Cachorro> ObterTodos()
        {
            var lista = new List<Cachorro>();
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "SELECT * FROM Cachorros";

            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Cachorro
                {
                    Id = (int)reader["Id"],
                    Nome = reader["Nome"].ToString()!,
                    Raca = reader["Raca"].ToString()!
                });
            }
            return lista;
        }

        public void Atualizar(Cachorro cachorro)
        {
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "UPDATE Cachorros SET Nome=@nome, Raca=@raca WHERE Id=@id";

            var pNome = comando.CreateParameter(); pNome.ParameterName = "@nome"; pNome.Value = cachorro.Nome; comando.Parameters.Add(pNome);
            var pRaca = comando.CreateParameter(); pRaca.ParameterName = "@raca"; pRaca.Value = cachorro.Raca; comando.Parameters.Add(pRaca);
            var pId = comando.CreateParameter(); pId.ParameterName = "@id"; pId.Value = cachorro.Id; comando.Parameters.Add(pId);

            comando.ExecuteNonQuery();
        }

        public void Deletar(int id)
        {
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "DELETE FROM Cachorros WHERE Id=@id";

            var pId = comando.CreateParameter();
            pId.ParameterName = "@id";
            pId.Value = id;
            comando.Parameters.Add(pId);

            comando.ExecuteNonQuery();
        }
    }
}
