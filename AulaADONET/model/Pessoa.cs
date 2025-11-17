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

        public override string? ToString()
        {
            var pessoa = $"Id: {Id}\n" +
                $"Nome: {Nome}\n" +
                $"Cpf: {Cpf}\n" +
                $"Data de nascimento: {DataNascimento}\n";

            foreach (Telefone t in Telefones)
            {
                int contador = 1;
                pessoa += $"Telefone {contador++}: {t}\n";
            }
            return pessoa;
        }

    }



}
