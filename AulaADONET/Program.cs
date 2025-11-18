using AulaADONET;
using AulaADONET.model;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Threading.Tasks.Dataflow;

var connection = new SqlConnection(DBConnection.GetConnectionString());

SqlCommand command;


#region insertPessoaTelefoneEndereco
/*
connection.Open();

var pessoa = new Pessoa("Rodrigo Faro", "21314151611", new DateOnly(1992, 7, 22));
var sqlInsertPessoa = $"INSERT INTO Pessoas(nome,cpf,dataNascimento) VALUES (@Nome,@Cpf,@DataNascimento); " +
                      $"SELECT SCOPE_IDENTITY();";

command = new SqlCommand(sqlInsertPessoa,connection);
command.Parameters.AddWithValue("@Nome", pessoa.Nome);
command.Parameters.AddWithValue("@Cpf", pessoa.Cpf);
command.Parameters.AddWithValue("@DataNascimento", pessoa.DataNascimento);

int pessoaId = Convert.ToInt32(command.ExecuteScalar());

var telefone = new Telefone("11", "987654321", "Celular", pessoaId);

var sqlInsertTelefone = $"INSERT INTO Telefones (ddd,numero,tipo,pessoaId) VALUES (@Ddd,@Numero,@Tipo,@PessoaId)";

command = new SqlCommand (sqlInsertTelefone,connection);
command.Parameters.AddWithValue("@Ddd",telefone.Ddd);
command.Parameters.AddWithValue("@Numero",telefone.Numero);
command.Parameters.AddWithValue("@Tipo",telefone.Tipo);
command.Parameters.AddWithValue("@PessoaId",telefone.PessoasId);

command.ExecuteNonQuery();

var endereco = new Endereco("Rua Carlos Gomes", 2 , "Casa", "Centro", "Araraquara", "SP","14830-000", pessoaId);

var sqlInsertEndereco = $"INSERT INTO Enderecos (logradouro,numero,complemento,bairro,cidade,estado,cep,pessoaId) VALUES (@Logradouro,@Numero,@Complemento,@Bairro,@Cidade,@Estado,@Cep,@PessoaId)";

command = new SqlCommand (sqlInsertEndereco,connection);
command.Parameters.AddWithValue("@Logradouro",endereco.Logradouro);
command.Parameters.AddWithValue("@Numero",endereco.Numero);
command.Parameters.AddWithValue("@Complemento",endereco.Complemento);
command.Parameters.AddWithValue("@Bairro",endereco.Bairro);
command.Parameters.AddWithValue("@Cidade",endereco.Cidade);
command.Parameters.AddWithValue("@Estado",endereco.Estado);
command.Parameters.AddWithValue("@Cep",endereco.Cep);
command.Parameters.AddWithValue("@PessoaId",endereco.PessoasId);

command.ExecuteNonQuery();

connection.Close();
*/
#endregion

#region insertTelefone
/*
connection.Open();

var telefone = new Telefone("16", "991823456", "Fixo", 3);
var sqlInsertTelefones = "INSERT INTO TELEFONES (ddd,numero,tipo,pessoaId) VALUES (@Ddd,@Numero,@Tipo,@PessoaId);";

command = new SqlCommand(sqlInsertTelefones, connection);
command.Parameters.AddWithValue("@Ddd", telefone.Ddd);
command.Parameters.AddWithValue("@Numero", telefone.Numero);
command.Parameters.AddWithValue("@Tipo", telefone.Tipo);
command.Parameters.AddWithValue("@PessoaId", telefone.PessoasId);

command.ExecuteNonQuery();

connection.Close();
*/
#endregion

