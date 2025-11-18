using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaADONET.model
{
    public class Pessoa
    {
        public int Id { get; private set; }

        public string Nome { get; private set; }

        public string Cpf { get; private set; }

        public DateOnly DataNascimento { get; private set; }

        public List<Telefone> Telefones { get; private set; } = new List<Telefone>();

        public List<Endereco> Enderecos { get; private set; } = new List<Endereco>();

        public Pessoa(string nome, string cpf, DateOnly dataNascimento)
        {
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
        }

        public void SetId(int id)
        {
            this.Id = id;
        }

        public void SetTelefones(Telefone telefone)
        {
            this.Telefones.Add(telefone);
        }

        public void SetEnderecos(Endereco endereco)
        {
            this.Enderecos.Add(endereco);
        }

        public override string? ToString()
        {
            var pessoa = $"Id: {this.Id}\n" +
                $"Nome: {this.Nome}\n" +
                $"Cpf: {this.Cpf}\n" +
                $"Data de nascimento: {this.DataNascimento}\n";

            int contadorTelefones = 1;
            if (Telefones.Any())
            foreach (Telefone t in Telefones)
            {
                
                pessoa += $"Telefone {contadorTelefones}: {t}\n";
                contadorTelefones++;
            }

            int contadorEnderecos = 1;
            if(Enderecos.Any())
                foreach(Endereco e in Enderecos)
                {
                    pessoa += $"Endereço {contadorEnderecos}: {e}\n";
                    contadorEnderecos++;
                }
                return pessoa;
        }

    }



}
