using ProjetoModeloDDD.Domain.Entities;

namespace ProjetoModeloDDD.Domain.Interfaces.IRepository
{
    // Contrato de repositório com consultas específicas de Produto
    public interface IProdutoRepository : IRepositoryBase<Produto>
    {
        // Busca produtos pelo nome
        IEnumerable<Produto> BuscarPorNome(string nome);
    }
}