#region insertEndereco
/*
connection.Open();

var sqlInsertEnderecos = "INSERT INTO Enderecos(logradouro,numero,complemento,bairro,cidade,estado,cep,pessoaId) " +
    "                     VALUES (@Logradouro,@Numero,@Complemento,@Bairro,@Cidade,@Estado,@Cep,@PessoaId);";

command = new SqlCommand(sqlInsertEnderecos, connection);

command.Parameters.AddWithValue("@Logradouro", "Rua Carlos Gomes");
command.Parameters.AddWithValue("@Numero", 24);
command.Parameters.AddWithValue("@Complemento", "");
command.Parameters.AddWithValue("@Bairro", "Debaixo da ponte");
command.Parameters.AddWithValue("@Cidade", "Araraquara");
command.Parameters.AddWithValue("@Estado", "SP");
command.Parameters.AddWithValue("@Cep", "14830-000");
command.Parameters.AddWithValue("@PessoaId", 5);

command.ExecuteNonQuery();

connection.Close();
*/
#endregion


#region select

List<Pessoa> pessoas = [];

connection.Open();

var sqlSelectPessoas = "SELECT p.id,p.nome,p.cpf,p.dataNascimento," +
                               "t.ddd,t.numero,t.tipo, " +
                               "e.logradouro,e.numero,e.complemento,e.bairro,e.cidade,e.estado,e.cep " +
                       "FROM Pessoas p " +
                       "LEFT JOIN Telefones t ON p.id = t.pessoaId " +
                       "LEFT JOIN Enderecos e ON p.id = e.pessoaId;";

command = new SqlCommand(sqlSelectPessoas, connection);
var reader = command.ExecuteReader();

while (reader.Read())
{
    int id = reader.GetInt32(0);

    var pessoaExistente = pessoas.FirstOrDefault(p => p.Id == id);

    if (pessoaExistente is null)
    {
        var nome = reader.GetString(1);
        var cpf = reader.GetString(2);
        var dataNascimento = DateOnly.FromDateTime(reader.GetDateTime(3));

        pessoaExistente = new Pessoa(nome, cpf, dataNascimento);
        pessoaExistente.SetId(id);

        pessoas.Add(pessoaExistente);
    }

    if (!reader.IsDBNull(4))
    {
        var ddd = reader.GetString(4);
        var numero = reader.GetString(5);
        var tipo = reader.GetString(6);

        var telefone = new Telefone(ddd, numero, tipo, id);


        bool telefoneJaExiste = pessoaExistente.Telefones.Any(_ => _.Ddd == telefone.Ddd && _.Numero == telefone.Numero);

        if (!telefoneJaExiste)
            pessoaExistente.SetTelefones(telefone);
        
    }


    if (!reader.IsDBNull(7))
    {
        var logradouro = reader.GetString(7);
        var numero = reader.GetInt32(8);
        var complemento = (reader.IsDBNull(9) ? "" : reader.GetString(9));
        var bairro = reader.GetString(10);
        var cidade = reader.GetString(11);
        var estado = reader.GetString(12);
        var cep = reader.GetString(13);

        var endereco = new Endereco(logradouro, numero, complemento, bairro, cidade, estado, cep);

        bool enderecoJaExiste = pessoaExistente.Enderecos.Any(_ => _.Logradouro == endereco.Logradouro && _.Numero == endereco.Numero);

        if (!enderecoJaExiste)
            pessoaExistente.SetEnderecos(endereco);
        

    
    }

}

foreach (var p in pessoas)
{
    Console.WriteLine(p);
    Console.WriteLine("------------");
}


reader.Close();
connection.Close();

#endregion

#region update
/*
connection.Open();
var sqlUpdatePessoa = "UPDATE Pessoas SET nome = @Nome WHERE id = @Id";

command = new SqlCommand(sqlUpdatePessoa, connection);

command.Parameters.AddWithValue("@Nome", "Felipe Diniz");
command.Parameters.AddWithValue("@Id", 2);

command.ExecuteNonQuery();

connection.Close();

*/
#endregion

#region delete

/*
connection.Open();

var sqlDeletePessoa = "DELETE FROM Pessoas WHERE id = @Id";

command = new SqlCommand(sqlDeletePessoa, connection);
command.Parameters.AddWithValue("@Id", 2);
command.ExecuteNonQuery();

connection.Close();

*/
#endregion

