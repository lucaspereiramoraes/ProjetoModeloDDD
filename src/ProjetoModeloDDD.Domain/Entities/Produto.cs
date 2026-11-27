namespace ProjetoModeloDDD.Domain.Entities
{
    // Entidade de domínio que representa um Produto
    public class Produto
    {
        public int ProdutoId { get; set; }      // Chave primária
        public string Nome { get; set; }
        public decimal Valor { get; set; }
        public bool Disponivel { get; set; }

        // Relacionamento com Cliente (Chave estrangeira e navegação)
        public int ClienteId { get; set; }
        public virtual Cliente Cliente { get; set; }
    }
}