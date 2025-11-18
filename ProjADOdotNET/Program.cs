
using Microsoft.Data.SqlClient;
using ProjADOdotNET;
//CREATE
var connection = new SqlConnection(DBConnection.GetConnectionString());

var pessoa = new Pessoa("João", "96345612385", new DateOnly(2000, 2, 10));

var sqlInsertPessoa = $"INSERT INTO Pessoas (nome, cpf, dataNascimento) VALUES (@Nome, @CPF, @DataNascimento)" + "SELECT SCOPE_IDENTITY();";


connection.Open();

var command = new SqlCommand(sqlInsertPessoa, connection);

command.Parameters.AddWithValue("@Nome", pessoa.Nome);
command.Parameters.AddWithValue("@CPF", pessoa.Cpf);
command.Parameters.AddWithValue("@DataNascimento", pessoa.DataNascimento);

int pessoaId = Convert.ToInt32(command.ExecuteScalar());

var telefone = new Telefone("11", "9985698468", "Celular", pessoaId);

var sqlInsertTelefone = $"INSERT INTO Telefones(ddd, numero, tipo, pessoaId) VALUES (@Ddd, @Numero, @Tipo, @PessoaId)";

command = new SqlCommand(sqlInsertTelefone, connection);
command.Parameters.AddWithValue("@Ddd", telefone.Ddd);
command.Parameters.AddWithValue("@Numero", telefone.Numero);
command.Parameters.AddWithValue("Tipo", telefone.Tipo);
command.Parameters.AddWithValue("@PessoaId", telefone.PessoaId);

command.ExecuteNonQuery();

connection.Close();

//READ 
//READ 
connection.Open();

var SqlSelectPessoas = @"
    SELECT 
        p.id,
        p.nome,
        p.cpf,
        p.dataNascimento,
        t.ddd,
        t.numero,
        t.tipo
    FROM Pessoas p
    LEFT JOIN Telefones t ON t.pessoaId = p.id
";

command = new SqlCommand(SqlSelectPessoas, connection);

var reader = command.ExecuteReader();

while (reader.Read())
{
    var pessoaLida = new Pessoa(
        reader.GetString(1),
        reader.GetString(2),
        DateOnly.FromDateTime(reader.GetDateTime(3))
    );

    pessoaLida.setId(reader.GetInt32(0));

    Console.WriteLine(pessoaLida);

    // Se a pessoa tiver telefone
    if (!reader.IsDBNull(4)) // coluna ddd
    {
        Console.WriteLine(
            $"Telefone: ({reader.GetString(4)}) {reader.GetString(5)} - {reader.GetString(6)}"
        );
    }

    Console.WriteLine("-----------------------------------");
}

reader.Close();
connection.Close();


//UPDATE

connection.Open();

var sqlUpdatePessoa = "UPDATE Pessoas SET nome = @Nome WHERE id = @Id";

command = new SqlCommand (sqlUpdatePessoa, connection);
command.Parameters.AddWithValue("@Nome", "Ana Luiza");
command.Parameters.AddWithValue("@Id", 1);

command.ExecuteNonQuery();

connection.Close();


//DELETE

connection.Open();

var sqlDeletePessoa = "DELETE FROM Pessoas WHERE id = @Id";

command = new SqlCommand(sqlDeletePessoa, connection);
command.Parameters.AddWithValue("@Id",3);

command.ExecuteNonQuery ();
connection.Close();