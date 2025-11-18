using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaADONET.model
{
    public class Endereco
    {
        public int Id { get; private set; }

        public string Logradouro { get; private set; }

        public int Numero { get; private set; }

        public string Complemento { get; private set; }

        public string Bairro { get; private set; }

        public string Cidade { get; private set; }

        public string Estado { get; private set; }

        public string Cep { get; private set; }

        public Endereco(string logradouro, int numero, string complemento, string bairro, string cidade, string estado, string cep)
        {
            this.Logradouro = logradouro;
            this.Numero = numero;
            this.Complemento = complemento;
            this.Bairro = bairro;
            this.Cidade = cidade;
            this.Estado = estado;
            this.Cep = cep;
        }

        public override string ToString()
        {
            string endereco = $"{this.Logradouro}, {this.Numero}";

            if (this.Complemento is "")
                endereco += $" - {this.Bairro}, {this.Cidade} - {this.Estado}, {this.Cep}";
            else
                endereco += $" - {this.Complemento} - {this.Bairro}, {this.Cidade} - {this.Estado}, {this.Cep}";

            return endereco;
        }
    }
}
