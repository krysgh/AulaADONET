using AulaADONET;
using AulaADONET.model;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks.Dataflow;

var connection = new SqlConnection(DBConnection.GetConnectionString());

SqlCommand command;


#region insert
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

connection.Close();
*/
#endregion


#region select
connection.Open();
var sqlSelectPessoas = "SELECT p.id,p.nome,p.cpf,p.dataNascimento," +
                              "t.ddd,t.numero,t.tipo " +
                       "FROM Pessoas p " +
                       "RIGHT JOIN Telefones t ON p.id = t.pessoaId;";

command = new SqlCommand(sqlSelectPessoas, connection);

var reader = command.ExecuteReader();

while (reader.Read())
{

    var pessoaLida = new Pessoa(
        reader.GetString(1),
        reader.GetString(2),
        DateOnly.FromDateTime(reader.GetDateTime(3))
        );
    pessoaLida.SetId(reader.GetInt32(0));
    pessoaLida.SetTelefones(new Telefone(reader.GetString(4),reader.GetString(5),reader.GetString(6),reader.GetInt32(0)));
    Console.WriteLine(pessoaLida);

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

