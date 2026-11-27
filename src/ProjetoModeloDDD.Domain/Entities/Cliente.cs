using System;
using System.Collections.Generic;

namespace ProjetoModeloDDD.Domain.Entities
{
    // Entidade de domínio que representa um Cliente
    public class Cliente
    {
        public int ClienteId { get; set; }      // Chave primária
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        public string Email { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool Ativo { get; set; }

        // Propriedade de navegação (1 Cliente possui N Produtos)
        public virtual IEnumerable<Produto> Produtos { get; set; }

        // Regra de negócio: cliente ativo com 5 anos ou mais de cadastro
        public bool ClienteEspecial(Cliente cliente)
        {
            return cliente.Ativo && DateTime.Now.Year - cliente.DataCadastro.Year >= 5;
        }
    }
}