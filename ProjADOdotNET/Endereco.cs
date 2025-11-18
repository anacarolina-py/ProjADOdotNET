using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjADOdotNET
{
    public class Endereco
    {
       
        public Endereco(string logradouro, int numero, string? complemento, string bairro, string cidade, string estado, string cep, int pessoaId)
        {
            Logradouro = logradouro;
            Numero = numero;
            Complemento = complemento;
            Bairro = bairro;
            Cidade = cidade;
            Estado = estado;
            Cep = cep;
            PessoaId = pessoaId;
        }

        public int Id { get; set; }
        public string Logradouro { get; set; }
        public int Numero { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Cep { get; set; }
        public int PessoaId { get; set; }

        public override string ToString()
        {
            return $"Id: {Id} \nLogradouro: {Logradouro} \nNúmero: {Numero} \nComplemento: {Complemento} \nBairro: {Bairro} \nCidade: {Cidade} \n Estado: {Estado} \nCEP: {Cep}";
        }


    }
}
