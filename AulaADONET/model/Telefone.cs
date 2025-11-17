using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaADONET.model
{
    public class Telefone
    {
        public int Id { get; private set; }

        public string Ddd { get; private set; }

        public string Numero { get; private set; }

        public string Tipo { get; private set; }

        public int PessoasId { get; private set; }

        public Telefone(string ddd, string numero, string tipo, int pessoasId)
        {
            Ddd = ddd;
            Numero = numero;
            Tipo = tipo;
            PessoasId = pessoasId;
        }

        public override string ToString()
        {
            return $"({this.Ddd}) {this.Numero} - {this.Tipo}";
        }
    }
}
