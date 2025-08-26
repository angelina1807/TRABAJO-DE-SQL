using PetClinic.Models;
using PetClinic.Data;
using System.Data;
using System.Collections.Generic;

namespace PetClinic.Repository
{
    public class ConsultaRepository
    {
        public void Criar(Consulta consulta)
        {
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "INSERT INTO Consultas (CachorroId, Data) VALUES (@cachorroId, @data)";

            var pCachorro = comando.CreateParameter();
            pCachorro.ParameterName = "@cachorroId";
            pCachorro.Value = consulta.CachorroId;
            comando.Parameters.Add(pCachorro);

            var pData = comando.CreateParameter();
            pData.ParameterName = "@data";
            pData.Value = consulta.Data;
            comando.Parameters.Add(pData);

            comando.ExecuteNonQuery();
        }

        public Consulta? ObterPorId(int id)
        {
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "SELECT * FROM Consultas WHERE Id=@id";

            var pId = comando.CreateParameter();
            pId.ParameterName = "@id";
            pId.Value = id;
            comando.Parameters.Add(pId);

            using var reader = comando.ExecuteReader();
            if (reader.Read())
            {
                return new Consulta
                {
                    Id = (int)reader["Id"],
                    CachorroId = (int)reader["CachorroId"],
                    Data = (DateTime)reader["Data"]
                };
            }
            return null;
        }

        public List<Consulta> ObterTodos()
        {
            var lista = new List<Consulta>();
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "SELECT * FROM Consultas";

            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Consulta
                {
                    Id = (int)reader["Id"],
                    CachorroId = (int)reader["CachorroId"],
                    Data = (DateTime)reader["Data"]
                });
            }
            return lista;
        }

        public void Atualizar(Consulta consulta)
        {
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "UPDATE Consultas SET CachorroId=@cachorroId, Data=@data WHERE Id=@id";

            var pCachorro = comando.CreateParameter(); pCachorro.ParameterName = "@cachorroId"; pCachorro.Value = consulta.CachorroId; comando.Parameters.Add(pCachorro);
            var pData = comando.CreateParameter(); pData.ParameterName = "@data"; pData.Value = consulta.Data; comando.Parameters.Add(pData);
            var pId = comando.CreateParameter(); pId.ParameterName = "@id"; pId.Value = consulta.Id; comando.Parameters.Add(pId);

            comando.ExecuteNonQuery();
        }

        public void Deletar(int id)
        {
            using var conexao = Db.GetConnection();
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "DELETE FROM Consultas WHERE Id=@id";

            var pId = comando.CreateParameter();
            pId.ParameterName = "@id";
            pId.Value = id;
            comando.Parameters.Add(pId);

            comando.ExecuteNonQuery();
        }
    }
}
