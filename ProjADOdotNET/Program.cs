
using Microsoft.Data.SqlClient;
using ProjADOdotNET;



////CREATE/INSERT
var connection = new SqlConnection(DBConnection.GetConnectionString());

var pessoa = new Pessoa("Joelma", "7894561411", new DateOnly(2005, 10, 10));

var sqlInsertPessoa = $"INSERT INTO Pessoas (nome, cpf, dataNascimento) VALUES (@Nome, @CPF, @DataNascimento)" + "SELECT SCOPE_IDENTITY();";


//connection.Open();

//var command = new SqlCommand(sqlInsertPessoa, connection);

//command.Parameters.AddWithValue("@Nome", pessoa.Nome);
//command.Parameters.AddWithValue("@CPF", pessoa.Cpf);
//command.Parameters.AddWithValue("@DataNascimento", pessoa.DataNascimento);

//int pessoaId = Convert.ToInt32(command.ExecuteScalar());

//var telefone = new Telefone("11", "9985554456", "Celular", pessoaId);

//var sqlInsertTelefone = $"INSERT INTO Telefones(ddd, numero, tipo, pessoaId) VALUES (@Ddd, @Numero, @Tipo, @PessoaId)";

//command = new SqlCommand(sqlInsertTelefone, connection);
//command.Parameters.AddWithValue("@Ddd", telefone.Ddd);
//command.Parameters.AddWithValue("@Numero", telefone.Numero);
//command.Parameters.AddWithValue("Tipo", telefone.Tipo);
//command.Parameters.AddWithValue("@PessoaId", telefone.PessoaId);

//command.ExecuteNonQuery();


//var endereco = new Endereco("Rua Treze", 50, "Casa", "Bairro Aurora", "Araraquara", "SP", "14805278", pessoaId);

//var SqlInsertEndereco = $"INSERT INTO Enderecos(logradouro, numero, complemento, bairro, cidade, estado, cep, pessoaId) VALUES (@Logradouro, @Numero, @Complemento, @Bairro," +
//    $"@Cidade, @Estado, @Cep, @PessoaId)";

//command = new SqlCommand(SqlInsertEndereco, connection);
//command.Parameters.AddWithValue("@Logradouro", endereco.Logradouro);
//command.Parameters.AddWithValue("@Numero", endereco.Numero);
//command.Parameters.AddWithValue("@Complemento", endereco.Complemento);
//command.Parameters.AddWithValue("@Bairro", endereco.Bairro);
//command.Parameters.AddWithValue("@Cidade", endereco.Cidade);
//command.Parameters.AddWithValue("@Estado", endereco.Estado);
//command.Parameters.AddWithValue("@Cep", endereco.Cep);
//command.Parameters.AddWithValue("@PessoaId", endereco.PessoaId);

//command.ExecuteNonQuery();

//connection.Close();


//READ 

connection.Open();

//select banco
var SqlSelectPessoas = @"
    SELECT 
        p.id,
        p.nome,
        p.cpf,
        p.dataNascimento,
        t.ddd,
        t.numero,
        t.tipo,
        e.logradouro,
        e.numero,
        e.complemento,
        e.bairro,
        e.cidade,
        e.estado,
        e.cep
    FROM Pessoas p
    LEFT JOIN Telefones t ON t.pessoaId = p.id
    LEFT JOIN Enderecos e ON e.pessoaId = p.id
";

var command = new SqlCommand(SqlSelectPessoas, connection);

var reader = command.ExecuteReader();

var pessoas = new List<Pessoa>();



while (reader.Read())
{
    var pessoaId = reader.GetInt32(0);

    // Busca a pessoa já criada
    var pessoaLida = pessoas.FirstOrDefault(p => p.Id == pessoaId);

    // Se ainda não existe, cria
    if (pessoaLida == null)
    {
        pessoaLida = new Pessoa(
            reader.GetString(1),  // nome
            reader.GetString(2),  
            DateOnly.FromDateTime(reader.GetDateTime(3)) 
        );

        pessoaLida.setId(pessoaId);

        pessoas.Add(pessoaLida);
    }

    // telefone (somente se existir)
    if (!reader.IsDBNull(4)) ///ddd
    {
        pessoaLida.Telefones.Add(new Telefone(
        
            reader.GetString(4), 
            reader.GetString(5),
            reader.GetString(6),
            reader.GetInt32(0)

        ));
    }

    // endereço (somente se existir)
    if (!reader.IsDBNull(7)) ///logradouro
    {
        pessoaLida.Enderecos.Add(new Endereco(
        
            reader.GetString(7), 
            reader.GetInt32(8),
            reader.IsDBNull(9) ? "" : reader.GetString(9),
            reader.GetString(10),
            reader.GetString(11),
            reader.GetString(12),
            reader.GetString(13),
            reader.GetInt32(0)
        ));
    }


    //para cada telefone e endereço de uma pessoa
    foreach (var p in pessoas)
    {
        Console.WriteLine(p);

        foreach (var t in p.Telefones)
        {
            Console.WriteLine($"Telefone: ({t.Ddd}) {t.Numero} - {t.Tipo}");
        }

        foreach (var e in p.Enderecos)
        {
            Console.WriteLine(
                $"Endereço: {e.Logradouro}, {e.Numero}, {e.Complemento}, " +
                $"{e.Bairro}, {e.Cidade}, {e.Estado}, {e.Cep}"
            );
        }

        Console.WriteLine("-----------------------------------");
    }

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
command.Parameters.AddWithValue("@Id", 3);

command.ExecuteNonQuery ();
connection.Close();