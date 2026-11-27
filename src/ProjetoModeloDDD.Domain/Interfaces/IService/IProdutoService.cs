using ProjetoModeloDDD.Domain.Entities;

namespace ProjetoModeloDDD.Domain.Interfaces.IService
{
    // Contrato de serviço com operações específicas de Produto
    public interface IProdutoService : IServiceBase<Produto>
    {
        // Aqui você pode adicionar métodos específicos para a entidade Produto
        IEnumerable<Produto> BuscarPorNome(string nome); // Exemplo de método específico
    }
}